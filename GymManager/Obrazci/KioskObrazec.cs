using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Kiosk način: okno čez cel zaslon za računalnik pri vhodu.
    //   - slika s spletne kamere (AForge), na njej sproti iščemo QR kodo (ZXing)
    //   - ko je koda prebrana: ista pravila kot ročni prihod (Vstop.PreveriVstop)
    //   - če je član že v fitnesu, ista koda zabeleži odhod ("Nasvidenje, Ana!")
    //   - 3 sekunde velik rezultat (zeleno "Dobrodošel, Ana!" ali rdeče z razlogom), nato spet čakanje
    //   - ročni vnos kode: deluje tudi z USB čitalcem, ki kodo "natipka" kot tipkovnica in pritisne Enter
    //   - izhod (Esc) samo z geslom receptorja ali administratorja
    public partial class KioskObrazec : Form
    {
        private const int MinutDoOdhoda = 2;   // odhod je mogoč najprej 2 minuti po prihodu

        private VideoCaptureDevice kamera;
        private DateTime zadnjeBranje = DateTime.MinValue;   // kdaj smo nazadnje poskusili prebrati sliko
        private bool beremo = false;                         // trenutno dekodiramo (ne začnemo drugega)
        private bool zapiramo = false;
        private bool izhodDovoljen = false;

        // Za zaščito pred dvojnim branjem (glej JePonovnoSkeniranje)
        private string zadnjaKoda;
        private DateTime zadnjiCas;

        public KioskObrazec()
        {
            InitializeComponent();

            lblLogo.Text = Nastavitve.Preberi("ime_fitnesa", "GymManager");
            lblUra.Text = DateTime.Now.ToString("HH:mm");

            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
        }

        private void KioskObrazec_Load(object sender, EventArgs e)
        {
            ZazeniKamero();
            txtKoda.Focus();
        }

        // Kamera levo zavzame približno polovico širine, rezultat desno preostanek
        private void KioskObrazec_Resize(object sender, EventArgs e)
        {
            int zgoraj = pnlGlava.Bottom + 10;
            int visina = pnlSpodaj.Top - zgoraj - 10;
            int sirina = (ClientSize.Width - 40 * 2 - 24) / 2;

            pnlKamera.SetBounds(40, zgoraj, sirina, visina);
            pnlDesno.SetBounds(pnlKamera.Right + 24, zgoraj, ClientSize.Width - 40 - pnlKamera.Right - 24, visina);
        }

        // Slika in besedilo rezultata ostaneta na sredini, ko se velikost spremeni
        private void pnlRezultat_Resize(object sender, EventArgs e)
        {
            int sredina = pnlRezultat.Width / 2;
            int zgoraj = Math.Max(20, (pnlRezultat.Height - 400) / 2);
            picClan.Location = new Point(sredina - picClan.Width / 2, zgoraj);
            lblRezultatNaslov.SetBounds(20, picClan.Bottom + 24, pnlRezultat.Width - 40, 70);
            lblRezultatOpis.SetBounds(20, lblRezultatNaslov.Bottom + 8, pnlRezultat.Width - 40, 130);
        }

        private void tmrUra_Tick(object sender, EventArgs e)
        {
            lblUra.Text = DateTime.Now.ToString("HH:mm");
        }

        // ===== Kamera =====

        private void ZazeniKamero()
        {
            try
            {
                // Seznam vseh kamer v računalniku
                FilterInfoCollection kamere = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (kamere.Count == 0)
                {
                    lblKameraStatus.Text = Jezik.T("Kamera ni na voljo – uporabi ročni vnos ali USB čitalec.");
                    return;
                }

                kamera = new VideoCaptureDevice(kamere[0].MonikerString);
                kamera.NewFrame += Kamera_NewFrame;
                kamera.Start();
                lblKameraStatus.Text = kamere[0].Name;
            }
            catch (Exception ex)
            {
                lblKameraStatus.Text = Jezik.T("Kamere ni bilo mogoče zagnati:") + " " + ex.Message;
            }
        }

        // Pokliče se za vsako sliko s kamere, a v DRUGI niti (ne v niti obrazca).
        // Zato kontrol tu ne smemo spreminjati neposredno, ampak prek BeginInvoke.
        private void Kamera_NewFrame(object sender, NewFrameEventArgs e)
        {
            if (zapiramo)
                return;

            Bitmap slika = (Bitmap)e.Frame.Clone();

            // QR kodo iščemo največ ~3x na sekundo (branje je počasno)
            string koda = null;
            if (!beremo && (DateTime.Now - zadnjeBranje).TotalMilliseconds > 300)
            {
                beremo = true;
                zadnjeBranje = DateTime.Now;
                try
                {
                    using (Bitmap kopija = (Bitmap)slika.Clone())
                        koda = QrPomocnik.PreberiQr(kopija);
                }
                catch (Exception)
                {
                    koda = null;
                }
                beremo = false;
            }

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (zapiramo)
                    {
                        slika.Dispose();
                        return;
                    }

                    Image stara = picKamera.Image;
                    picKamera.Image = slika;
                    if (stara != null)
                        stara.Dispose();

                    if (koda != null)
                        ObdelajKodo(koda);
                }));
            }
            catch (InvalidOperationException)
            {
                // Obrazec se je že zaprl
                slika.Dispose();
            }
        }

        private void UstaviKamero()
        {
            if (kamera == null)
                return;

            kamera.NewFrame -= Kamera_NewFrame;
            kamera.SignalToStop();
            kamera = null;
        }

        // ===== Obdelava kode =====

        // Zaščita pred dvojnim branjem: kamera isto kodo prebere večkrat na sekundo.
        // Ista koda v manj kot 5 sekundah -> true (prezremo), sicer si jo zapomnimo.
        private bool JePonovnoSkeniranje(string koda)
        {
            if( koda == zadnjaKoda && (DateTime.Now - zadnjiCas).TotalSeconds < 5)
            {
                return true;
            }
            zadnjaKoda = koda;
            zadnjiCas = DateTime.Now;

            return false;
        }

        private void ObdelajKodo(string koda)
        {
            koda = koda.Trim();
            if (koda.Length == 0 || JePonovnoSkeniranje(koda))
                return;

            try
            {
                Uporabnik clan = UporabnikiBaza.PoisciPoQrKodi(koda);
                if (clan == null || clan.Vloga != Pravice.Clan)
                {
                    PrikaziRezultat(false, Jezik.T("Neznana koda"), Jezik.T("Ta QR koda ne pripada nobenemu članu. Obrni se na recepcijo."), null);
                    return;
                }

                // Če je član že v fitnesu, pomeni skeniranje ODHOD
                Obisk odprt = ObiskiBaza.OdprtObisk(clan.Id);
                if (odprt != null)
                {
                    ObdelajOdhod(clan, odprt);
                    return;
                }

                // Ista pravila kot pri ročnem prihodu na recepciji
                string razlog = Vstop.PreveriVstop(clan.Id);
                if (razlog == null)
                {
                    ObiskiBaza.ZabeleziPrihod(clan.Id, Seja.Uporabnik.Id);
                    PrikaziRezultat(true, Jezik.T("Dobrodošel, {0}!", clan.Ime),
                        Jezik.T("Prihod ob {0}. Dobro vadbo!", Oblika.Ura(DateTime.Now)), clan);
                }
                else
                {
                    PrikaziRezultat(false, Jezik.T("Vstop ni dovoljen"), razlog + "\n" + Jezik.T("Obrni se na recepcijo."), clan);
                }
            }
            catch (Exception ex)
            {
                PrikaziRezultat(false, Jezik.T("Napaka"), ex.Message, null);
            }
        }

        // Odhod: zapremo obisk in povemo, koliko časa je bil član v fitnesu.
        // Če je prišel pred manj kot MinutDoOdhoda minutami, odhoda NE zabeležimo –
        // verjetno je samo predolgo držal telefon pred kamero (sicer bi ga takoj "odjavili").
        private void ObdelajOdhod(Uporabnik clan, Obisk odprt)
        {
            if ((DateTime.Now - odprt.Prihod).TotalMinutes < MinutDoOdhoda)
            {
                PrikaziRezultat(true, Jezik.T("Že si v fitnesu"),
                    Jezik.T("Prihod ob {0}. Ob odhodu znova pokaži kodo.", Oblika.Ura(odprt.Prihod)), clan);
                return;
            }

            ObiskiBaza.ZabeleziOdhod(odprt.Id);
            PrikaziRezultat(true, Jezik.T("Nasvidenje, {0}!", clan.Ime),
                Jezik.T("V fitnesu si bil {0}. Se vidimo!", odprt.TrajanjeBesedilo), clan);
        }

        // Velik rezultat za 3 sekunde, nato spet "Pokaži svojo QR kodo"
        private void PrikaziRezultat(bool dovoljeno, string naslov, string opis, Uporabnik clan)
        {
            Color barva = dovoljeno ? Tema.Poudarek : Tema.Napaka;

            Image slika = clan == null ? null : SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(clan.PotSlike));
            Image stara = picClan.Image;
            picClan.Image = SlikePomocnik.OkroglaSlicica(slika, clan == null ? "?" : clan.Ime, clan == null ? "" : clan.Priimek, picClan.Width);
            if (slika != null) slika.Dispose();
            if (stara != null) stara.Dispose();

            lblRezultatNaslov.Text = (dovoljeno ? "✓  " : "✕  ") + naslov;
            lblRezultatNaslov.ForeColor = barva;
            lblRezultatOpis.Text = opis;
            pnlRezultat.BackColor = Color.FromArgb(
                Tema.Povrsina.R + (barva.R - Tema.Povrsina.R) * 15 / 100,
                Tema.Povrsina.G + (barva.G - Tema.Povrsina.G) * 15 / 100,
                Tema.Povrsina.B + (barva.B - Tema.Povrsina.B) * 15 / 100);

            pnlCakanje.Visible = false;
            pnlRezultat.Visible = true;
            pnlRezultat_Resize(null, EventArgs.Empty);

            tmrRezultat.Stop();
            tmrRezultat.Start();
        }

        private void tmrRezultat_Tick(object sender, EventArgs e)
        {
            tmrRezultat.Stop();
            pnlRezultat.Visible = false;
            pnlCakanje.Visible = true;
            txtKoda.Focus();
        }

        // ===== Ročni vnos (tudi USB čitalec) =====

        private void txtKoda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            btnVnesi_Click(sender, e);
        }

        private void btnVnesi_Click(object sender, EventArgs e)
        {
            string koda = txtKoda.Text;
            txtKoda.Clear();
            ObdelajKodo(koda);
            txtKoda.Focus();
        }

        // ===== Izhod samo z geslom zaposlenega =====

        private void KioskObrazec_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                ZahtevajIzhod();
            }
        }

        private void ZahtevajIzhod()
        {
            using (GesloObrazec okno = new GesloObrazec())
            {
                if (okno.ShowDialog(this) != DialogResult.OK)
                    return;

                if (JeGesloZaposlenega(okno.Geslo))
                {
                    izhodDovoljen = true;
                    Close();
                }
                else
                {
                    Sporocilo.Opozorilo(Jezik.T("Napačno geslo."));
                }
            }
        }

        // Ali geslo pripada kateremu koli aktivnemu receptorju ali adminu?
        private static bool JeGesloZaposlenega(string geslo)
        {
            if (string.IsNullOrEmpty(geslo))
                return false;

            foreach (Uporabnik z in UporabnikiBaza.PreberiZaposlene())
            {
                if (z.Aktiven && BCrypt.Net.BCrypt.Verify(geslo, z.GesloHash))
                    return true;
            }
            return false;
        }

        // Okna ni mogoče zapreti (npr. z Alt+F4), dokler zaposleni ne vpiše gesla
        private void KioskObrazec_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!izhodDovoljen && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                ZahtevajIzhod();
                return;
            }

            zapiramo = true;
            UstaviKamero();
        }

        private void KioskObrazec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Image slika = picKamera.Image;
            picKamera.Image = null;
            if (slika != null)
                slika.Dispose();
        }
    }
}
