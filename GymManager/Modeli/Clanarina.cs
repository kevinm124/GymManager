using System;

namespace GymManager.Modeli
{
    // Ena članarina člana (vrstica iz tabele "clanarine" + ime člana in naziv vrste iz JOIN-a)
    public class Clanarina
    {
        public int Id { get; set; }
        public int ClanId { get; set; }
        public string ClanIme { get; set; }
        public string ClanEmail { get; set; }
        public bool ClanAktiven { get; set; }    // false = račun člana je deaktiviran
        public int VrstaId { get; set; }
        public string VrstaNaziv { get; set; }
        public int TrajanjeDni { get; set; }
        public DateTime? DatumOd { get; set; }   // prazno, dokler članarina ni plačana
        public DateTime? DatumDo { get; set; }
        public string Status { get; set; }       // caka_placilo, aktivna, zamrznjena, potekla, preklicana
        public double Cena { get; set; }
        public DateTime? Registriran { get; set; } // kdaj se je član registriral (za čakajoča plačila)
    }
}
