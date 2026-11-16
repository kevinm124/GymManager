using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Moj profil" (član, začetna stran): profilna slika, osebni podatki,
    // sprememba gesla, kratek povzetek članarine in trenutne teže z ITM.
    public partial class MojProfilUC : UserControl
    {
        private Uporabnik uporabnik;   // sveži podatki iz baze

        public MojProfilUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);

            try
            {
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void Nalozi()
        {
            uporabnik = UporabnikiBaza.PoisciPoId(Seja.Uporabnik.Id);

            lblIme.Text = uporabnik.PolnoIme;
            lblEmail.Text = uporabnik.Email;
            lblClanOd.Text = Jezik.T("Član od {0}", Oblika.Datum(uporabnik.Ustvarjen));
            PrikaziSliko();

            txtTelefon.Text = uporabnik.Telefon;
            if (uporabnik.DatumRojstva.HasValue)
            {
                dtpRojstvo.Value = uporabnik.DatumRojstva.Value;
                dtpRojstvo.Checked = true;
            }
            else
            {
                dtpRojstvo.Checked = false;
            }
            nudVisina.Value = uporabnik.VisinaCm ?? 0;

            PrikaziClanarino();
            PrikaziTezo();
        }

        private void PrikaziSliko()
        {
            Image slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(uporabnik.PotSlike));
            Image stara = picProfil.Image;
            picProfil.Image = SlikePomocnik.OkroglaSlicica(slika, uporabnik.Ime, uporabnik.Priimek, picProfil.Width);
            if (slika != null) slika.Dispose();
            if (stara != null) stara.Dispose();

            btnOdstraniSliko.Visible = !string.IsNullOrEmpty(uporabnik.PotSlike);
        }

        // Kratek povzetek trenutne članarine (podrobnosti so v razdelku "Moja članarina")
        private void PrikaziClanarino()
        {
            Clanarina trenutna = null;
            foreach (Clanarina c in ClanarineBaza.PreberiClanarineClana(uporabnik.Id))
            {
                bool velja = c.DatumOd.HasValue && c.DatumDo.HasValue
                             && c.DatumOd.Value <= DateTime.Today && c.DatumDo.Value >= DateTime.Today;
                if ((c.Status == "aktivna" && velja) || c.Status == "zamrznjena")
                    trenutna = c;
            }

            if (trenutna == null)
            {
                lblVrsta.Text = Jezik.T("Nimaš veljavne članarine");
                lblVeljaDo.Text = Jezik.T("Članarino lahko kupiš na recepciji.");
                pnlNapredekOzadje.Visible = false;
                return;
            }

            int preostalo = ClanarinePravila.PreostaliDnevi(trenutna.DatumDo.Value);
            lblVrsta.Text = Jezik.T(trenutna.VrstaNaziv);
            lblVeljaDo.Text = Jezik.T("Velja do {0} · še {1} dni", Oblika.Datum(trenutna.DatumDo.Value), preostalo);

            double delez = (double)(preostalo + 1) / Math.Max(1, trenutna.TrajanjeDni);
            delez = Math.Max(0, Math.Min(1, delez));
            pnlNapredekOzadje.BackColor = Tema.Povrsina2;
            pnlNapredek.BackColor = ClanarinePravila.KmaluPotece(trenutna.DatumDo.Value) ? Tema.Opozorilo : Tema.Poudarek;
            pnlNapredek.Width = (int)(pnlNapredekOzadje.Width * delez);
        }

        // Zadnja vpisana teža in ITM (če je vpisana višina)
        private void PrikaziTezo()
        {
            List<TezaVnos> vnosi = TezaBaza.PreberiVnose(uporabnik.Id);
            if (vnosi.Count == 0)
            {
                lblTeza.Text = "–";
                lblItm.Text = Jezik.T("Še nimaš vpisane teže.");
                return;
            }

            TezaVnos zadnji = vnosi[vnosi.Count - 1];
            lblTeza.Text = zadnji.TezaKg.ToString("0.0") + " kg";

            if (uporabnik.VisinaCm.HasValue && uporabnik.VisinaCm.Value > 0)
            {
                double itm = TezaPravila.IzracunajItm(zadnji.TezaKg, uporabnik.VisinaCm.Value);
                lblItm.Text = itm > 0 ? Jezik.T("ITM {0} – {1}", itm.ToString("0.0"), TezaPravila.OpisItm(itm)) : "";
            }
            else
            {
                lblItm.Text = Jezik.T("Za izračun ITM vpiši višino.");
            }
        }

        // ===== Profilna slika =====

        private void btnSlika_Click(object sender, EventArgs e)
        {
            if (ofdSlika.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                // Sliko kopiramo v mapo Slike\Profilne, v bazo shranimo relativno pot
                uporabnik.PotSlike = SlikePomocnik.KopirajVMapo(ofdSlika.FileName, "Profilne");
                UporabnikiBaza.PosodobiUporabnika(uporabnik);
                Seja.Uporabnik.PotSlike = uporabnik.PotSlike;
                PrikaziSliko();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnOdstraniSliko_Click(object sender, EventArgs e)
        {
            if (!Sporocilo.Vprasaj(Jezik.T("Odstranim profilno sliko?")))
                return;

            try
            {
                uporabnik.PotSlike = null;
                UporabnikiBaza.PosodobiUporabnika(uporabnik);
                Seja.Uporabnik.PotSlike = null;
                PrikaziSliko();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        // ===== Osebni podatki =====

        private void btnShrani_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Vpiši telefonsko številko."));
                return;
            }
            if (dtpRojstvo.Checked && dtpRojstvo.Value.Date > DateTime.Today)
            {
                Sporocilo.Opozorilo(Jezik.T("Datum rojstva ne sme biti v prihodnosti."));
                return;
            }
            int visina = (int)nudVisina.Value;
            if (visina != 0 && visina < 100)
            {
                Sporocilo.Opozorilo(Jezik.T("Višina mora biti med 100 in 250 cm (ali 0, če je ne želiš vpisati)."));
                return;
            }

            try
            {
                uporabnik.Telefon = txtTelefon.Text.Trim();
                uporabnik.DatumRojstva = dtpRojstvo.Checked ? dtpRojstvo.Value.Date : (DateTime?)null;
                uporabnik.VisinaCm = visina == 0 ? (int?)null : visina;
                UporabnikiBaza.PosodobiUporabnika(uporabnik);

                // Tudi podatki v seji naj bodo sveži
                Seja.Uporabnik.Telefon = uporabnik.Telefon;
                Seja.Uporabnik.DatumRojstva = uporabnik.DatumRojstva;
                Seja.Uporabnik.VisinaCm = uporabnik.VisinaCm;

                PrikaziTezo();   // višina vpliva na ITM
                Sporocilo.Info(Jezik.T("Podatki so shranjeni."));
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnGeslo_Click(object sender, EventArgs e)
        {
            using (SpremembaGeslaObrazec okno = new SpremembaGeslaObrazec())
            {
                okno.ShowDialog(FindForm());
            }
        }
    }
}
