using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Kontrole;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Začetni zaslon (landing page) za goste. Ena dolga stran, ki se drsi:
    // uvod -> o nas -> ponudba -> cenik -> urnik -> kontakt.
    // Statični deli so v Designerju, kartice (statistika, ponudba, cenik, urnik) pa
    // ustvari koda, ker so odvisne od podatkov v bazi.
    public partial class ZacetniObrazec : Form
    {
        // Besedilo na fotografiji je vedno svetlo (tudi v svetli temi)
        private static readonly Color svetloBesedilo = Tema.Barva("#E8F0EC");
        private static readonly Color svetloSivo = Tema.Barva("#B4C2BC");

        public ZacetniObrazec()
        {
            InitializeComponent();

            // Fotografija v uvodu (če je ni, ostane samo temno ozadje)
            pnlUvod.Slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PoisciSliko("Zacetna", "uvod"));

            Jezik.PrevediKontrole(this);
            NaloziVsebino();

            Jezik.JezikSpremenjen += Jezik_JezikSpremenjen;
        }

        // Nastavi vsa besedila iz nastavitev in ustvari kartice. Kliče se tudi ob menjavi jezika.
        private void NaloziVsebino()
        {
            string imeFitnesa = Nastavitve.Preberi("ime_fitnesa", "GymManager");

            Text = imeFitnesa;
            lblLogoSimbol.Text = "";
            lblLogo.Text = imeFitnesa;
            btnJezik.Text = Jezik.JeAnglescina ? "SL" : "EN";

            // Uvod
            lblUvodNadnaslov.Text = Nastavitve.PreberiBesedilo("uvod_nadnaslov");
            lblUvodNaslov.Text = Nastavitve.PreberiBesedilo("slogan");
            lblUvodOpis.Text = Nastavitve.PreberiBesedilo("uvod_opis");

            // O nas
            lblONasBesedilo.Text = Nastavitve.PreberiBesedilo("o_nas_besedilo");

            // Kontakt (noga)
            lblKontaktIme.Text = imeFitnesa;
            lblKontaktSlogan.Text = Nastavitve.PreberiBesedilo("slogan");
            lblNaslovVrednost.Text = Nastavitve.Preberi("naslov", "");
            lblTelefonVrednost.Text = Nastavitve.Preberi("telefon", "");
            lblEmailVrednost.Text = Nastavitve.Preberi("email", "");
            lblDelovniVrednost.Text = Nastavitve.PreberiBesedilo("delovni_cas");

            try
            {
                NaloziStatistiko();
                NaloziPonudbo();
                NaloziCenik();
                NaloziUrnik();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }

            Tema.Uporabi(this);
            PobarvajUvod();
        }

        // Tema da labelam barvo glede na temo, na fotografiji pa mora biti besedilo vedno svetlo
        private void PobarvajUvod()
        {
            lblUvodNaslov.ForeColor = svetloBesedilo;
            lblUvodOpis.ForeColor = svetloSivo;
            lblUvodNadnaslov.ForeColor = Tema.Barva("#22C55E");
        }

        // Odstrani in sprosti vse kartice iz FlowLayoutPanela
        private static void Izprazni(FlowLayoutPanel panel)
        {
            while (panel.Controls.Count > 0)
                panel.Controls[0].Dispose();
        }

        // ===== O nas: tri kartice s številkami =====
        private void NaloziStatistiko()
        {
            Izprazni(flpStatistika);

            for (int i = 1; i <= 3; i++)
            {
                ZaobljenPanel kartica = new ZaobljenPanel();
                kartica.Size = new Size(170, 160);
                kartica.Margin = new Padding(0, 0, 14, 0);

                Label lblStevilka = new Label();
                lblStevilka.Text = Nastavitve.PreberiBesedilo("stat" + i + "_stevilka");
                lblStevilka.Font = new Font("Segoe UI Semibold", 26f);
                lblStevilka.Tag = "poudarek";
                lblStevilka.AutoSize = true;
                lblStevilka.Location = new Point(18, 26);

                Label lblOpis = new Label();
                lblOpis.Text = Nastavitve.PreberiBesedilo("stat" + i + "_opis");
                lblOpis.Tag = "sekundarno";
                lblOpis.AutoSize = true;
                lblOpis.MaximumSize = new Size(140, 0);
                lblOpis.Location = new Point(20, 88);

                kartica.Controls.Add(lblStevilka);
                kartica.Controls.Add(lblOpis);
                flpStatistika.Controls.Add(kartica);
            }
        }

        // ===== Ponudba: štiri kartice s sliko =====
        private void NaloziPonudbo()
        {
            Izprazni(flpPonudba);

            for (int i = 1; i <= 4; i++)
            {
                ZaobljenPanel kartica = new ZaobljenPanel();
                kartica.Size = new Size(275, 390);
                kartica.Margin = new Padding(0, 0, 20, 0);

                SlikaOzadjePanel slika = new SlikaOzadjePanel();
                slika.Location = new Point(10, 10);
                slika.Size = new Size(255, 200);
                slika.Polmer = 10;
                slika.Zatemnitev = false;
                slika.Slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PoisciSliko("Zacetna", "ponudba" + i));

                Label lblNaslov = new Label();
                lblNaslov.Text = Nastavitve.PreberiBesedilo("ponudba" + i + "_naslov");
                lblNaslov.Tag = "podnaslov";
                lblNaslov.AutoSize = true;
                lblNaslov.Location = new Point(18, 228);

                Label lblOpis = new Label();
                lblOpis.Text = Nastavitve.PreberiBesedilo("ponudba" + i + "_opis");
                lblOpis.Tag = "sekundarno";
                lblOpis.AutoSize = true;
                lblOpis.MaximumSize = new Size(240, 0);
                lblOpis.Location = new Point(20, 264);

                kartica.Controls.Add(slika);
                kartica.Controls.Add(lblNaslov);
                kartica.Controls.Add(lblOpis);
                flpPonudba.Controls.Add(kartica);
            }
        }

        // ===== Cenik: kartica za vsako aktivno vrsto članarine iz baze =====
        private void NaloziCenik()
        {
            Izprazni(flpCenik);

            List<VrstaClanarine> vrste = ClanarineBaza.PreberiAktivneVrste();

            foreach (VrstaClanarine vrsta in vrste)
            {
                flpCenik.Controls.Add(UstvariKarticoCenika(vrsta));
            }

            if (vrste.Count == 0)
            {
                Label lblPrazno = new Label();
                lblPrazno.Text = Jezik.T("V bazi ni vrst članarin.");
                lblPrazno.Tag = "sekundarno";
                lblPrazno.AutoSize = true;
                flpCenik.Controls.Add(lblPrazno);
            }
        }

        private ZaobljenPanel UstvariKarticoCenika(VrstaClanarine vrsta)
        {
            ZaobljenPanel kartica = new ZaobljenPanel();
            kartica.Size = new Size(370, 300);
            kartica.Margin = new Padding(0, 0, 25, 0);

            Label lblNaziv = new Label();
            lblNaziv.Text = Jezik.T(vrsta.Naziv);
            lblNaziv.Tag = "podnaslov";
            lblNaziv.AutoSize = true;
            lblNaziv.Location = new Point(26, 26);

            Label lblCena = new Label();
            lblCena.Text = Oblika.Cena(vrsta.Cena);
            lblCena.Font = new Font("Segoe UI Semibold", 30f);
            lblCena.Tag = "poudarek";
            lblCena.AutoSize = true;
            lblCena.Location = new Point(22, 64);

            Label lblTrajanje = new Label();
            lblTrajanje.Text = vrsta.TrajanjeDni == 1 ? Jezik.T("1 dan") : Jezik.T("{0} dni", vrsta.TrajanjeDni);
            lblTrajanje.Tag = "sekundarno";
            lblTrajanje.AutoSize = true;
            lblTrajanje.Location = new Point(28, 126);

            Label lblOpis = new Label();
            lblOpis.Text = Jezik.T(vrsta.Opis);
            lblOpis.Tag = "sekundarno";
            lblOpis.AutoSize = true;
            lblOpis.MaximumSize = new Size(320, 0);
            lblOpis.Location = new Point(28, 152);

            ZeleniGumb btnIzberi = new ZeleniGumb();
            btnIzberi.Text = Jezik.T("Izberi");
            btnIzberi.Sekundarni = !vrsta.Priporocena;
            btnIzberi.Location = new Point(26, 228);
            btnIzberi.Size = new Size(318, 46);
            // Lambda si "zapomni" vrsto, ki pripada tej kartici
            btnIzberi.Click += (s, e) => OdpriRegistracijo(vrsta);

            kartica.Controls.Add(lblNaziv);
            kartica.Controls.Add(lblCena);
            kartica.Controls.Add(lblTrajanje);
            kartica.Controls.Add(lblOpis);
            kartica.Controls.Add(btnIzberi);

            if (vrsta.Priporocena)
            {
                Label lblPriporoceno = new Label();
                lblPriporoceno.Text = Jezik.T("Priporočeno");
                lblPriporoceno.Tag = "poudarek";
                lblPriporoceno.Font = Tema.PisavaKrepka;
                lblPriporoceno.AutoSize = true;
                lblPriporoceno.Location = new Point(240, 30);
                kartica.Controls.Add(lblPriporoceno);
            }

            return kartica;
        }

        // ===== Urnik: sedem kartic (pon–ned) s termini tega tedna =====
        private void NaloziUrnik()
        {
            Izprazni(flpUrnik);

            DateTime ponedeljek = VadbeBaza.PonedeljekTedna(DateTime.Today);
            List<TerminVadbe> termini = VadbeBaza.PreberiTermineTedna(ponedeljek);

            string[] dnevi = { "Ponedeljek", "Torek", "Sreda", "Četrtek", "Petek", "Sobota", "Nedelja" };

            for (int i = 0; i < 7; i++)
            {
                DateTime dan = ponedeljek.AddDays(i);

                ZaobljenPanel kartica = new ZaobljenPanel();
                kartica.Size = new Size(150, 270);
                kartica.Margin = new Padding(0, 0, i < 6 ? 18 : 0, 0);

                Label lblDan = new Label();
                lblDan.Text = Jezik.T(dnevi[i]);
                lblDan.Font = Tema.PisavaKrepka;
                lblDan.Tag = dan == DateTime.Today ? "poudarek" : null; // današnji dan zeleno
                lblDan.AutoSize = true;
                lblDan.Location = new Point(14, 14);

                Label lblDatum = new Label();
                lblDatum.Text = Oblika.Datum(dan);
                lblDatum.Tag = "sekundarno";
                lblDatum.AutoSize = true;
                lblDatum.Location = new Point(14, 36);

                kartica.Controls.Add(lblDan);
                kartica.Controls.Add(lblDatum);

                // Termini tega dne
                int y = 72;
                int steviloNaDan = 0;
                foreach (TerminVadbe termin in termini)
                {
                    if (termin.Zacetek.Date != dan || y > 220)
                        continue;

                    Label lblUra = new Label();
                    lblUra.Text = Oblika.Ura(termin.Zacetek);
                    lblUra.Tag = "poudarek";
                    lblUra.AutoSize = true;
                    lblUra.Location = new Point(14, y);

                    Label lblVadba = new Label();
                    lblVadba.Text = termin.Naziv;
                    lblVadba.AutoSize = true;
                    lblVadba.MaximumSize = new Size(125, 0);
                    lblVadba.Location = new Point(14, y + 19);

                    kartica.Controls.Add(lblUra);
                    kartica.Controls.Add(lblVadba);
                    y += 48;
                    steviloNaDan++;
                }

                if (steviloNaDan == 0)
                {
                    Label lblNi = new Label();
                    lblNi.Text = Jezik.T("Ni vadb");
                    lblNi.Tag = "sekundarno";
                    lblNi.AutoSize = true;
                    lblNi.Location = new Point(14, 72);
                    kartica.Controls.Add(lblNi);
                }

                flpUrnik.Controls.Add(kartica);
            }
        }

        // ===== Navigacija =====

        // Pomakne stran tako, da je izbran razdelek na vrhu.
        // AutoScrollPosition je negativen, ko je stran pomaknjena, zato ga odštejemo.
        private void PremakniNa(Control razdelek)
        {
            pnlStran.AutoScrollPosition = new Point(0, razdelek.Top - pnlStran.AutoScrollPosition.Y);
        }

        private void lblNavigacija_Click(object sender, EventArgs e)
        {
            if (sender == lblNavONas)
                PremakniNa(pnlONas);
            else if (sender == lblNavPonudba)
                PremakniNa(pnlPonudba);
            else if (sender == lblNavCenik)
                PremakniNa(pnlCenik);
            else if (sender == lblNavUrnik)
                PremakniNa(pnlUrnik);
            else if (sender == lblNavKontakt)
                PremakniNa(pnlKontakt);
            else
                PremakniNa(pnlUvod); // Domov in logo
        }

        // Povezava v meniju se ob prehodu z miško obarva svetleje
        private void lblNavigacija_MouseEnter(object sender, EventArgs e)
        {
            ((Label)sender).ForeColor = Tema.Besedilo;
        }

        private void lblNavigacija_MouseLeave(object sender, EventArgs e)
        {
            ((Label)sender).ForeColor = Tema.BesediloSekundarno;
        }

        private void btnPostaniClan_Click(object sender, EventArgs e)
        {
            PremakniNa(pnlCenik);
        }

        private void btnOglejUrnik_Click(object sender, EventArgs e)
        {
            PremakniNa(pnlUrnik);
        }

        // ===== Prijava, registracija in glavno okno =====

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            OdpriPrijavo();
        }

        // Prijavno okno se odpre kot dialog. Če je prijava uspešna, odpremo glavno okno.
        private void OdpriPrijavo()
        {
            using (PrijavaObrazec prijava = new PrijavaObrazec())
            {
                if (prijava.ShowDialog(this) == DialogResult.OK)
                    OdpriGlavniObrazec();
            }
        }

        // Gost je izbral članarino: okno z zavihkoma "Nov član" / "Že imam račun"
        private void OdpriRegistracijo(VrstaClanarine vrsta)
        {
            using (RegistracijaObrazec registracija = new RegistracijaObrazec(vrsta))
            {
                DialogResult rezultat = registracija.ShowDialog(this);

                if (rezultat == DialogResult.OK && registracija.NovClan != null)
                {
                    // Nov član je takoj prijavljen in vidi svoj profil
                    Seja.Prijavi(registracija.NovClan);
                    OdpriGlavniObrazec();
                }
                else if (registracija.ZeliPrijavo)
                {
                    OdpriPrijavo();
                }
            }
        }

        // Skrije začetni zaslon in odpre glavno okno. Ko se glavno okno zapre:
        //   - pri odjavi se začetni zaslon spet pokaže,
        //   - če ga uporabnik zapre z X, se program konča.
        private void OdpriGlavniObrazec()
        {
            GlavniObrazec glavni = new GlavniObrazec();

            glavni.FormClosed += (s, e) =>
            {
                if (glavni.Odjava)
                {
                    // Uporabnik je morda zamenjal jezik, zato besedila naložimo znova
                    Jezik.PrevediKontrole(this);
                    NaloziVsebino();
                    PremakniNa(pnlUvod);
                    Show();
                }
                else
                {
                    Close();
                }
            };

            Hide();
            glavni.Show();
        }

        // ===== Jezik =====

        private void btnJezik_Click(object sender, EventArgs e)
        {
            Jezik.Nastavi(Jezik.JeAnglescina ? Jezik.Slovenscina : Jezik.Anglescina);
        }

        private void Jezik_JezikSpremenjen(object sender, EventArgs e)
        {
            // Ko je odprto glavno okno, se ta obrazec osveži šele po odjavi
            if (!Visible)
                return;

            Jezik.PrevediKontrole(this);
            NaloziVsebino();
        }

        private void ZacetniObrazec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Jezik.JezikSpremenjen -= Jezik_JezikSpremenjen;
        }
    }
}
