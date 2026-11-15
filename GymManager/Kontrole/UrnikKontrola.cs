using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Kontrole
{
    // Tedenski koledar vadb (podobno kot Google Koledar):
    //   stolpci = dnevi (pon–ned), vrstice = ure (6:00–22:00), vsak termin je barvni blok.
    // Kontrolo v celoti narišemo sami (OnPaint), tako kot časovnico v projektu CarRental.
    //   - klik na blok ga izbere (lastnost Izbrani)
    //   - dvoklik na blok sproži TerminDvoklik, dvoklik na prazno mesto pa PraznoDvoklik (z dnem in uro)
    public class UrnikKontrola : Control
    {
        private const int PrvaUra = 6;
        private const int ZadnjaUra = 22;
        private const int SirinaUr = 64;     // levi stolpec z urami
        private const int VisinaGlave = 52;  // zgornja vrstica z dnevi

        private static readonly string[] dnevi = { "Pon", "Tor", "Sre", "Čet", "Pet", "Sob", "Ned" };

        private DateTime ponedeljek = DateTime.Today;
        private List<TerminVadbe> termini = new List<TerminVadbe>();

        // Kje je bil posamezen termin narisan (za klik in namig)
        private readonly Dictionary<TerminVadbe, RectangleF> obmocja = new Dictionary<TerminVadbe, RectangleF>();
        private readonly ToolTip namig = new ToolTip { InitialDelay = 200, ReshowDelay = 100 };
        private TerminVadbe zadnjiNamig;

        public TerminVadbe Izbrani { get; private set; }

        // Id-ji terminov, ki jih označimo kot "prijavljen" (zelen rob in kljukica) – uporablja član
        public HashSet<int> Oznaceni { get; set; } = new HashSet<int>();

        public event EventHandler TerminDvoklik;
        public event EventHandler<DateTime> PraznoDvoklik;

        public UrnikKontrola()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Font = new Font("Segoe UI", 9f);
        }

        public void Nastavi(DateTime ponedeljekTedna, List<TerminVadbe> terminiTedna)
        {
            ponedeljek = ponedeljekTedna.Date;
            termini = terminiTedna;

            // Če izbrani termin ni več v tem tednu, izbire ni več
            if (Izbrani != null && !termini.Exists(t => t.Id == Izbrani.Id))
                Izbrani = null;
            else if (Izbrani != null)
                Izbrani = termini.Find(t => t.Id == Izbrani.Id);

            Invalidate();
        }

        // ===== Geometrija: kje je kateri dan in ura =====

        private float SirinaDneva
        {
            get { return Math.Max(60f, (Width - SirinaUr - 1) / 7f); }
        }

        private float VisinaUre
        {
            get { return Math.Max(28f, (Height - VisinaGlave - 1) / (float)(ZadnjaUra - PrvaUra)); }
        }

        private float YZaCas(DateTime cas)
        {
            double ure = cas.TimeOfDay.TotalHours - PrvaUra;
            return VisinaGlave + (float)(ure * VisinaUre);
        }

        // ===== Risanje =====

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Tema.Povrsina);

            float sirinaDneva = SirinaDneva;
            float visinaUre = VisinaUre;

            using (Pen crta = new Pen(Tema.Robovi))
            using (SolidBrush sivo = new SolidBrush(Tema.BesediloSekundarno))
            using (SolidBrush besedilo = new SolidBrush(Tema.Besedilo))
            using (Font krepko = new Font("Segoe UI Semibold", 10f))
            using (Font majhno = new Font("Segoe UI", 8.5f))
            using (StringFormat sredina = new StringFormat { Alignment = StringAlignment.Center })
            {
                // Današnji stolpec rahlo poudarimo
                for (int d = 0; d < 7; d++)
                {
                    float x = SirinaUr + d * sirinaDneva;
                    if (ponedeljek.AddDays(d) == DateTime.Today)
                    {
                        using (SolidBrush danes = new SolidBrush(Color.FromArgb(18, Tema.Poudarek)))
                            g.FillRectangle(danes, x, 0, sirinaDneva, Height);
                    }
                    g.DrawLine(crta, x, 0, x, Height);
                }

                // Vodoravne črte in ure na levi
                for (int u = PrvaUra; u <= ZadnjaUra; u++)
                {
                    float y = VisinaGlave + (u - PrvaUra) * visinaUre;
                    g.DrawLine(crta, SirinaUr - 6, y, Width, y);
                    if (u < ZadnjaUra)
                        g.DrawString(u.ToString("00") + ":00", majhno, sivo, 12, y + 2);
                }

                // Glava z dnevi
                for (int d = 0; d < 7; d++)
                {
                    DateTime dan = ponedeljek.AddDays(d);
                    float x = SirinaUr + d * sirinaDneva;
                    bool danes = dan == DateTime.Today;
                    using (SolidBrush barva = new SolidBrush(danes ? Tema.Poudarek : Tema.Besedilo))
                    {
                        g.DrawString(Jezik.T(dnevi[d]), krepko, barva, new RectangleF(x, 8, sirinaDneva, 20), sredina);
                        g.DrawString(dan.ToString("d. M."), majhno, danes ? barva : sivo, new RectangleF(x, 28, sirinaDneva, 18), sredina);
                    }
                }
                g.DrawLine(crta, 0, VisinaGlave, Width, VisinaGlave);

                NarisiTermine(g, sirinaDneva);

                // Rdeča črta za trenutni čas (samo v tem tednu)
                if (DateTime.Today >= ponedeljek && DateTime.Today < ponedeljek.AddDays(7)
                    && DateTime.Now.Hour >= PrvaUra && DateTime.Now.Hour < ZadnjaUra)
                {
                    int d = (DateTime.Today - ponedeljek).Days;
                    float x = SirinaUr + d * sirinaDneva;
                    float y = YZaCas(DateTime.Now);
                    using (Pen zdaj = new Pen(Tema.Napaka, 2))
                        g.DrawLine(zdaj, x, y, x + sirinaDneva, y);
                    using (SolidBrush pika = new SolidBrush(Tema.Napaka))
                        g.FillEllipse(pika, x - 4, y - 4, 8, 8);
                }

                if (termini.Count == 0)
                {
                    g.DrawString(Jezik.T("V tem tednu ni terminov. Dvokliknite prazno mesto, da dodate termin."),
                        Font, sivo, SirinaUr + 16, VisinaGlave + 16);
                }
            }
        }

        private void NarisiTermine(Graphics g, float sirinaDneva)
        {
            obmocja.Clear();

            for (int d = 0; d < 7; d++)
            {
                DateTime dan = ponedeljek.AddDays(d);
                List<TerminVadbe> tegaDne = termini.FindAll(t => t.Zacetek.Date == dan);

                // Termini, ki se prekrivajo (npr. dve dvorani ob istem času), gredo vsak v svoj "pas".
                // "Skupina" so termini, ki se med seboj prekrivajo; samo ti si delijo širino stolpca.
                Dictionary<TerminVadbe, int> pas = new Dictionary<TerminVadbe, int>();
                Dictionary<TerminVadbe, int> pasovVSkupini = new Dictionary<TerminVadbe, int>();
                List<TerminVadbe> skupina = new List<TerminVadbe>();
                List<DateTime> konecPasu = new List<DateTime>();
                DateTime konecSkupine = DateTime.MinValue;

                foreach (TerminVadbe t in tegaDne)
                {
                    // Nova skupina, ko se termin začne po koncu vseh prejšnjih
                    if (t.Zacetek >= konecSkupine && skupina.Count > 0)
                    {
                        foreach (TerminVadbe s in skupina)
                            pasovVSkupini[s] = konecPasu.Count;
                        skupina.Clear();
                        konecPasu.Clear();
                    }

                    int i = konecPasu.FindIndex(k => k <= t.Zacetek);
                    if (i < 0)
                    {
                        konecPasu.Add(t.Konec);
                        i = konecPasu.Count - 1;
                    }
                    else
                    {
                        konecPasu[i] = t.Konec;
                    }
                    pas[t] = i;
                    skupina.Add(t);
                    if (t.Konec > konecSkupine)
                        konecSkupine = t.Konec;
                }
                foreach (TerminVadbe s in skupina)
                    pasovVSkupini[s] = konecPasu.Count;

                foreach (TerminVadbe t in tegaDne)
                {
                    float sirinaPasu = (sirinaDneva - 6) / Math.Max(1, pasovVSkupini[t]);
                    float x = SirinaUr + d * sirinaDneva + 3 + pas[t] * sirinaPasu;
                    float y = Math.Max(VisinaGlave, YZaCas(t.Zacetek)) + 1;
                    float visina = Math.Max(22, YZaCas(t.Konec) - y - 2);
                    RectangleF blok = new RectangleF(x, y, sirinaPasu - 3, visina);

                    NarisiBlok(g, t, blok);
                    obmocja[t] = blok;
                }
            }
        }

        private void NarisiBlok(Graphics g, TerminVadbe t, RectangleF blok)
        {
            Color barva = string.IsNullOrEmpty(t.Barva) ? Tema.Poudarek : Tema.Barva(t.Barva);
            bool koncan = t.Konec < DateTime.Now;
            bool sivo = t.Odpovedan || koncan;
            if (sivo)
                barva = Tema.BesediloSekundarno;

            using (GraphicsPath pot = ZaobljenPanel.UstvariZaobljenPravokotnik(Rectangle.Round(blok), 6))
            {
                // Prosojno polnilo v barvi vadbe + polna črta na levi
                using (SolidBrush polnilo = new SolidBrush(Color.FromArgb(sivo ? 40 : 70, barva)))
                    g.FillPath(polnilo, pot);

                g.SetClip(pot);
                using (SolidBrush trak = new SolidBrush(barva))
                    g.FillRectangle(trak, blok.X, blok.Y, 4, blok.Height);
                g.ResetClip();

                if (t == Izbrani)
                {
                    using (Pen rob = new Pen(Tema.Besedilo, 2))
                        g.DrawPath(rob, pot);
                }
                else if (Oznaceni.Contains(t.Id))
                {
                    using (Pen rob = new Pen(Tema.Poudarek, 2))
                        g.DrawPath(rob, pot);
                }
            }

            // Besedilo v bloku: naziv, ura, zasedenost
            RectangleF notranji = new RectangleF(blok.X + 9, blok.Y + 3, blok.Width - 12, blok.Height - 4);
            Color barvaBesedila = sivo ? Tema.BesediloSekundarno : Tema.Besedilo;

            using (Font krepko = new Font("Segoe UI Semibold", 9f))
            using (Font majhno = new Font("Segoe UI", 8f))
            using (SolidBrush b = new SolidBrush(barvaBesedila))
            using (SolidBrush s = new SolidBrush(Tema.BesediloSekundarno))
            using (StringFormat format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                // Termin, na katerega je član prijavljen, ima pred imenom kljukico
                string naziv = Oznaceni.Contains(t.Id) ? "✓ " + t.Naziv : t.Naziv;
                string zasedenost = t.Odpovedan ? Jezik.T("Odpovedan") : t.Prijavljenih + "/" + t.Kapaciteta;
                Color barva2 = t.Odpovedan ? Tema.Napaka : (!koncan && t.JePoln ? Tema.Opozorilo : Tema.BesediloSekundarno);

                if (notranji.Height > 30)
                {
                    // Visok blok: naziv, pod njim ura in zasedenost
                    g.DrawString(naziv, krepko, b, new RectangleF(notranji.X, notranji.Y, notranji.Width, 16), format);
                    string vrstica2 = t.Odpovedan ? zasedenost : Oblika.Ura(t.Zacetek) + "  ·  " + zasedenost;
                    using (SolidBrush b2 = new SolidBrush(barva2))
                        g.DrawString(vrstica2, majhno, b2, new RectangleF(notranji.X, notranji.Y + 16, notranji.Width, 14), format);
                }
                else
                {
                    // Nizek blok: naziv levo, zasedenost desno v isti vrstici
                    SizeF velikost = g.MeasureString(zasedenost, majhno);
                    float sirinaDesno = notranji.Width > 90 ? velikost.Width + 2 : 0;
                    g.DrawString(naziv, krepko, b, new RectangleF(notranji.X, notranji.Y, notranji.Width - sirinaDesno, 16), format);
                    if (sirinaDesno > 0)
                    {
                        using (SolidBrush b2 = new SolidBrush(barva2))
                            g.DrawString(zasedenost, majhno, b2, notranji.Right - sirinaDesno, notranji.Y + 1);
                    }
                }

                if (notranji.Height > 46)
                    g.DrawString(t.Dvorana, majhno, s, new RectangleF(notranji.X, notranji.Y + 30, notranji.Width, 14), format);
            }
        }

        // ===== Miška: izbira, dvoklik, namig =====

        private TerminVadbe TerminNaTocki(Point tocka)
        {
            foreach (KeyValuePair<TerminVadbe, RectangleF> par in obmocja)
            {
                if (par.Value.Contains(tocka))
                    return par.Key;
            }
            return null;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Izbrani = TerminNaTocki(e.Location);
            Invalidate();
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            TerminVadbe t = TerminNaTocki(e.Location);
            if (t != null)
            {
                Izbrani = t;
                if (TerminDvoklik != null)
                    TerminDvoklik(this, EventArgs.Empty);
                return;
            }

            // Prazno mesto: izračunamo dan in uro (zaokroženo na celo uro)
            if (e.X < SirinaUr || e.Y < VisinaGlave)
                return;

            int d = (int)((e.X - SirinaUr) / SirinaDneva);
            int ura = PrvaUra + (int)((e.Y - VisinaGlave) / VisinaUre);
            if (d < 0 || d > 6 || ura >= ZadnjaUra)
                return;

            if (PraznoDvoklik != null)
                PraznoDvoklik(this, ponedeljek.AddDays(d).AddHours(ura));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            TerminVadbe t = TerminNaTocki(e.Location);
            Cursor = t != null ? Cursors.Hand : Cursors.Default;

            if (t == zadnjiNamig)
                return;
            zadnjiNamig = t;

            if (t == null)
            {
                namig.Hide(this);
                return;
            }

            string besedilo = t.Naziv + "\n"
                + Oblika.Datum(t.Zacetek) + ", " + Oblika.Ura(t.Zacetek) + " – " + Oblika.Ura(t.Konec) + "\n"
                + Jezik.T("Trener") + ": " + t.Trener + "\n"
                + Jezik.T("Dvorana") + ": " + t.Dvorana + "\n"
                + Jezik.T("Zasedenost") + ": " + t.Prijavljenih + "/" + t.Kapaciteta
                + (t.Odpovedan ? "\n" + Jezik.T("Odpovedan") : "");
            namig.Show(besedilo, this, e.X + 14, e.Y + 14);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            zadnjiNamig = null;
            namig.Hide(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                namig.Dispose();
            base.Dispose(disposing);
        }
    }
}
