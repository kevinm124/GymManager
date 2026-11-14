using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Kontrole
{
    // Panel s fotografijo v ozadju (uvod na začetni strani).
    // Slika vedno zapolni cel panel (kot "cover" na spletni strani: obreže se, ne raztegne),
    // čez njo pa narišemo temen prehod z leve, da je bel napis vedno berljiv.
    // Labele na tem panelu naj imajo BackColor = Transparent.
    public class SlikaOzadjePanel : Panel
    {
        private Image slika;
        private bool zatemnitev = true;
        private int polmer = 0;

        [Category("Videz")]
        public Image Slika
        {
            get { return slika; }
            set { slika = value; Invalidate(); }
        }

        [Category("Videz"), Description("Temen prehod z leve strani, da je besedilo berljivo.")]
        public bool Zatemnitev
        {
            get { return zatemnitev; }
            set { zatemnitev = value; Invalidate(); }
        }

        [Category("Videz"), Description("Zaobljeni vogali (0 = brez).")]
        public int Polmer
        {
            get { return polmer; }
            set { polmer = value; Invalidate(); }
        }

        public SlikaOzadjePanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Tema.Ozadje;
        }

        // Že narisano ozadje (slika + zatemnitev) za trenutno velikost.
        // Risanje velike slike je počasno, prosojne labele pa ozadje rišejo zelo pogosto,
        // zato ga narišemo samo enkrat in potem le kopiramo.
        private Bitmap pripravljeno;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0)
                return;

            if (pripravljeno == null || pripravljeno.Size != Size)
            {
                if (pripravljeno != null)
                    pripravljeno.Dispose();
                pripravljeno = new Bitmap(Width, Height);
                using (Graphics gb = Graphics.FromImage(pripravljeno))
                    NarisiOzadje(gb);
            }

            e.Graphics.DrawImageUnscaled(pripravljeno, 0, 0);
        }

        // Ob spremembi slike, teme ali lastnosti je treba ozadje narisati znova
        public new void Invalidate()
        {
            if (pripravljeno != null)
            {
                pripravljeno.Dispose();
                pripravljeno = null;
            }
            base.Invalidate(true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && pripravljeno != null)
                pripravljeno.Dispose();
            base.Dispose(disposing);
        }

        private void NarisiOzadje(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Vogali v barvi starša (če je panel zaobljen)
            g.Clear(Parent != null ? Parent.BackColor : Tema.Ozadje);

            Rectangle okvir = new Rectangle(0, 0, Width, Height);
            using (GraphicsPath pot = ZaobljenPanel.UstvariZaobljenPravokotnik(new Rectangle(0, 0, Width - 1, Height - 1), polmer))
            {
                g.SetClip(pot);

                using (SolidBrush ozadje = new SolidBrush(BackColor))
                    g.FillRectangle(ozadje, okvir);

                if (slika != null)
                    g.DrawImage(slika, IzracunajCover(slika.Size, okvir.Size));

                if (zatemnitev && Width > 0)
                {
                    // Z leve skoraj črno, proti desni prosojno
                    using (LinearGradientBrush prehod = new LinearGradientBrush(okvir,
                        Color.FromArgb(235, 11, 15, 14), Color.FromArgb(40, 11, 15, 14), LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(prehod, okvir);
                    }
                }

                g.ResetClip();
            }
        }

        // Izračuna, kje in kako veliko narisati sliko, da pokrije celoten prostor brez raztezanja.
        // Primerjamo razmerji stranic: če je slika "širša" od panela, jo obrežemo levo in desno, sicer zgoraj in spodaj.
        private static Rectangle IzracunajCover(Size slika, Size prostor)
        {
            float faktor = System.Math.Max((float)prostor.Width / slika.Width, (float)prostor.Height / slika.Height);
            int sirina = (int)(slika.Width * faktor);
            int visina = (int)(slika.Height * faktor);
            return new Rectangle((prostor.Width - sirina) / 2, (prostor.Height - visina) / 2, sirina, visina);
        }
    }
}
