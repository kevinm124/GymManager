using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;

namespace GymManager.Baza
{
    // SQL poizvedbe za vrste članarin in članarine
    public static class ClanarineBaza
    {
        // Vrne aktivne vrste članarin, urejene po trajanju (dnevna, mesečna, letna)
        public static List<VrstaClanarine> PreberiAktivneVrste()
        {
            List<VrstaClanarine> vrste = new List<VrstaClanarine>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT * FROM vrste_clanarin WHERE aktivna = 1 ORDER BY trajanje_dni";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                using (var bralec = ukaz.ExecuteReader())
                {
                    while (bralec.Read())
                    {
                        VrstaClanarine v = new VrstaClanarine();
                        v.Id = Convert.ToInt32(bralec["id"]);
                        v.Naziv = bralec["naziv"].ToString();
                        v.TrajanjeDni = Convert.ToInt32(bralec["trajanje_dni"]);
                        v.Cena = Convert.ToDouble(bralec["cena"]);
                        v.Opis = bralec["opis"].ToString();
                        v.Priporocena = Convert.ToInt32(bralec["priporocena"]) == 1;
                        v.Aktivna = Convert.ToInt32(bralec["aktivna"]) == 1;
                        vrste.Add(v);
                    }
                }
            }

            return vrste;
        }
    }
}
