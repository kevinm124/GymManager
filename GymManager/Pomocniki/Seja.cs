using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Kdo je trenutno prijavljen. Static, ker je v programu naenkrat prijavljen samo en uporabnik
    // in do njega dostopamo iz vseh obrazcev (npr. Seja.Uporabnik.Ime).
    public static class Seja
    {
        public static Uporabnik Uporabnik { get; private set; }

        public static bool JePrijavljen
        {
            get { return Uporabnik != null; }
        }

        // Vloga prijavljenega ("admin", "receptor", "clan") ali prazen niz, če ni nihče prijavljen
        public static string Vloga
        {
            get { return Uporabnik != null ? Uporabnik.Vloga : ""; }
        }

        public static void Prijavi(Uporabnik uporabnik)
        {
            Uporabnik = uporabnik;

            // Vsak uporabnik ima shranjen svoj jezik
            if (!string.IsNullOrEmpty(uporabnik.Jezik))
                Jezik.Trenutni = uporabnik.Jezik;
        }

        public static void Odjavi()
        {
            Uporabnik = null;
        }
    }
}
