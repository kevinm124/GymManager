using System;

namespace GymManager.Modeli
{
    // Ena vrstica v seznamu članov: podatki člana + njegova TRENUTNA članarina
    // (aktivna, sicer zamrznjena, sicer čakajoča, sicer zadnja).
    public class ClanPregled
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Priimek { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }
        public string PotSlike { get; set; }
        public bool Aktiven { get; set; }

        public string VrstaClanarine { get; set; }   // null, če član nima nobene članarine
        public DateTime? VeljaOd { get; set; }       // začetek trenutne članarine
        public DateTime? VeljaDo { get; set; }       // do kdaj je pokrit (skupaj s kupljenim podaljšanjem)
        public string StatusClanarine { get; set; }

        public string PolnoIme
        {
            get { return Ime + " " + Priimek; }
        }

        // Za prikaz v ComboBoxu (DisplayMember = "Prikaz"), npr. "Ana Novak (clan@gym.si)"
        public string Prikaz
        {
            get { return PolnoIme + " (" + Email + ")"; }
        }
    }
}
