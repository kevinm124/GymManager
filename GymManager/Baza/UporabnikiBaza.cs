using System;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe nad tabelo "uporabniki"
    public static class UporabnikiBaza
    {
        // Poišče uporabnika po e-mailu. Če ga ni, vrne null.
        public static Uporabnik PoisciPoEmailu(string email)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                // COLLATE NOCASE: "Admin@Gym.si" in "admin@gym.si" sta isti e-mail
                string sql = "SELECT * FROM uporabniki WHERE email = @email COLLATE NOCASE";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@email", email.Trim());
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        if (bralec.Read())
                            return PreberiUporabnika(bralec);
                    }
                }
            }
            return null;
        }

        // Vrne true, če uporabnik s tem e-mailom že obstaja (velike/male črke niso pomembne)
        public static bool EmailZeObstaja(string email)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT COUNT(*) FROM uporabniki WHERE email = @email COLLATE NOCASE";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@email", email.Trim());
                    int stevilo = Convert.ToInt32(ukaz.ExecuteScalar());
                    return stevilo > 0;
                }

            } 
        }

        // Registracija novega člana: ustvari uporabnika z vlogo "clan" in članarino s statusom
        // "caka_placilo". Oboje se zgodi v TRANSAKCIJI: če kaj spodleti, se ne shrani nič
        // (ne more nastati član brez članarine). Vrne id novega uporabnika.
        public static int RegistrirajClana(Uporabnik clan, string geslo, VrstaClanarine vrsta)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    string sqlUporabnik = @"INSERT INTO uporabniki
                        (ime, priimek, email, geslo_hash, telefon, datum_rojstva, visina_cm, jezik, vloga, pot_slike, qr_koda)
                        VALUES (@ime, @priimek, @email, @geslo_hash, @telefon, @datum_rojstva, @visina_cm, @jezik, 'clan', @pot_slike, @qr_koda);
                        SELECT last_insert_rowid();";

                    int novId;
                    using (var ukaz = new SQLiteCommand(sqlUporabnik, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@ime", clan.Ime);
                        ukaz.Parameters.AddWithValue("@priimek", clan.Priimek);
                        ukaz.Parameters.AddWithValue("@email", clan.Email.Trim());
                        ukaz.Parameters.AddWithValue("@geslo_hash", BCrypt.Net.BCrypt.HashPassword(geslo));
                        ukaz.Parameters.AddWithValue("@telefon", clan.Telefon);
                        ukaz.Parameters.AddWithValue("@datum_rojstva", clan.DatumRojstva.HasValue
                            ? (object)Oblika.ZaBazo(clan.DatumRojstva.Value) : DBNull.Value);
                        ukaz.Parameters.AddWithValue("@visina_cm", clan.VisinaCm.HasValue
                            ? (object)clan.VisinaCm.Value : DBNull.Value);
                        ukaz.Parameters.AddWithValue("@jezik", clan.Jezik);
                        ukaz.Parameters.AddWithValue("@pot_slike", string.IsNullOrEmpty(clan.PotSlike)
                            ? (object)DBNull.Value : clan.PotSlike);
                        ukaz.Parameters.AddWithValue("@qr_koda", Guid.NewGuid().ToString("N"));

                        // last_insert_rowid() vrne id pravkar vstavljene vrstice
                        novId = Convert.ToInt32(ukaz.ExecuteScalar());
                    }

                    // Članarina še nima datumov: ti se nastavijo, ko receptor potrdi plačilo
                    string sqlClanarina = @"INSERT INTO clanarine (clan_id, vrsta_id, status, osnovna_cena, cena)
                                            VALUES (@clan_id, @vrsta_id, 'caka_placilo', @cena, @cena)";
                    using (var ukaz = new SQLiteCommand(sqlClanarina, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@clan_id", novId);
                        ukaz.Parameters.AddWithValue("@vrsta_id", vrsta.Id);
                        ukaz.Parameters.AddWithValue("@cena", vrsta.Cena);
                        ukaz.ExecuteNonQuery();
                    }

                    // Šele Commit dokončno shrani obe vrstici
                    transakcija.Commit();
                    return novId;
                }
            }
        }

        // Shrani izbrani jezik pri uporabniku (ob naslednji prijavi se uporabi ta jezik)
        public static void ShraniJezik(int uporabnikId, string jezik)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "UPDATE uporabniki SET jezik = @jezik WHERE id = @id";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@jezik", jezik);
                    ukaz.Parameters.AddWithValue("@id", uporabnikId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Iz trenutne vrstice bralca sestavi objekt Uporabnik
        private static Uporabnik PreberiUporabnika(SQLiteDataReader bralec)
        {
            Uporabnik u = new Uporabnik();
            u.Id = Convert.ToInt32(bralec["id"]);
            u.Ime = bralec["ime"].ToString();
            u.Priimek = bralec["priimek"].ToString();
            u.Email = bralec["email"].ToString();
            u.GesloHash = bralec["geslo_hash"].ToString();
            u.Telefon = bralec["telefon"].ToString();
            u.Jezik = bralec["jezik"].ToString();
            u.Vloga = bralec["vloga"].ToString();
            u.PotSlike = bralec["pot_slike"].ToString();
            u.QrKoda = bralec["qr_koda"].ToString();
            u.Aktiven = Convert.ToInt32(bralec["aktiven"]) == 1;

            // Polja, ki so lahko prazna (NULL), preverimo z DBNull
            if (bralec["datum_rojstva"] != DBNull.Value)
                u.DatumRojstva = Oblika.IzBaze(bralec["datum_rojstva"].ToString());
            if (bralec["visina_cm"] != DBNull.Value)
                u.VisinaCm = Convert.ToInt32(bralec["visina_cm"]);
            if (bralec["cilj_teze_kg"] != DBNull.Value)
                u.CiljTezeKg = Convert.ToDouble(bralec["cilj_teze_kg"]);
            if (bralec["ustvarjen"] != DBNull.Value)
                u.Ustvarjen = Oblika.IzBaze(bralec["ustvarjen"].ToString());

            return u;
        }
    }
}
