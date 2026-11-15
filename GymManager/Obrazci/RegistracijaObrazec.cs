using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Okno, ki se odpre, ko gost na začetni strani izbere članarino.
    // Zavihek "Nov član": registracija (ustvari se član in članarina "Čaka na plačilo").
    // Zavihek "Že imam račun": gumb, ki zapre to okno in odpre prijavo.
    public partial class RegistracijaObrazec : Form
    {
        // Po uspešni registraciji: novo ustvarjeni član (ZacetniObrazec ga takoj prijavi)
        public Uporabnik NovClan { get; private set; }

        // true, če je gost kliknil "Prijava" na zavihku "Že imam račun"
        public bool ZeliPrijavo { get; private set; }

        // Pot do izbrane profilne slike (ali null, če je ni izbral)
        private string izbranaSlika;

        public RegistracijaObrazec(VrstaClanarine izbrana)
        {
            InitializeComponent();

            // Datum rojstva: privzeto pred 25 leti, v prihodnosti ni mogoč
            dtpDatumRojstva.MaxDate = DateTime.Today;
            dtpDatumRojstva.Value = DateTime.Today.AddYears(-25);

            NaloziClanarine(izbrana);

            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
            PrikaziZavihek(true);
            PrikaziIzbranoClanarino();
        }

        // V ComboBox naloži vse vrste članarin in označi tisto, ki jo je gost izbral na kartici
        private void NaloziClanarine(VrstaClanarine izbrana)
        {
            List<VrstaClanarine> vrste = ClanarineBaza.PreberiAktivneVrste();

            foreach (VrstaClanarine vrsta in vrste)
            {
                cmbClanarina.Items.Add(vrsta);
                if (izbrana != null && vrsta.Id == izbrana.Id)
                    cmbClanarina.SelectedItem = vrsta;
            }

            if (cmbClanarina.SelectedIndex < 0 && cmbClanarina.Items.Count > 0)
                cmbClanarina.SelectedIndex = 0;
        }

        // Zgoraj v kartici prikaže izbrano vrsto in ceno
        private void PrikaziIzbranoClanarino()
        {
            VrstaClanarine vrsta = cmbClanarina.SelectedItem as VrstaClanarine;
            if (vrsta == null)
                return;

            lblIzbranaVrsta.Text = Jezik.T(vrsta.Naziv);
            lblIzbranaCena.Text = Oblika.Cena(vrsta.Cena);
        }

        private void cmbClanarina_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrikaziIzbranoClanarino();
        }

        // "Zavihka" sta dva gumba: aktiven je zelen, neaktiven obrobljen
        private void PrikaziZavihek(bool novClan)
        {
            pnlNovClan.Visible = novClan;
            pnlZeImamRacun.Visible = !novClan;
            btnZavihekNov.Sekundarni = !novClan;
            btnZavihekRacun.Sekundarni = novClan;

            // Enter sproži gumb na trenutno vidnem zavihku
            AcceptButton = novClan ? btnRegistracija : btnNaPrijavo;
        }

        private void btnZavihekNov_Click(object sender, EventArgs e)
        {
            PrikaziZavihek(true);
        }

        private void btnZavihekRacun_Click(object sender, EventArgs e)
        {
            PrikaziZavihek(false);
        }

        private void btnNaPrijavo_Click(object sender, EventArgs e)
        {
            ZeliPrijavo = true;
            DialogResult = DialogResult.Cancel; // zapre okno, ZacetniObrazec nato odpre prijavo
        }

        private void btnIzberiSliko_Click(object sender, EventArgs e)
        {
            if (ofdSlika.ShowDialog(this) != DialogResult.OK)
                return;

            izbranaSlika = ofdSlika.FileName;
            picProfilna.Image = SlikePomocnik.NaloziSliko(izbranaSlika);
        }

        // Preveri vnos v obrazcu: obvezna polja, veljaven e-mail, geslo (vsaj 6 znakov, obe enaki)
        // in izbrano članarino. Ob prvi napaki pokaže opozorilo in vrne false.
        private bool PreveriVnos()
        {
            if(string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtIme.Text) || string.IsNullOrWhiteSpace(txtPriimek.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) || string.IsNullOrWhiteSpace(txtGeslo.Text) || string.IsNullOrWhiteSpace(txtGeslo2.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Izpolnite vsa obvezna polja."));
                return false;
            }
            else if(!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                Sporocilo.Opozorilo(Jezik.T("Vpišite veljaven e-mail naslov."));
                return false;
            }
            else if(txtGeslo.Text.Length < 6)
            {
                Sporocilo.Opozorilo(Jezik.T("Geslo mora imeti vsaj 6 znakov."));
                return false;
            }
            else if(txtGeslo.Text != txtGeslo2.Text)
            {
                Sporocilo.Opozorilo(Jezik.T("Gesli se ne ujemata."));
                return false;
            }
            else if(cmbClanarina.SelectedItem == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Izberite članarino."));
                return false;
            }

            return true;
        }

        private void btnRegistracija_Click(object sender, EventArgs e)
        {
            if (!PreveriVnos())
                return;

            try
            {
                if (UporabnikiBaza.EmailZeObstaja(txtEmail.Text))
                {
                    Sporocilo.Opozorilo(Jezik.T("Uporabnik s tem e-mailom že obstaja. Prijavite se."));
                    txtEmail.Focus();
                    return;
                }

                Uporabnik clan = new Uporabnik();
                clan.Ime = txtIme.Text.Trim();
                clan.Priimek = txtPriimek.Text.Trim();
                clan.Email = txtEmail.Text.Trim();
                clan.Telefon = txtTelefon.Text.Trim();
                clan.DatumRojstva = dtpDatumRojstva.Value.Date;
                clan.VisinaCm = (int)nudVisina.Value;
                clan.Jezik = Jezik.Trenutni;

                // Profilno sliko kopiramo v Slike\Profilne (v bazo shranimo samo pot)
                if (izbranaSlika != null)
                    clan.PotSlike = SlikePomocnik.KopirajVMapo(izbranaSlika, "Profilne");

                VrstaClanarine vrsta = (VrstaClanarine)cmbClanarina.SelectedItem;
                UporabnikiBaza.RegistrirajClana(clan, txtGeslo.Text, vrsta);

                // Preberemo ga nazaj iz baze, da dobimo id in vse ostale podatke
                NovClan = UporabnikiBaza.PoisciPoEmailu(clan.Email);

                Sporocilo.Info(Jezik.T("Registracija je uspela!\n\nIzbrana članarina ({0}, {1}) čaka na plačilo. Plačaš jo ob prvem obisku na recepciji z gotovino ali kartico. Članarina začne veljati na dan plačila.",
                    Jezik.T(vrsta.Naziv), Oblika.Cena(vrsta.Cena)));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri registraciji:") + "\n" + ex.Message);
            }
        }
    }
}
