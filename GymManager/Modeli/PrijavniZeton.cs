using System;

namespace GymManager.Modeli
{
    // En prijavni žeton (QR koda na prijavnem oknu). Velja 2 minuti in ga lahko uporabimo samo enkrat.
    public class PrijavniZeton
    {
        public int Id { get; set; }
        public string Zeton { get; set; }
        public DateTime VeljaDo { get; set; }
        public string Status { get; set; }        // "caka", "potrjen", "porabljen" ali "potekel"
        public int? UporabnikId { get; set; }     // kdo je potrdil prijavo na telefonu
        public int NapacniPoskusi { get; set; }
    }
}
