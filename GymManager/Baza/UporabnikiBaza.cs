using System;
using System.Data.SQLite;
using GymManager.Modeli;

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
                u.DatumRojstva = DateTime.Parse(bralec["datum_rojstva"].ToString());
            if (bralec["visina_cm"] != DBNull.Value)
                u.VisinaCm = Convert.ToInt32(bralec["visina_cm"]);
            if (bralec["cilj_teze_kg"] != DBNull.Value)
                u.CiljTezeKg = Convert.ToDouble(bralec["cilj_teze_kg"]);
            if (bralec["ustvarjen"] != DBNull.Value)
                u.Ustvarjen = DateTime.Parse(bralec["ustvarjen"].ToString());

            return u;
        }
    }
}
