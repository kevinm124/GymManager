using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Kontrole
{
    // Gumb z zaobljenimi robovi v barvah teme.
    //   Sekundarni = false -> zelen gumb s temnim besedilom (glavno dejanje, npr. "Shrani")
    //   Sekundarni = true  -> obrobljen gumb (npr. "Prekliči")
    // Ob prehodu z miško postane svetlejši.
    public class ZeleniGumb : Button
    {
        private bool sekundarni = false;
        private bool miskaNad = false;

        [Category("Videz"), Description("Obrobljen (sekundarni) gumb namesto zelenega.")]
        public bool Sekundarni
        {
            get { return sekundarni; }
            set { sekundarni = value; Invalidate(); }
        }

        public ZeleniGumb()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Tema.PisavaKrepka;
            Cursor = Cursors.Hand;
            Size = new Size(140, 40);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            miskaNad = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            miskaNad = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        // Gumb narišemo v celoti sami
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Vogali: narišemo ozadje starša (deluje tudi, ko je gumb na fotografiji)
            ButtonRenderer.DrawParentBackground(g, ClientRectangle, this);

            // Ali je starš prosojen (npr. gumb leži na sliki v uvodu)
            bool naSliki = Parent == null || Parent.BackColor.A < 255;

            Color ozadje;
            Color besedilo;
            Color rob;

            if (!Enabled)
            {
                ozadje = Tema.Povrsina2;
                besedilo = Tema.BesediloSekundarno;
                rob = Tema.Robovi;
            }
            else if (sekundarni)
            {
                if (miskaNad)
                    ozadje = Tema.Povrsina2;
                else if (naSliki)
                    ozadje = Color.FromArgb(150, Tema.Ozadje); // polprosojno temno
                else
                    ozadje = Parent.BackColor;
                besedilo = Tema.Besedilo;
                rob = miskaNad ? Tema.Poudarek : Tema.Robovi;
            }
            else
            {
                ozadje = miskaNad ? Tema.PoudarekHover : Tema.Poudarek;
                besedilo = Tema.BesediloNaPoudarku;
                rob = ozadje;
            }

            Rectangle okvir = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath pot = ZaobljenPanel.UstvariZaobljenPravokotnik(okvir, 8))
            using (SolidBrush copic = new SolidBrush(ozadje))
            using (Pen pero = new Pen(rob, 1))
            {
                g.FillPath(copic, pot);
                g.DrawPath(pero, pot);
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, besedilo,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
