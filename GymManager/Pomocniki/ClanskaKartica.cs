using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using GymManager.Kontrole;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Natisne člansko kartico (velikost bančne kartice 85,6 x 54 mm) z imenom, ID-jem in QR kodo.
    // Uporabimo PrintDocument: v predogledu lahko uporabnik izbere tiskalnik ali "Microsoft Print to PDF".
    public static class ClanskaKartica
    {
        public static void Natisni(Uporabnik clan, IWin32Window lastnik)
        {
            PrintDocument dokument = new PrintDocument();
            dokument.DocumentName = Jezik.T("Članska kartica") + " – " + clan.PolnoIme;
            dokument.PrintPage += (s, e) => NarisiKartico(e.Graphics, clan);

            using (PrintPreviewDialog predogled = new PrintPreviewDialog())
            {
                predogled.Document = dokument;
                predogled.Width = 900;
                predogled.Height = 700;
                predogled.ShowDialog(lastnik);
            }
            dokument.Dispose();
        }

        // Enote pri tiskanju so stotinke palca: 85,6 mm = 337, 54 mm = 213
        private static void NarisiKartico(Graphics g, Uporabnik clan)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle kartica = new Rectangle(60, 60, 337, 213);
            string imeFitnesa = Nastavitve.Preberi("ime_fitnesa", "GymManager");

            using (GraphicsPath pot = ZaobljenPanel.UstvariZaobljenPravokotnik(kartica, 14))
            using (SolidBrush ozadje = new SolidBrush(Color.FromArgb(11, 15, 14)))
            using (Pen rob = new Pen(Color.FromArgb(38, 49, 45), 1))
            {
                g.FillPath(ozadje, pot);
                g.DrawPath(rob, pot);
            }

            // Zelen trak na levi
            using (SolidBrush zelena = new SolidBrush(Color.FromArgb(34, 197, 94)))
                g.FillRectangle(zelena, kartica.X + 16, kartica.Y + 20, 4, 40);

            using (Font naslov = new Font("Segoe UI Semibold", 11f))
            using (Font ime = new Font("Segoe UI Semibold", 13f))
            using (Font majhno = new Font("Segoe UI", 7.5f))
            using (SolidBrush belo = new SolidBrush(Color.FromArgb(232, 240, 236)))
            using (SolidBrush sivo = new SolidBrush(Color.FromArgb(138, 154, 148)))
            using (SolidBrush zelena = new SolidBrush(Color.FromArgb(34, 197, 94)))
            {
                g.DrawString(imeFitnesa, naslov, belo, kartica.X + 26, kartica.Y + 18);
                g.DrawString(Jezik.T("ČLANSKA KARTICA"), majhno, zelena, kartica.X + 28, kartica.Y + 42);

                g.DrawString(clan.PolnoIme, ime, belo, new RectangleF(kartica.X + 22, kartica.Y + 120, 190, 26));
                g.DrawString("ID " + clan.Id + "   ·   " + clan.Email, majhno, sivo, new RectangleF(kartica.X + 24, kartica.Y + 148, 200, 16));
                g.DrawString(Jezik.T("Pokaži kodo ob vhodu."), majhno, sivo, kartica.X + 24, kartica.Y + 186);
            }

            // QR koda na beli podlagi desno
            using (Bitmap qr = QrPomocnik.UstvariQr(clan.QrKoda, 8))
            {
                Rectangle podlaga = new Rectangle(kartica.Right - 128, kartica.Y + 46, 112, 112);
                g.FillRectangle(Brushes.White, podlaga);
                g.InterpolationMode = InterpolationMode.NearestNeighbor; // ostri robovi kvadratkov
                g.DrawImage(qr, Rectangle.Inflate(podlaga, -4, -4));
            }
        }
    }
}
