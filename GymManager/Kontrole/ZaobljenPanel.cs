using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Kontrole
{
    // Kartica: panel z zaobljenimi robovi, barvo površine in tankim robom.
    // Po prvem prevajanju (Build) se pojavi v Toolboxu in jo lahko povlečeš na obrazec.
    public class ZaobljenPanel : Panel
    {
        private int polmer = 14;

        [Category("Videz"), Description("Polmer zaobljenih robov v pikslih.")]
        public int Polmer
        {
            get { return polmer; }
            set { polmer = value; Invalidate(); }
        }

        public ZaobljenPanel()
        {
            // DoubleBuffered = brez utripanja, ResizeRedraw = ob spremembi velikosti se nariše znova
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Tema.Povrsina;
            Padding = new Padding(16);
        }

        // Narišemo ozadje sami: najprej vogale v barvi starša, nato zaobljen pravokotnik
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color barvaStarsa = Parent != null ? Parent.BackColor : Tema.Ozadje;
            g.Clear(barvaStarsa);

            Rectangle okvir = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath pot = UstvariZaobljenPravokotnik(okvir, polmer))
            using (SolidBrush copic = new SolidBrush(Tema.Povrsina))
            using (Pen pero = new Pen(Tema.Robovi, 1))
            {
                g.FillPath(copic, pot);
                g.DrawPath(pero, pot);
            }
        }

        // Pravokotnik z zaobljenimi vogali (štirje loki, ki jih povežemo).
        // Uporablja ga tudi ZeleniGumb.
        public static GraphicsPath UstvariZaobljenPravokotnik(Rectangle r, int polmer)
        {
            GraphicsPath pot = new GraphicsPath();
            int d = polmer * 2;

            if (polmer <= 0)
            {
                pot.AddRectangle(r);
                return pot;
            }

            pot.AddArc(r.X, r.Y, d, d, 180, 90);                  // zgoraj levo
            pot.AddArc(r.Right - d, r.Y, d, d, 270, 90);          // zgoraj desno
            pot.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);   // spodaj desno
            pot.AddArc(r.X, r.Bottom - d, d, d, 90, 90);          // spodaj levo
            pot.CloseFigure();
            return pot;
        }
    }
}
