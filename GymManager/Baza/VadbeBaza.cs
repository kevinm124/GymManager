using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe za vadbe: vrste vadb, termini (urnik) in prijave na vadbe
    public static class VadbeBaza
    {
        // ===================== Vrste vadb (ureja admin) =====================

        public static List<VrstaVadbe> PreberiVrsteVadb()
        {
            List<VrstaVadbe> vrste = new List<VrstaVadbe>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT * FROM vrste_vadb ORDER BY naziv", povezava))
                using (var bralec = ukaz.ExecuteReader())
                {
                    while (bralec.Read())
                    {
                        VrstaVadbe v = new VrstaVadbe();
                        v.Id = Convert.ToInt32(bralec["id"]);
                        v.Naziv = bralec["naziv"].ToString();
                        v.Opis = bralec["opis"].ToString();
                        v.Barva = bralec["barva"].ToString();
                        v.TrajanjeMin = Convert.ToInt32(bralec["trajanje_min"]);
                        vrste.Add(v);
                    }
                }
            }

            return vrste;
        }

        // Id = 0 -> nova vrsta (INSERT), sicer sprememba (UPDATE)
        public static void ShraniVrstoVadbe(VrstaVadbe v)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = v.Id == 0
                    ? "INSERT INTO vrste_vadb (naziv, opis, barva, trajanje_min) VALUES (@naziv, @opis, @barva, @trajanje)"
                    : "UPDATE vrste_vadb SET naziv = @naziv, opis = @opis, barva = @barva, trajanje_min = @trajanje WHERE id = @id";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@naziv", v.Naziv);
                    ukaz.Parameters.AddWithValue("@opis", v.Opis);
                    ukaz.Parameters.AddWithValue("@barva", v.Barva);
                    ukaz.Parameters.AddWithValue("@trajanje", v.TrajanjeMin);
                    ukaz.Parameters.AddWithValue("@id", v.Id);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Vrsto vadbe lahko izbrišemo samo, če še nima nobenega termina
        public static bool VrstaImaTermine(int vrstaId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM termini_vadb WHERE vrsta_id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", vrstaId);
                    return Convert.ToInt32(ukaz.ExecuteScalar()) > 0;
                }
            }
        }

        public static void IzbrisiVrstoVadbe(int vrstaId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("DELETE FROM vrste_vadb WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", vrstaId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // ===================== Termini (urnik) =====================

        // Termini med datumoma od (vključno) in do (izključno), skupaj s številom prijavljenih.
        // Podpoizvedba (SELECT COUNT(*) ...) za vsak termin prešteje prijave s statusom "prijavljen".
        public static List<TerminVadbe> PreberiTermine(DateTime od, DateTime @do, bool tudiOdpovedane)
        {
            List<TerminVadbe> termini = new List<TerminVadbe>();

            string sql = @"SELECT t.*, v.naziv, v.barva,
                                  (SELECT COUNT(*) FROM prijave_vadbe p
                                   WHERE p.termin_id = t.id AND p.status = 'prijavljen') AS prijavljenih
                           FROM termini_vadb t
                           JOIN vrste_vadb v ON v.id = t.vrsta_id
                           WHERE t.zacetek >= @od AND t.zacetek < @do";
            if (!tudiOdpovedane)
                sql += " AND t.odpovedan = 0";
            sql += " ORDER BY t.zacetek";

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
                            termini.Add(PreberiTermin(bralec));
                    }
                }
            }

            return termini;
        }

        // Neodpovedani termini v tednu, ki se začne s podanim ponedeljkom (za začetno stran)
        public static List<TerminVadbe> PreberiTermineTedna(DateTime ponedeljek)
        {
            return PreberiTermine(ponedeljek.Date, ponedeljek.Date.AddDays(7), false);
        }

        private static TerminVadbe PreberiTermin(SQLiteDataReader bralec)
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
            t.Odpovedan = Convert.ToInt32(bralec["odpovedan"]) == 1;
            t.Prijavljenih = Convert.ToInt32(bralec["prijavljenih"]);
            return t;
        }

        // Id = 0 -> nov termin (INSERT), sicer sprememba (UPDATE)
        public static void ShraniTermin(TerminVadbe t)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = t.Id == 0
                    ? @"INSERT INTO termini_vadb (vrsta_id, trener, zacetek, konec, dvorana, kapaciteta)
                        VALUES (@vrsta_id, @trener, @zacetek, @konec, @dvorana, @kapaciteta)"
                    : @"UPDATE termini_vadb SET vrsta_id = @vrsta_id, trener = @trener, zacetek = @zacetek,
                        konec = @konec, dvorana = @dvorana, kapaciteta = @kapaciteta WHERE id = @id";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@vrsta_id", t.VrstaId);
                    ukaz.Parameters.AddWithValue("@trener", t.Trener);
                    ukaz.Parameters.AddWithValue("@zacetek", Oblika.ZaBazo(t.Zacetek));
                    ukaz.Parameters.AddWithValue("@konec", Oblika.ZaBazo(t.Konec));
                    ukaz.Parameters.AddWithValue("@dvorana", t.Dvorana);
                    ukaz.Parameters.AddWithValue("@kapaciteta", t.Kapaciteta);
                    ukaz.Parameters.AddWithValue("@id", t.Id);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Odpovedan termin ostane v bazi (prijavljeni člani vidijo, da je odpovedan)
        public static void OdpovejTermin(int terminId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE termini_vadb SET odpovedan = 1 WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", terminId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Ali je dvorana v tem času že zasedena z drugo (neodpovedano) vadbo?
        // Termina se prekrivata, če se obstoječi začne pred koncem novega in konča po začetku novega.
        // "id <> @id": pri urejanju termina ga ne primerjamo s samim sabo.
        public static bool DvoranaZasedena(TerminVadbe t)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"SELECT COUNT(*) FROM termini_vadb
                               WHERE dvorana = @dvorana AND odpovedan = 0 AND id <> @id
                                 AND zacetek < @konec AND konec > @zacetek";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@dvorana", t.Dvorana);
                    ukaz.Parameters.AddWithValue("@id", t.Id);
                    ukaz.Parameters.AddWithValue("@zacetek", Oblika.ZaBazo(t.Zacetek));
                    ukaz.Parameters.AddWithValue("@konec", Oblika.ZaBazo(t.Konec));
                    return Convert.ToInt32(ukaz.ExecuteScalar()) > 0;
                }
            }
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
