using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Evidenca obiskov" (receptor in admin).
    // Levo: iskanje člana -> rezultat z veliko zeleno (vstop dovoljen) ali rdečo (razlog) vrstico,
    //       gumba Prihod / Odhod.
    // Desno: kdo je trenutno v fitnesu, odhod izbranega, zgodovina obiskov.
    public partial class EvidencaObiskovUC : UserControl
    {
        private ClanPregled izbrani;     // član, ki je trenutno prikazan levo
        private Obisk odprtObisk;        // njegov odprt obisk (če je v fitnesu)

        public EvidencaObiskovUC()
        {
            InitializeComponent();

            colPSlika.DefaultCellStyle.NullValue = null;
            dgvZadetki.Visible = false;

            Jezik.PrevediKontrole(this);
            NaloziPrisotne();
        }

        // ===== Postavitev =====

        // Levi panel je širok največ 640 px (oz. 58 % širine), desni dobi preostanek
        private void EvidencaObiskovUC_Resize(object sender, EventArgs e)
        {
            pnlLevo.Width = Math.Min(640, (int)(Width * 0.58));
            pnlDesno.Left = pnlLevo.Right + 16;
            pnlDesno.Width = Math.Max(200, Width - pnlDesno.Left);
        }

        // Gumba Prihod in Odhod si razdelita širino na pol
        private void pnlRezultat_Resize(object sender, EventArgs e)
        {
            int polovica = (pnlRezultat.Width - 16) / 2;
            btnPrihod.Width = polovica;
            btnOdhod.Left = polovica + 16;
            btnOdhod.Width = polovica;
        }

        // ===== Iskanje =====

        private void txtIskanje_TextChanged(object sender, EventArgs e)
        {
            string besedilo = txtIskanje.Text.Trim();
            dgvZadetki.Rows.Clear();

            if (besedilo.Length == 0)
            {
                dgvZadetki.Visible = false;
                return;
            }

            try
            {
                List<ClanPregled> zadetki = ClaniBaza.PreberiClane(besedilo, ClaniBaza.FilterVsi);
                foreach (ClanPregled c in zadetki)
                {
                    int indeks = dgvZadetki.Rows.Add(c.Id, c.PolnoIme, c.Email);
                    dgvZadetki.Rows[indeks].Tag = c;
                }
                dgvZadetki.Visible = zadetki.Count > 0;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Enter izbere prvega zadetka (hitro za receptorja: vpiše ID ali ime in pritisne Enter)
        private void txtIskanje_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true; // brez "pisk" zvoka

            // Je to QR koda člana? (USB čitalec kodo "natipka" in pritisne Enter)
            ClanPregled poKodi = PoisciPoQrKodi(txtIskanje.Text);
            if (poKodi != null)
            {
                IzberiClana(poKodi);
                return;
            }

            if (dgvZadetki.Rows.Count > 0)
                IzberiClana(dgvZadetki.Rows[0].Tag as ClanPregled);
        }

        // Vrne člana s to QR kodo ali null (ni QR koda ali ne pripada članu)
        private ClanPregled PoisciPoQrKodi(string koda)
        {
            try
            {
                Uporabnik uporabnik = UporabnikiBaza.PoisciPoQrKodi(koda);
                if (uporabnik == null || uporabnik.Vloga != Pravice.Clan)
                    return null;

                // Za prikaz rabimo ClanPregled (s stanjem članarine), zato ga poiščemo po e-mailu
                foreach (ClanPregled c in ClaniBaza.PreberiClane(uporabnik.Email, ClaniBaza.FilterVsi))
                {
                    if (c.Id == uporabnik.Id)
                        return c;
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
            return null;
        }

        private void dgvZadetki_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                IzberiClana(dgvZadetki.Rows[e.RowIndex].Tag as ClanPregled);
        }

        // ===== Prikaz izbranega člana in ali lahko vstopi =====

        private void IzberiClana(ClanPregled clan)
        {
            if (clan == null)
                return;

            izbrani = clan;
            txtIskanje.Text = "";      // pripravljeno za naslednjega člana
            dgvZadetki.Visible = false;
            PrikaziIzbranega();
        }

        private void PrikaziIzbranega()
        {
            if (izbrani == null)
                return;

            try
            {
                lblPrazno.Visible = false;
                pnlRezultat.Visible = true;

                // Okrogla profilna slika (ali začetnici)
                Image slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(izbrani.PotSlike));
                Image staraSlika = picClan.Image;
                picClan.Image = SlikePomocnik.OkroglaSlicica(slika, izbrani.Ime, izbrani.Priimek, picClan.Width);
                if (slika != null) slika.Dispose();
                if (staraSlika != null) staraSlika.Dispose();

                lblClanIme.Text = izbrani.PolnoIme;
                lblClanPodatki.Text = "ID " + izbrani.Id + "   ·   " + izbrani.Email;

                Clanarina c = ClanarineBaza.ZadnjaClanarina(izbrani.Id);
                lblClanarina.Text = c == null ? Jezik.T("Brez članarine")
                    : Jezik.T(c.VrstaNaziv) + (c.DatumDo.HasValue ? ", " + Jezik.T("velja do {0}", Oblika.Datum(c.DatumDo.Value)) : "");

                odprtObisk = ObiskiBaza.OdprtObisk(izbrani.Id);

                if (odprtObisk != null)
                {
                    // Član je že notri: prihoda ni, ponudimo odhod
                    NastaviStatus(Jezik.T("V FITNESU OD {0}", Oblika.Ura(odprtObisk.Prihod)), Tema.Opozorilo);
                    btnPrihod.Enabled = false;
                    btnOdhod.Enabled = true;
                }
                else
                {
                    string razlog = Vstop.PreveriVstop(izbrani.Id);
                    if (razlog == null)
                        NastaviStatus("✓  " + Jezik.T("VSTOP DOVOLJEN"), Tema.Poudarek);
                    else
                        NastaviStatus("✕  " + razlog, Tema.Napaka);

                    btnPrihod.Enabled = razlog == null;
                    btnOdhod.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Velika obarvana vrstica: rahlo obarvano ozadje in besedilo v isti barvi
        private void NastaviStatus(string besedilo, Color barva)
        {
            lblStatus.Text = besedilo;
            lblStatus.ForeColor = barva;
            pnlStatus.BackColor = Zmesaj(Tema.Povrsina, barva, 0.18);
        }

        // Zmeša dve barvi (delez = koliko druge barve), npr. 18 % zelene na temni podlagi
        private static Color Zmesaj(Color a, Color b, double delez)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * delez),
                (int)(a.G + (b.G - a.G) * delez),
                (int)(a.B + (b.B - a.B) * delez));
        }

        // ===== Prihod in odhod =====

        private void btnPrihod_Click(object sender, EventArgs e)
        {
            if (izbrani == null)
                return;

            try
            {
                // Pravila preverimo še enkrat tik pred vpisom
                string razlog = Vstop.PreveriVstop(izbrani.Id);
                if (razlog != null)
                {
                    Sporocilo.Opozorilo(razlog);
                    PrikaziIzbranega();
                    return;
                }

                ObiskiBaza.ZabeleziPrihod(izbrani.Id, Seja.Uporabnik.Id);
                PrikaziIzbranega();
                NastaviStatus("✓  " + Jezik.T("PRIHOD ZABELEŽEN OB {0}", Oblika.Ura(DateTime.Now)), Tema.Poudarek);
                NaloziPrisotne();
                txtIskanje.Focus();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnOdhod_Click(object sender, EventArgs e)
        {
            if (odprtObisk == null)
                return;

            ZabeleziOdhod(odprtObisk);
        }

        private void btnOdhodIzbranega_Click(object sender, EventArgs e)
        {
            Obisk o = dgvPrisotni.CurrentRow == null ? null : dgvPrisotni.CurrentRow.Tag as Obisk;
            if (o == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite člana v tabeli."));
                return;
            }
            ZabeleziOdhod(o);
        }

        // Dvoklik na prisotnega člana ga prikaže levo (in omogoči odhod)
        private void dgvPrisotni_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Obisk o = dgvPrisotni.Rows[e.RowIndex].Tag as Obisk;
            if (o == null)
                return;

            List<ClanPregled> zadetki = ClaniBaza.PreberiClane(o.ClanId.ToString(), ClaniBaza.FilterVsi);
            if (zadetki.Count > 0)
                IzberiClana(zadetki[0]);
        }

        private void ZabeleziOdhod(Obisk o)
        {
            try
            {
                ObiskiBaza.ZabeleziOdhod(o.Id);
                NaloziPrisotne();

                if (izbrani != null && izbrani.Id == o.ClanId)
                {
                    PrikaziIzbranega();
                    NastaviStatus(Jezik.T("ODHOD ZABELEŽEN  ·  {0} V FITNESU", o.TrajanjeBesedilo), Tema.BesediloSekundarno);
                }
                txtIskanje.Focus();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        // ===== Trenutno prisotni =====

        private void NaloziPrisotne()
        {
            try
            {
                foreach (DataGridViewRow vrstica in dgvPrisotni.Rows)
                {
                    Image stara = vrstica.Cells[colPSlika.Index].Value as Image;
                    if (stara != null) stara.Dispose();
                }
                dgvPrisotni.Rows.Clear();

                List<Obisk> prisotni = ObiskiBaza.TrenutnoPrisotni();
                foreach (Obisk o in prisotni)
                {
                    string[] deli = o.ClanIme.Split(' ');
                    Image slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(o.ClanSlika));
                    Bitmap slicica = SlikePomocnik.OkroglaSlicica(slika, deli[0], deli.Length > 1 ? deli[1] : "", 30);
                    if (slika != null) slika.Dispose();

                    int indeks = dgvPrisotni.Rows.Add(slicica, o.ClanIme, Oblika.Ura(o.Prihod), o.TrajanjeBesedilo);
                    dgvPrisotni.Rows[indeks].Tag = o;
                }

                lblStPrisotnih.Text = prisotni.Count.ToString();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void btnZgodovina_Click(object sender, EventArgs e)
        {
            using (ZgodovinaObiskovObrazec obrazec = new ZgodovinaObiskovObrazec())
            {
                obrazec.ShowDialog(FindForm());
            }
        }

        // Odpre kiosk čez cel zaslon. Ko ga zaposleni zapre z geslom, osvežimo seznam prisotnih.
        private void btnKiosk_Click(object sender, EventArgs e)
        {
            if (!Sporocilo.Vprasaj(Jezik.T("Zagnati kiosk način? Člani se bodo prijavljali sami s QR kodo. Za izhod pritisni Esc in vpiši geslo zaposlenega.")))
                return;

            using (KioskObrazec kiosk = new KioskObrazec())
            {
                kiosk.ShowDialog(FindForm());
            }
            NaloziPrisotne();
        }
    }
}
