using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Kontrole
{
    // En gumb v stranskem meniju: simbol + besedilo.
    // Aktiven gumb ima zeleno črto na levi in svetlejše ozadje.
    public class MeniGumb : Control
    {
        private bool aktiven = false;
        private bool miskaNad = false;
        private string simbol = "";

        // Simbol iz pisave "Segoe MDL2 Assets" (vgrajena v Windows 10), npr. "" = hiša
        private static readonly Font pisavaSimbolov = new Font("Segoe MDL2 Assets", 12f);

        [Category("Videz")]
        public bool Aktiven
        {
            get { return aktiven; }
            set { aktiven = value; Invalidate(); }
        }

        [Category("Videz")]
        public string Simbol
        {
            get { return simbol; }
            set { simbol = value; Invalidate(); }
        }

        // Ime razdelka, ki ga gumb odpre (npr. "clani")
        public string Razdelek { get; set; }

        public MeniGumb()
        {
            // Rišemo sami, brez utripanja
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Size = new Size(216, 44);
            Font = Tema.Pisava;
            Cursor = Cursors.Hand;
            Margin = new Padding(12, 2, 12, 2);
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

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Color ozadje = Parent != null ? Parent.BackColor : Tema.Povrsina;
            if (aktiven || miskaNad)
                ozadje = Tema.Povrsina2;
            g.Clear(ozadje);

            // Zelena črta na levi za aktiven razdelek
            if (aktiven)
            {
                using (SolidBrush zelena = new SolidBrush(Tema.Poudarek))
                {
                    g.FillRectangle(zelena, 0, 8, 4, Height - 16);
                }
            }

            Color barvaBesedila = aktiven ? Tema.Besedilo : Tema.BesediloSekundarno;
            Color barvaSimbola = aktiven ? Tema.Poudarek : Tema.BesediloSekundarno;

            Rectangle mestoSimbola = new Rectangle(16, 0, 28, Height);
            Rectangle mestoBesedila = new Rectangle(52, 0, Width - 56, Height);

            TextRenderer.DrawText(g, simbol, pisavaSimbolov, mestoSimbola, barvaSimbola,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, Text, aktiven ? Tema.PisavaKrepka : Font, mestoBesedila, barvaBesedila,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
