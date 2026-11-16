using GymManager.Modeli;
using GymManager.Pomocniki;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using static QRCoder.PayloadGenerator;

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

        // Poišče uporabnika po id-ju. Če ga ni, vrne null.
        public static Uporabnik PoisciPoId(int id)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT * FROM uporabniki WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", id);
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        if (bralec.Read())
                            return PreberiUporabnika(bralec);
                    }
                }
            }
            return null;
        }

        // Poišče uporabnika po QR kodi (kiosk). Koda se mora ujemati točno. Če je ni, vrne null.
        public static Uporabnik PoisciPoQrKodi(string koda)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT * FROM uporabniki WHERE qr_koda = @koda";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@koda", koda.Trim());
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        if (bralec.Read())
                            return PreberiUporabnika(bralec);
                    }
                }
            }
            return null;
        }

        // Vsi zaposleni (admini in receptorji), urejeni po priimku
        public static List<Uporabnik> PreberiZaposlene()
        {
            List<Uporabnik> zaposleni = new List<Uporabnik>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT * FROM uporabniki WHERE vloga IN ('admin', 'receptor') ORDER BY priimek, ime";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                using (var bralec = ukaz.ExecuteReader())
                {
                    while (bralec.Read())
                        zaposleni.Add(PreberiUporabnika(bralec));
                }
            }

            return zaposleni;
        }

        // Doda novega uporabnika (člana ali zaposlenega, glede na u.Vloga). Vrne njegov id.
        public static int DodajUporabnika(Uporabnik u, string geslo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"INSERT INTO uporabniki
                    (ime, priimek, email, geslo_hash, telefon, datum_rojstva, visina_cm, jezik, vloga, pot_slike, qr_koda, aktiven)
                    VALUES (@ime, @priimek, @email, @geslo_hash, @telefon, @datum_rojstva, @visina_cm, @jezik, @vloga, @pot_slike, @qr_koda, @aktiven);
                    SELECT last_insert_rowid();";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    DodajParametre(ukaz, u);
                    ukaz.Parameters.AddWithValue("@geslo_hash", BCrypt.Net.BCrypt.HashPassword(geslo));
                    ukaz.Parameters.AddWithValue("@jezik", string.IsNullOrEmpty(u.Jezik) ? "sl" : u.Jezik);
                    ukaz.Parameters.AddWithValue("@qr_koda", Guid.NewGuid().ToString("N"));
                    return Convert.ToInt32(ukaz.ExecuteScalar());
                }
            }
        }

        // Shrani spremenjene podatke uporabnika (geslo se tu ne spreminja, glej NastaviGeslo)
        public static void PosodobiUporabnika(Uporabnik u)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"UPDATE uporabniki SET
                    ime = @ime, priimek = @priimek, email = @email, telefon = @telefon,
                    datum_rojstva = @datum_rojstva, visina_cm = @visina_cm, vloga = @vloga,
                    pot_slike = @pot_slike, aktiven = @aktiven
                    WHERE id = @id";

                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    DodajParametre(ukaz, u);
                    ukaz.Parameters.AddWithValue("@id", u.Id);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Parametri, ki so enaki pri INSERT in UPDATE (da jih ne pišemo dvakrat)
        private static void DodajParametre(SQLiteCommand ukaz, Uporabnik u)
        {
            ukaz.Parameters.AddWithValue("@ime", u.Ime);
            ukaz.Parameters.AddWithValue("@priimek", u.Priimek);
            ukaz.Parameters.AddWithValue("@email", u.Email.Trim());
            ukaz.Parameters.AddWithValue("@telefon", u.Telefon);
            ukaz.Parameters.AddWithValue("@datum_rojstva", u.DatumRojstva.HasValue
                ? (object)Oblika.ZaBazo(u.DatumRojstva.Value) : DBNull.Value);
            ukaz.Parameters.AddWithValue("@visina_cm", u.VisinaCm.HasValue ? (object)u.VisinaCm.Value : DBNull.Value);
            ukaz.Parameters.AddWithValue("@vloga", u.Vloga);
            ukaz.Parameters.AddWithValue("@pot_slike", string.IsNullOrEmpty(u.PotSlike) ? (object)DBNull.Value : u.PotSlike);
            ukaz.Parameters.AddWithValue("@aktiven", u.Aktiven ? 1 : 0);
        }

        // Nastavi novo geslo (npr. ko ga receptor ponastavi članu, ki ga je pozabil)
        public static void NastaviGeslo(int uporabnikId, string novoGeslo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE uporabniki SET geslo_hash = @hash WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@hash", BCrypt.Net.BCrypt.HashPassword(novoGeslo));
                    ukaz.Parameters.AddWithValue("@id", uporabnikId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Aktivira ali deaktivira račun (neaktiven uporabnik se ne more prijaviti)
        public static void NastaviAktiven(int uporabnikId, bool aktiven)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("UPDATE uporabniki SET aktiven = @aktiven WHERE id = @id", povezava))
                {
                    ukaz.Parameters.AddWithValue("@aktiven", aktiven ? 1 : 0);
                    ukaz.Parameters.AddWithValue("@id", uporabnikId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Ali ima član kakšno plačilo? Takega člana ne smemo izbrisati (računi, statistika),
        // lahko ga samo deaktiviramo.
        public static bool ImaPlacila(int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"SELECT COUNT(*) FROM placila p
                               JOIN clanarine c ON c.id = p.clanarina_id
                               WHERE c.clan_id = @id";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    return Convert.ToInt32(ukaz.ExecuteScalar()) > 0;
                }
            }
        }

        // Izbriše člana BREZ plačil skupaj z vsemi njegovimi podatki.
        // Najprej je treba izbrisati vrstice, ki kažejo nanj (tuji ključi), zato vse v transakciji.
        public static void IzbrisiClana(int clanId)
        {
            string[] ukazi =
            {
                "DELETE FROM zamrznitve WHERE clanarina_id IN (SELECT id FROM clanarine WHERE clan_id = @id)",
                "DELETE FROM clanarine WHERE clan_id = @id",
                "DELETE FROM prijave_vadbe WHERE clan_id = @id",
                "DELETE FROM obiski WHERE clan_id = @id",
                "DELETE FROM teza_vnosi WHERE clan_id = @id",
                "DELETE FROM slike_napredka WHERE clan_id = @id",
                "DELETE FROM uporabniki WHERE id = @id AND vloga = 'clan'"
            };

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    foreach (string sql in ukazi)
                    {
                        using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
                        {
                            ukaz.Parameters.AddWithValue("@id", clanId);
                            ukaz.ExecuteNonQuery();
                        }
                    }
                    transakcija.Commit();
                }
            }
        }

        // Koliko aktivnih adminov obstaja (zadnjega admina ne smemo deaktivirati)
        public static int SteviloAktivnihAdminov()
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM uporabniki WHERE vloga = 'admin' AND aktiven = 1", povezava))
                {
                    return Convert.ToInt32(ukaz.ExecuteScalar());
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
