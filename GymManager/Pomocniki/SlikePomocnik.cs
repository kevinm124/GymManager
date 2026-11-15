using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using GymManager.Baza;

namespace GymManager.Pomocniki
{
    // Nalaganje in shranjevanje slik (mapa "Slike" poleg .exe, v bazi je samo pot).
    public static class SlikePomocnik
    {
        // Naloži sliko tako, da datoteka NE ostane zaklenjena.
        // Image.FromFile datoteko zaklene, dokler je slika odprta (potem je ne moremo izbrisati ali zamenjati),
        // zato sliko preberemo iz toka in naredimo kopijo v pomnilniku.
        // Če datoteke ni ali ni slika, vrne null (program ne pade).
        public static Image NaloziSliko(string pot)
        {
            if (string.IsNullOrEmpty(pot) || !File.Exists(pot))
                return null;

            try
            {
                using (FileStream tok = new FileStream(pot, FileMode.Open, FileAccess.Read))
                using (Image izvirnik = Image.FromStream(tok))
                {
                    return new Bitmap(izvirnik);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Poišče sliko z danim imenom v mapi ne glede na končnico (.png, .jpg, .jfif ...).
        // Npr. PoisciSliko("Zacetna", "uvod") najde Slike\Zacetna\uvod.png
        public static string PoisciSliko(string podmapa, string ime)
        {
            string mapa = Path.Combine(PovezavaBaze.MapaSlik, podmapa);
            if (!Directory.Exists(mapa))
                return null;

            string[] datoteke = Directory.GetFiles(mapa, ime + ".*");
            if (datoteke.Length == 0)
                return null;

            return datoteke[0];
        }

        // Kopira izbrano sliko v Slike\<podmapa> z novim, unikatnim imenom.
        // Vrne RELATIVNO pot (npr. "Profilne\a1b2c3.jpg"), ki jo shranimo v bazo.
        // Relativna pot deluje tudi, če program premaknemo v drugo mapo ali obnovimo varnostno kopijo.
        public static string KopirajVMapo(string izvornaPot, string podmapa)
        {
            string mapa = Path.Combine(PovezavaBaze.MapaSlik, podmapa);
            if (!Directory.Exists(mapa))
                Directory.CreateDirectory(mapa);

            // Guid zagotovi, da dve sliki z istim imenom ne prepišeta ena druge
            string novoIme = Guid.NewGuid().ToString("N") + Path.GetExtension(izvornaPot);
            File.Copy(izvornaPot, Path.Combine(mapa, novoIme));
            return Path.Combine(podmapa, novoIme);
        }

        // Okrogla sličica za seznam članov. Če slike ni, nariše zelen krog z začetnicama (npr. "AN").
        public static Bitmap OkroglaSlicica(Image slika, string ime, string priimek, int velikost)
        {
            Bitmap rezultat = new Bitmap(velikost, velikost);

            using (Graphics g = Graphics.FromImage(rezultat))
            using (GraphicsPath krog = new GraphicsPath())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                krog.AddEllipse(0, 0, velikost - 1, velikost - 1);

                if (slika != null)
                {
                    // Iz sredine slike izrežemo kvadrat in ga narišemo v krog
                    int stranica = Math.Min(slika.Width, slika.Height);
                    Rectangle izrez = new Rectangle((slika.Width - stranica) / 2, (slika.Height - stranica) / 2, stranica, stranica);
                    g.SetClip(krog);
                    g.DrawImage(slika, new Rectangle(0, 0, velikost, velikost), izrez, GraphicsUnit.Pixel);
                    g.ResetClip();
                }
                else
                {
                    // Neprosojno ozadje, da se začetnici vidita tudi v označeni (zeleni) vrstici
                    using (SolidBrush ozadje = new SolidBrush(Tema.Povrsina2))
                        g.FillPath(ozadje, krog);

                    string zacetnici = Zacetnica(ime) + Zacetnica(priimek);
                    using (Font pisava = new Font("Segoe UI Semibold", velikost / 3.2f, GraphicsUnit.Pixel))
                    using (SolidBrush barva = new SolidBrush(Tema.Poudarek))
                    using (StringFormat sredina = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString(zacetnici, pisava, barva, new RectangleF(0, 0, velikost, velikost), sredina);
                    }
                }
            }

            return rezultat;
        }

        private static string Zacetnica(string beseda)
        {
            return string.IsNullOrEmpty(beseda) ? "" : beseda.Substring(0, 1).ToUpper();
        }

        // Iz relativne poti v bazi naredi polno pot do datoteke
        public static string PolnaPot(string relativnaPot)
        {
            if (string.IsNullOrEmpty(relativnaPot))
                return null;
            return Path.Combine(PovezavaBaze.MapaSlik, relativnaPot);
        }
    }
}
