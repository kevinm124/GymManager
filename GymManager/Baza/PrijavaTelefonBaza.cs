using System;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe za prijavo s telefonom: tabeli "prijavni_zetoni" in "naprave"
    public static class PrijavaTelefonBaza
    {
        // ===== Prijavni žetoni (QR koda na računalniku) =====

        public static void DodajZeton(string zeton, DateTime veljaDo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "INSERT INTO prijavni_zetoni (zeton, ustvarjen, velja_do, status) VALUES (@zeton, @ustvarjen, @velja_do, 'caka')";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@zeton", zeton);
                    ukaz.Parameters.AddWithValue("@ustvarjen", Oblika.ZaBazo(DateTime.Now));
                    ukaz.Parameters.AddWithValue("@velja_do", Oblika.ZaBazo(veljaDo));
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Vrne žeton ali null, če ga ni
        public static PrijavniZeton PoisciZeton(string zeton)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT * FROM prijavni_zetoni WHERE zeton = @zeton", povezava))
                {
                    ukaz.Parameters.AddWithValue("@zeton", zeton ?? "");
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        if (!bralec.Read())
                            return null;

                        return new PrijavniZeton
                        {
                            Id = Convert.ToInt32(bralec["id"]),
                            Zeton = bralec["zeton"].ToString(),
                            VeljaDo = Oblika.IzBaze(bralec["velja_do"].ToString()),
                            Status = bralec["status"].ToString(),
                            UporabnikId = bralec["uporabnik_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(bralec["uporabnik_id"]),
                            NapacniPoskusi = Convert.ToInt32(bralec["napacni_poskusi"])
                        };
                    }
                }
            }
        }

        // Telefon je potrdil prijavo. "AND status = 'caka'" poskrbi, da se žeton ne more potrditi dvakrat.
        // Vrne true, če je bil žeton res potrjen.
        public static bool PotrdiZeton(int id, int uporabnikId, string ipTelefona)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "UPDATE prijavni_zetoni SET status = 'potrjen', uporabnik_id = @uporabnik, ip_telefona = @ip WHERE id = @id AND status = 'caka'";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@uporabnik", uporabnikId);
                    ukaz.Parameters.AddWithValue("@ip", ipTelefona);
                    ukaz.Parameters.AddWithValue("@id", id);
                    return ukaz.ExecuteNonQuery() == 1;
                }
            }
        }

        public static void NastaviStatus(int id, string status)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE prijavni_zetoni SET status = @status WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@status", status);
                    ukaz.Parameters.AddWithValue("@id", id);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        public static void PovecajNapacnePoskuse(int id)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE prijavni_zetoni SET napacni_poskusi = napacni_poskusi + 1 WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", id);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Vse neporabljene žetone, ki jim je potekel čas, označi kot "potekel"
        public static void OznaciPotekle()
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE prijavni_zetoni SET status = 'potekel' WHERE status = 'caka' AND velja_do < @zdaj", povezava))
                {
                    ukaz.Parameters.AddWithValue("@zdaj", Oblika.ZaBazo(DateTime.Now));
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // ===== Zapomnjeni telefoni =====

        public static void DodajNapravo(int uporabnikId, string zetonHash, string ime, DateTime veljaDo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"INSERT INTO naprave (uporabnik_id, zeton_hash, ime, ustvarjena, zadnja_uporaba, velja_do)
                               VALUES (@uporabnik, @hash, @ime, @zdaj, @zdaj, @velja_do)";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@uporabnik", uporabnikId);
                    ukaz.Parameters.AddWithValue("@hash", zetonHash);
                    ukaz.Parameters.AddWithValue("@ime", ime);
                    ukaz.Parameters.AddWithValue("@zdaj", Oblika.ZaBazo(DateTime.Now));
                    ukaz.Parameters.AddWithValue("@velja_do", Oblika.ZaBazo(veljaDo));
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Vrne id uporabnika, ki mu telefon pripada, ali null (ni ga ali je potekel)
        public static int? PoisciNapravo(string zetonHash)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT uporabnik_id FROM naprave WHERE zeton_hash = @hash AND velja_do >= @zdaj", povezava))
                {
                    ukaz.Parameters.AddWithValue("@hash", zetonHash);
                    ukaz.Parameters.AddWithValue("@zdaj", Oblika.ZaBazo(DateTime.Now));
                    object rezultat = ukaz.ExecuteScalar();
                    return rezultat == null ? (int?)null : Convert.ToInt32(rezultat);
                }
            }
        }

        public static void ZabeleziUporaboNaprave(string zetonHash)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE naprave SET zadnja_uporaba = @zdaj WHERE zeton_hash = @hash", povezava))
                {
                    ukaz.Parameters.AddWithValue("@zdaj", Oblika.ZaBazo(DateTime.Now));
                    ukaz.Parameters.AddWithValue("@hash", zetonHash);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        public static void IzbrisiNapravo(string zetonHash)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("DELETE FROM naprave WHERE zeton_hash = @hash", povezava))
                {
                    ukaz.Parameters.AddWithValue("@hash", zetonHash);
                    ukaz.ExecuteNonQuery();
                }
            }
        }
    }
}
