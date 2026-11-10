using System;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Kontrole;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // ZAČASNI obrazec za fazo 1: tu preizkusimo temo, lastne kontrole, bazo in preklop jezika.
    // Kontrole so v Designerju (PreizkusObrazec.Designer.cs), tukaj je samo logika.
    // Kartice s cenikom se ustvarijo v kodi, ker so odvisne od podatkov v bazi.
    // V fazi 3 ga zamenja ZacetniObrazec.
    public partial class PreizkusObrazec : Form
    {
        private static readonly CultureInfo slovenskaKultura = new CultureInfo("sl-SI");

        public PreizkusObrazec()
        {
            InitializeComponent();

            cmbStatus.SelectedIndex = 0;

            // Testni podatki za tabelo
            dgvPreizkus.Rows.Add("Ana Novak", "Mesečna", "15. 12. 2026", "Aktivna");
            dgvPreizkus.Rows.Add("Luka Kovač", "Letna", "-", "Čaka na plačilo");
            dgvPreizkus.Rows.Add("Maja Horvat", "Dnevna", "2. 11. 2026", "Potekla");

            // Najprej prevedemo besedila iz Designerja, nato nastavimo dinamična besedila
            Jezik.PrevediKontrole(this);
            NastaviDinamicnaBesedila();
            Tema.Uporabi(this);

            Jezik.JezikSpremenjen += Jezik_JezikSpremenjen;
        }

        // Besedila, ki jih nastavi koda (odvisna od stanja ali podatkov iz baze)
        private void NastaviDinamicnaBesedila()
        {
            btnTema.Text = Tema.JeTemna ? Jezik.T("Svetla tema") : Jezik.T("Temna tema");
            btnJezik.Text = Jezik.JeAnglescina ? "SL" : "EN";
            NaloziKartice();
        }

        // Prebere vrste članarin iz baze in za vsako ustvari kartico
        private void NaloziKartice()
        {
            // Stare kartice odstranimo in sprostimo
            while (flpKartice.Controls.Count > 0)
                flpKartice.Controls[0].Dispose();

            try
            {
                using (var povezava = PovezavaBaze.PridobiPovezavo())
                {
                    povezava.Open();
                    string sql = "SELECT naziv, trajanje_dni, cena, opis, priporocena FROM vrste_clanarin WHERE aktivna = 1 ORDER BY trajanje_dni";
                    using (var ukaz = new SQLiteCommand(sql, povezava))
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                        {
                            string naziv = bralec["naziv"].ToString();
                            int trajanje = Convert.ToInt32(bralec["trajanje_dni"]);
                            double cena = Convert.ToDouble(bralec["cena"]);
                            string opis = bralec["opis"].ToString();
                            bool priporocena = Convert.ToInt32(bralec["priporocena"]) == 1;

                            flpKartice.Controls.Add(UstvariKartico(naziv, trajanje, cena, opis, priporocena));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }

            if (flpKartice.Controls.Count == 0)
            {
                Label lblPrazno = new Label
                {
                    Text = Jezik.T("V bazi ni vrst članarin."),
                    ForeColor = Tema.Opozorilo,
                    AutoSize = true
                };
                flpKartice.Controls.Add(lblPrazno);
            }
        }

        private ZaobljenPanel UstvariKartico(string naziv, int trajanje, double cena, string opis, bool priporocena)
        {
            ZaobljenPanel kartica = new ZaobljenPanel { Size = new Size(320, 220), Margin = new Padding(0, 0, 20, 0) };

            Label lblNaziv = new Label { Text = Jezik.T(naziv), Tag = "podnaslov", AutoSize = true, Location = new Point(20, 18) };
            Label lblCena = new Label
            {
                Text = cena.ToString("N2", slovenskaKultura) + " €",
                Font = new Font("Segoe UI Semibold", 24f),
                Tag = "poudarek",
                AutoSize = true,
                Location = new Point(18, 50)
            };
            string besediloTrajanja = trajanje == 1 ? Jezik.T("1 dan") : Jezik.T("{0} dni", trajanje);
            Label lblTrajanje = new Label { Text = besediloTrajanja, Tag = "sekundarno", AutoSize = true, Location = new Point(22, 98) };
            Label lblOpisKartice = new Label { Text = Jezik.T(opis), Tag = "sekundarno", AutoSize = true, Location = new Point(22, 122) };

            ZeleniGumb btnIzberi = new ZeleniGumb
            {
                Text = Jezik.T("Izberi"),
                Sekundarni = !priporocena,
                Location = new Point(20, 160),
                Size = new Size(280, 40)
            };
            btnIzberi.Click += (s, e) => Sporocilo.Info(Jezik.T("Izbrali ste: {0}", Jezik.T(naziv)));

            kartica.Controls.Add(lblNaziv);
            kartica.Controls.Add(lblCena);
            kartica.Controls.Add(lblTrajanje);
            kartica.Controls.Add(lblOpisKartice);
            kartica.Controls.Add(btnIzberi);

            if (priporocena)
            {
                Label lblPriporoceno = new Label
                {
                    Text = Jezik.T("Priporočeno"),
                    Tag = "poudarek",
                    Font = Tema.PisavaKrepka,
                    AutoSize = true,
                    Location = new Point(200, 22)
                };
                kartica.Controls.Add(lblPriporoceno);
            }

            Tema.Uporabi(kartica);
            return kartica;
        }

        // Statusi v tabeli: prevedeni in obarvani (zelena / oranžna / rdeča)
        private void dgvPreizkus_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null)
                return;

            string vrednost = e.Value.ToString();

            if (dgvPreizkus.Columns[e.ColumnIndex].Name == "colStatus")
            {
                // V izbrani (zeleni) vrstici ostane besedilo temno, sicer se zelena ne bi videla
                e.CellStyle.SelectionForeColor = Tema.BesediloNaPoudarku;

                if (vrednost == "Aktivna")
                    e.CellStyle.ForeColor = Tema.Poudarek;
                else if (vrednost == "Čaka na plačilo")
                    e.CellStyle.ForeColor = Tema.Opozorilo;
                else if (vrednost == "Potekla")
                    e.CellStyle.ForeColor = Tema.Napaka;
            }

            e.Value = Jezik.T(vrednost);
            e.FormattingApplied = true;
        }

        // Vrednosti v ComboBoxu ostanejo slovenske (za SQL), prevede se samo prikaz
        private void cmbStatus_Format(object sender, ListControlConvertEventArgs e)
        {
            e.Value = Jezik.T(e.ListItem.ToString());
        }

        private void btnPrimarni_Click(object sender, EventArgs e)
        {
            Sporocilo.Info(Jezik.T("Primarni gumb deluje."));
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            Tema.JeTemna = !Tema.JeTemna;
            Nastavitve.Shrani("tema", Tema.JeTemna ? "temna" : "svetla");

            Tema.Uporabi(this);
            NastaviDinamicnaBesedila();
            Invalidate(true); // ponovno nariši vse kontrole (tudi kartice in gumbe)
        }

        private void btnJezik_Click(object sender, EventArgs e)
        {
            Jezik.Nastavi(Jezik.JeAnglescina ? Jezik.Slovenscina : Jezik.Anglescina);
        }

        private void Jezik_JezikSpremenjen(object sender, EventArgs e)
        {
            Jezik.PrevediKontrole(this);
            NastaviDinamicnaBesedila();
            dgvPreizkus.Invalidate();
        }

        // Ob zaprtju se odjavimo od dogodka, da Jezik ne kliče zaprtega obrazca
        private void PreizkusObrazec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Jezik.JezikSpremenjen -= Jezik_JezikSpremenjen;
        }
    }
}
