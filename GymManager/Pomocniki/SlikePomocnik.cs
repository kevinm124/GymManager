using System;
using System.Drawing;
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

        // Iz relativne poti v bazi naredi polno pot do datoteke
        public static string PolnaPot(string relativnaPot)
        {
            if (string.IsNullOrEmpty(relativnaPot))
                return null;
            return Path.Combine(PovezavaBaze.MapaSlik, relativnaPot);
        }
    }
}
