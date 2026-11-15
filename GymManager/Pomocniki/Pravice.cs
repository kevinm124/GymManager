namespace GymManager.Pomocniki
{
    // Kaj sme posamezna vloga. Vse na enem mestu, da ni "if (vloga == ...)" raztresenih po obrazcih.
    // Vloge: "admin", "receptor", "clan"
    public static class Pravice
    {
        public const string Admin = "admin";
        public const string Receptor = "receptor";
        public const string Clan = "clan";

        // Admin in receptor sta zaposlena (vidita nadzorno ploščo, člane, obiske ...)
        public static bool JeZaposleni(string vloga)
        {
            return vloga == Admin || vloga == Receptor;
        }

        public static bool JeClan(string vloga)
        {
            return vloga == Clan;
        }

        // Dodajanje in urejanje članov, prodaja članarin in potrjevanje plačil: admin in receptor
        public static bool LahkoUrejaClane(string vloga)
        {
            return JeZaposleni(vloga);
        }

        // Brisanje podatkov (člani, termini ...) sme samo admin
        public static bool LahkoBrise(string vloga)
        {
            return vloga == Admin;
        }

        // Upravljanje zaposlenih (dodajanje receptorjev, spreminjanje vlog) sme samo admin
        public static bool LahkoUrejaZaposlene(string vloga)
        {
            return (vloga == Admin);
        }

        // Cenik (vrste članarin), vrste vadb, statistika in nastavitve: samo admin
        public static bool LahkoUrejaCenik(string vloga)
        {
            return vloga == Admin;
        }

        public static bool LahkoVidiStatistiko(string vloga)
        {
            return vloga == Admin;
        }

        public static bool LahkoUrejaNastavitve(string vloga)
        {
            return vloga == Admin;
        }

        // Ali sme vloga odpreti razdelek v glavnem obrazcu.
        // Uporablja se za prikaz menija IN še enkrat ob kliku (dvojna zaščita).
        public static bool LahkoOdpre(string vloga, string razdelek)
        {
            switch (razdelek)
            {
                // Razdelki za zaposlene
                case "nadzorna_plosca":
                case "clani":
                case "clanarine":
                case "cakajoca_placila":
                case "obiski":
                case "urnik":
                    return JeZaposleni(vloga);

                // Samo admin
                case "zaposleni":
                    return LahkoUrejaZaposlene(vloga);
                case "cenik":
                case "vrste_vadb":
                    return LahkoUrejaCenik(vloga);
                case "statistika":
                    return LahkoVidiStatistiko(vloga);
                case "nastavitve":
                    return LahkoUrejaNastavitve(vloga);

                // Razdelki za člane
                case "moj_profil":
                case "moja_clanarina":
                case "moje_vadbe":
                case "moja_teza":
                case "slike_napredka":
                case "moji_obiski":
                    return JeClan(vloga);

                default:
                    return false;
            }
        }
    }
}
