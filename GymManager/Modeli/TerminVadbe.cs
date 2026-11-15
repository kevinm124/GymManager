using System;

namespace GymManager.Modeli
{
    // En termin vadbe (npr. Joga, torek 18:00–19:00, dvorana A).
    // Naziv in Barva prideta iz tabele vrste_vadb (JOIN).
    public class TerminVadbe
    {
        public int Id { get; set; }
        public int VrstaId { get; set; }
        public string Naziv { get; set; }
        public string Barva { get; set; }
        public string Trener { get; set; }
        public DateTime Zacetek { get; set; }
        public DateTime Konec { get; set; }
        public string Dvorana { get; set; }
        public int Kapaciteta { get; set; }
        public bool Odpovedan { get; set; }
        public int Prijavljenih { get; set; }   // število prijav s statusom "prijavljen"

        public bool JePoln
        {
            get { return Prijavljenih >= Kapaciteta; }
        }
    }
}
