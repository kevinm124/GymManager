using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe za vadbe (v fazi 5 dodamo še prijave, dodajanje terminov ...)
    public static class VadbeBaza
    {
        // Vrne vse neodpovedane termine v tednu, ki se začne s podanim ponedeljkom
        public static List<TerminVadbe> PreberiTermineTedna(DateTime ponedeljek)
        {
            List<TerminVadbe> termini = new List<TerminVadbe>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                // JOIN: naziv in barvo vadbe vzamemo iz tabele vrste_vadb
                string sql = @"SELECT t.*, v.naziv, v.barva
                               FROM termini_vadb t
                               JOIN vrste_vadb v ON v.id = t.vrsta_id
                               WHERE t.zacetek >= @od AND t.zacetek < @do AND t.odpovedan = 0
                               ORDER BY t.zacetek";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(ponedeljek.Date));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(ponedeljek.Date.AddDays(7)));

                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                        {
                            TerminVadbe t = new TerminVadbe();
                            t.Id = Convert.ToInt32(bralec["id"]);
                            t.VrstaId = Convert.ToInt32(bralec["vrsta_id"]);
                            t.Naziv = bralec["naziv"].ToString();
                            t.Barva = bralec["barva"].ToString();
                            t.Trener = bralec["trener"].ToString();
                            t.Zacetek = Oblika.IzBaze(bralec["zacetek"].ToString());
                            t.Konec = Oblika.IzBaze(bralec["konec"].ToString());
                            t.Dvorana = bralec["dvorana"].ToString();
                            t.Kapaciteta = Convert.ToInt32(bralec["kapaciteta"]);
                            termini.Add(t);
                        }
                    }
                }
            }

            return termini;
        }

        // Ponedeljek tedna, v katerem je podani dan (v C# je nedelja 0, zato poseben primer)
        public static DateTime PonedeljekTedna(DateTime dan)
        {
            int odmik = (int)dan.DayOfWeek - 1;
            if (odmik < 0)
                odmik = 6; // nedelja
            return dan.Date.AddDays(-odmik);
        }
    }
}
