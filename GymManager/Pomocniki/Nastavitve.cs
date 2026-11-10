using System;
using System.Data.SQLite;
using GymManager.Baza;

namespace GymManager.Pomocniki
{
    // Branje in shranjevanje nastavitev iz tabele "nastavitve" (ključ -> vrednost).
    public static class Nastavitve
    {
        // Vrne vrednost nastavitve. Če je ni (ali pride do napake), vrne privzeto vrednost.
        public static string Preberi(string kljuc, string privzeto)
        {
            try
            {
                using (var povezava = PovezavaBaze.PridobiPovezavo())
                {
                    povezava.Open();
                    string sql = "SELECT vrednost FROM nastavitve WHERE kljuc = @kljuc";
                    using (var ukaz = new SQLiteCommand(sql, povezava))
                    {
                        ukaz.Parameters.AddWithValue("@kljuc", kljuc);
                        object rezultat = ukaz.ExecuteScalar();

                        if (rezultat == null || rezultat == DBNull.Value)
                            return privzeto;

                        return rezultat.ToString();
                    }
                }
            }
            catch (Exception)
            {
                return privzeto;
            }
        }

        // Shrani vrednost nastavitve v bazo. Če ključ že obstaja, se vrednost prepiše,
        // sicer se doda nova vrstica (INSERT OR REPLACE).
        public static void Shrani(string kljuc, string vrednost)
        {
            try
            {
                using (var povezava = PovezavaBaze.PridobiPovezavo())
                {
                    povezava.Open();
                    // INSERT OR REPLACE: če ključ že obstaja, ga prepiše, sicer doda novo vrstico
                    string sql = "INSERT OR REPLACE INTO nastavitve (kljuc, vrednost) VALUES (@kljuc, @vrednost)";
                    using (var ukaz = new SQLiteCommand(sql, povezava))
                    {
                        ukaz.Parameters.AddWithValue("@kljuc", kljuc);
                        ukaz.Parameters.AddWithValue("@vrednost", vrednost);
                        ukaz.ExecuteNonQuery();   // izvede ukaz, ne vrača podatkov
                    }
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju nastavitve:") + "\n" + ex.Message);
            }
        }
    }
}
