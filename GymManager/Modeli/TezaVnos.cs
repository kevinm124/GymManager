using System;

namespace GymManager.Modeli
{
    // En vnos v dnevniku teže (tabela teza_vnosi)
    public class TezaVnos
    {
        public int Id { get; set; }
        public int ClanId { get; set; }
        public DateTime Datum { get; set; }
        public double TezaKg { get; set; }
        public string Opomba { get; set; }
    }
}
