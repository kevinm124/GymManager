using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Preverjanje e-maila in gesla. Ločeno od obrazca, ker ga v fazi 14 uporabi tudi prijava s telefonom.
    public static class PrijavaPomocnik
    {
        // Vrne uporabnika, če sta e-mail in geslo pravilna in je račun aktiven. Sicer vrne null.
        public static Uporabnik PreveriPrijavo(string email, string geslo)
        {
            Uporabnik uporabnik = UporabnikiBaza.PoisciPoEmailu(email);

            if (uporabnik == null)
                return null;

            if (!uporabnik.Aktiven)
                return null;

            // BCrypt iz vpisanega gesla in "soli", ki je shranjena v hashu, izračuna nov hash
            // in ga primerja s shranjenim. Gesla samega ne moremo "odšifrirati".
            if (!BCrypt.Net.BCrypt.Verify(geslo, uporabnik.GesloHash))
                return null;

            return uporabnik;
        }
    }
}
