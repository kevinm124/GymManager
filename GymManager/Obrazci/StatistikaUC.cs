using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GymManager.Baza;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Statistika (samo admin): prihodki po mesecih, prihodi po urah dneva in prodane članarine po vrstah.
    public partial class StatistikaUC : UserControl
    {
        private const int MesecevPrihodkov = 6;
        private const int DniZaUre = 30;

        public StatistikaUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);

            GrafPomocnik.Oblikuj(chtPrihodki);
            GrafPomocnik.Oblikuj(chtUre);
            GrafPomocnik.Oblikuj(chtVrste);
            chtPrihodki.ChartAreas[0].AxisY.LabelStyle.Format = "0 €";

            try
            {
                NaloziPrihodke();
                NaloziUre();
                NaloziVrste();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Zgoraj čez celo širino, spodaj dva enaka grafa
        private void StatistikaUC_Resize(object sender, EventArgs e)
        {
            int visinaZgoraj = Math.Max(240, (Height - 16) * 45 / 100);
            int polovica = (Width - 16) / 2;

            pnlPrihodki.SetBounds(0, 0, Width, visinaZgoraj);
            pnlUre.SetBounds(0, visinaZgoraj + 16, polovica, Height - visinaZgoraj - 16);
            pnlVrste.SetBounds(polovica + 16, visinaZgoraj + 16, Width - polovica - 16, Height - visinaZgoraj - 16);
        }

        // Zadnjih 6 mesecev, vključno s tekočim. Meseci brez plačil imajo stolpec 0.
        private void NaloziPrihodke()
        {
            DateTime tekoci = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime prvi = tekoci.AddMonths(-(MesecevPrihodkov - 1));
            Dictionary<string, double> prihodki = StatistikaBaza.PrihodkiPoMesecih(prvi, tekoci.AddMonths(1));

            CultureInfo kultura = new CultureInfo(Jezik.Trenutni == "en" ? "en-GB" : "sl-SI");
            Series serija = chtPrihodki.Series[0];
            serija.Points.Clear();

            for (DateTime mesec = prvi; mesec <= tekoci; mesec = mesec.AddMonths(1))
            {
                double vsota;
                if (!prihodki.TryGetValue(mesec.ToString("yyyy-MM"), out vsota))
                    vsota = 0;
                serija.Points.AddXY(mesec.ToString("MMM yyyy", kultura), vsota);
            }
        }

        // Ob kateri uri pride največ ljudi. Prikažemo le ure 6–22 (ponoči je fitnes zaprt).
        private void NaloziUre()
        {
            int[] ure = StatistikaBaza.ObiskiPoUrah(DateTime.Today.AddDays(-(DniZaUre - 1)), DateTime.Today.AddDays(1));

            Series serija = chtUre.Series[0];
            serija.Points.Clear();
            for (int ura = 6; ura <= 22; ura++)
                serija.Points.AddXY(ura.ToString(), ure[ura]);

            chtUre.ChartAreas[0].AxisX.Interval = 2;   // oznaka vsako drugo uro, da ni gneče
        }

        private void NaloziVrste()
        {
            DateTime zacetekLeta = new DateTime(DateTime.Today.Year, 1, 1);
            Dictionary<string, int> vrste = StatistikaBaza.ProdajaPoVrstah(zacetekLeta, zacetekLeta.AddYears(1));

            Series serija = chtVrste.Series[0];
            serija.Points.Clear();

            int i = 0;
            foreach (KeyValuePair<string, int> par in vrste)
            {
                int indeks = serija.Points.AddXY(Jezik.T(par.Key), par.Value);
                serija.Points[indeks].Color = GrafPomocnik.Barve[i % GrafPomocnik.Barve.Length];
                serija.Points[indeks].LegendText = Jezik.T(par.Key) + " (" + par.Value + ")";
                // Na temnih odtenkih (indeks 2 in 4) svetla številka, na svetlih temna
                int barva = i % GrafPomocnik.Barve.Length;
                serija.Points[indeks].LabelForeColor = (barva == 2 || barva == 4) ? Tema.Besedilo : Tema.BesediloNaPoudarku;
                i++;
            }

            chtVrste.Visible = vrste.Count > 0;
            lblVrsteNiPodatkov.Visible = vrste.Count == 0;
        }
    }
}
