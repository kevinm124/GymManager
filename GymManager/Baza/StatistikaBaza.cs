using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // Poizvedbe za nadzorno ploščo in statistiko.
    // Večinoma uporabljajo agregatne funkcije (COUNT, SUM) in GROUP BY.
    // Datumi so v bazi shranjeni kot besedilo "yyyy-MM-dd HH:mm:ss", zato:
    //   substr(prihod, 1, 10) = "2026-11-17"  (dan)
    //   substr(prihod, 1, 7)  = "2026-11"     (mesec)
    //   substr(prihod, 12, 2) = "17"          (ura)
    public static class StatistikaBaza
    {
        // Koliko članov ima na ta dan veljavno članarino (aktivno ali zamrznjeno) in aktiven račun.
        // DISTINCT: član s kupljenim podaljšanjem ima dve članarini, šteti ga moramo enkrat.
        public static int SteviloAktivnihClanov(DateTime dan)
        {
            string sql = @"SELECT COUNT(DISTINCT c.clan_id)
                           FROM clanarine c
                           JOIN uporabniki u ON u.id = c.clan_id
                           WHERE c.status IN ('aktivna', 'zamrznjena')
                             AND c.datum_od <= @dan AND c.datum_do >= @dan
                             AND u.aktiven = 1";
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@dan", Oblika.ZaBazo(dan.Date));
                    return Convert.ToInt32(ukaz.ExecuteScalar());
                }
            }
        }

        // Število obiskov (prihodov) v obdobju [od, do) – "do" ni vključen
        public static int SteviloObiskov(DateTime od, DateTime @do)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM obiski WHERE prihod >= @od AND prihod < @do", povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    return Convert.ToInt32(ukaz.ExecuteScalar());
                }
            }
        }

        // Prihodki obdobja [od, do): plačila članarin, ki se v tem obdobju ZAČNEJO (datum_od).
        // Tako kupljeno podaljšanje (plačano danes, velja od naslednjega meseca) šteje v naslednji mesec.
        // Datum začetka je v tabeli clanarine, znesek v tabeli placila, zato ju povežemo z JOIN.
        public static double Prihodki(DateTime od, DateTime @do)
        {
            string sql = @"SELECT IFNULL(SUM(p.znesek), 0)
                           FROM placila p
                           JOIN clanarine c ON c.id = p.clanarina_id
                           WHERE c.datum_od >= @od AND c.datum_od < @do";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    return Convert.ToDouble(ukaz.ExecuteScalar());
                }
            }
        }

        // Obiski po dnevih: ključ = dan, vrednost = število obiskov.
        // Dnevi brez obiskov v slovarju NISO (dopolni jih nadzorna plošča).
        public static Dictionary<DateTime, int> ObiskiPoDnevih(DateTime od, DateTime @do)
        {
            string sql = @"SELECT substr(prihod, 1, 10) AS dan, COUNT(*) AS stevilo
                           FROM obiski
                           WHERE prihod >= @od AND prihod < @do
                           GROUP BY dan";
            Dictionary<DateTime, int> rezultat = new Dictionary<DateTime, int>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                            rezultat[Oblika.IzBaze(bralec["dan"] + " 00:00:00")] = Convert.ToInt32(bralec["stevilo"]);
                    }
                }
            }
            return rezultat;
        }

        // Obiski po urah dneva (0–23): kdaj je v fitnesu največ ljudi
        public static int[] ObiskiPoUrah(DateTime od, DateTime @do)
        {
            string sql = @"SELECT CAST(substr(prihod, 12, 2) AS INTEGER) AS ura, COUNT(*) AS stevilo
                           FROM obiski
                           WHERE prihod >= @od AND prihod < @do
                           GROUP BY ura";
            int[] ure = new int[24];

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                            ure[Convert.ToInt32(bralec["ura"])] = Convert.ToInt32(bralec["stevilo"]);
                    }
                }
            }
            return ure;
        }

        // Prihodki po mesecih: ključ = "2026-11", vrednost = vsota plačil članarin, ki se začnejo v tem mesecu
        // (isto pravilo kot Prihodki zgoraj, da se graf in kartica na nadzorni plošči ujemata)
        public static Dictionary<string, double> PrihodkiPoMesecih(DateTime od, DateTime @do)
        {
            string sql = @"SELECT substr(c.datum_od, 1, 7) AS mesec, SUM(p.znesek) AS vsota
                           FROM placila p
                           JOIN clanarine c ON c.id = p.clanarina_id
                           WHERE c.datum_od >= @od AND c.datum_od < @do
                           GROUP BY mesec";
            Dictionary<string, double> rezultat = new Dictionary<string, double>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                            rezultat[bralec["mesec"].ToString()] = Convert.ToDouble(bralec["vsota"]);
                    }
                }
            }
            return rezultat;
        }

        // Prodane (plačane) članarine po vrstah v obdobju: naziv vrste -> število
        public static Dictionary<string, int> ProdajaPoVrstah(DateTime od, DateTime @do)
        {
            string sql = @"SELECT v.naziv AS naziv, COUNT(*) AS stevilo
                           FROM placila p
                           JOIN clanarine c ON c.id = p.clanarina_id
                           JOIN vrste_clanarin v ON v.id = c.vrsta_id
                           WHERE p.datum >= @od AND p.datum < @do
                           GROUP BY v.naziv
                           ORDER BY stevilo DESC";
            Dictionary<string, int> rezultat = new Dictionary<string, int>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do));
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                            rezultat[bralec["naziv"].ToString()] = Convert.ToInt32(bralec["stevilo"]);
                    }
                }
            }
            return rezultat;
        }
    }
}
