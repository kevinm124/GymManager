using System;

namespace GymManager.Modeli
{
    // Ena vrstica iz tabele "uporabniki" (admin, receptor ali član)
    public class Uporabnik
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Priimek { get; set; }
        public string Email { get; set; }
        public string GesloHash { get; set; }
        public string Telefon { get; set; }
        public DateTime? DatumRojstva { get; set; }   // ? pomeni, da je lahko prazno (NULL)
        public int? VisinaCm { get; set; }
        public double? CiljTezeKg { get; set; }
        public string Jezik { get; set; }
        public string Vloga { get; set; }             // "admin", "receptor" ali "clan"
        public string PotSlike { get; set; }
        public string QrKoda { get; set; }
        public bool Aktiven { get; set; }
        public DateTime Ustvarjen { get; set; }

        public string PolnoIme
        {
            get { return Ime + " " + Priimek; }
        }
    }
}
