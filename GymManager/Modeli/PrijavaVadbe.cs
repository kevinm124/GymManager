using System;

namespace GymManager.Modeli
{
    // Prijava člana na termin vadbe (vrstica iz "prijave_vadbe" + ime člana iz JOIN-a)
    public class PrijavaVadbe
    {
        public int TerminId { get; set; }
        public int ClanId { get; set; }
        public string ClanIme { get; set; }
        public string ClanEmail { get; set; }
        public DateTime DatumPrijave { get; set; }
    }
}
