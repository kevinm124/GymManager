using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace GymManager.Pomocniki
{
    // Skupni videz grafov (Chart iz System.Windows.Forms.DataVisualization),
    // da se vsi ujemajo s temo: ozadje kartice, sive oznake, zeleni stolpci.
    public static class GrafPomocnik
    {
        // Odtenki zelene za tortni graf (vsak kos svoja barva)
        public static readonly Color[] Barve =
        {
            Tema.Barva("#22C55E"), Tema.Barva("#86EFAC"), Tema.Barva("#15803D"),
            Tema.Barva("#4ADE80"), Tema.Barva("#166534"), Tema.Barva("#BBF7D0")
        };

        public static void Oblikuj(Chart graf)
        {
            graf.BackColor = Tema.Povrsina;
            Font pisava = new Font("Segoe UI", 9F);

            foreach (ChartArea obmocje in graf.ChartAreas)
            {
                obmocje.BackColor = Tema.Povrsina;
                foreach (Axis os in new[] { obmocje.AxisX, obmocje.AxisY })
                {
                    os.LineColor = Tema.Robovi;
                    os.LabelStyle.ForeColor = Tema.BesediloSekundarno;
                    os.LabelStyle.Font = pisava;
                    os.MajorTickMark.LineColor = Tema.Robovi;
                    os.MajorGrid.LineColor = Tema.Robovi;
                }
                obmocje.AxisX.MajorGrid.Enabled = false;
                obmocje.AxisX.Interval = 1;   // oznaka pod vsakim stolpcem
            }

            foreach (Legend legenda in graf.Legends)
            {
                legenda.BackColor = Tema.Povrsina;
                legenda.ForeColor = Tema.Besedilo;
                legenda.Font = new Font("Segoe UI", 10F);
            }

            foreach (Series serija in graf.Series)
            {
                serija.Color = Tema.Poudarek;
                serija.Font = pisava;
                serija.LabelForeColor = Tema.Besedilo;
            }
        }
    }
}
