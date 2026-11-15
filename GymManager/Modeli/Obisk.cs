using System;

namespace GymManager.Modeli
{
    // En obisk fitnesa: prihod in (ko član odide) odhod
    public class Obisk
    {
        public int Id { get; set; }
        public int ClanId { get; set; }
        public string ClanIme { get; set; }
        public string ClanEmail { get; set; }
        public string ClanSlika { get; set; }      // relativna pot profilne slike
        public DateTime Prihod { get; set; }
        public DateTime? Odhod { get; set; }       // null = član je še v fitnesu
        public string VpisalIme { get; set; }      // receptor, ki je vpisal prihod

        // Koliko časa je (bil) član v fitnesu
        public TimeSpan Trajanje
        {
            get { return (Odhod ?? DateTime.Now) - Prihod; }
        }

        // npr. "1 h 25 min"
        public string TrajanjeBesedilo
        {
            get
            {
                TimeSpan t = Trajanje;
                if (t.TotalHours >= 1)
                    return (int)t.TotalHours + " h " + t.Minutes + " min";
                return Math.Max(0, t.Minutes) + " min";
            }
        }
    }
}
