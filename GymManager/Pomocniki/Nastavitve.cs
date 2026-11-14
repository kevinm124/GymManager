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

        // Besedilo, ki ga ureja admin (npr. "o_nas_besedilo"), je shranjeno v dveh jezikih:
        //   "o_nas_besedilo"    -> slovensko
        //   "o_nas_besedilo_en" -> angleško
        // Če angleškega ni, vrne slovensko (program nikoli ne pokaže praznega mesta).
        public static string PreberiBesedilo(string kljuc)
        {
            if (Jezik.JeAnglescina)
            {
                string anglesko = Preberi(kljuc + "_en", "");
                if (anglesko != "")
                    return anglesko;
            }

            return Preberi(kljuc, "");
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
