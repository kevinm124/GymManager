using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe nad tabelo "teza_vnosi" (dnevnik teže člana)
    public static class TezaBaza
    {
        // Vsi vnosi člana, od najstarejšega do najnovejšega (tak vrstni red rabi graf)
        public static List<TezaVnos> PreberiVnose(int clanId)
        {
            List<TezaVnos> vnosi = new List<TezaVnos>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT * FROM teza_vnosi WHERE clan_id = @clan ORDER BY datum, id";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@clan", clanId);
                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                        {
                            vnosi.Add(new TezaVnos
                            {
                                Id = Convert.ToInt32(bralec["id"]),
                                ClanId = Convert.ToInt32(bralec["clan_id"]),
                                Datum = Oblika.IzBaze(bralec["datum"].ToString()),
                                TezaKg = Convert.ToDouble(bralec["teza_kg"]),
                                Opomba = bralec["opomba"] == DBNull.Value ? "" : bralec["opomba"].ToString()
                            });
                        }
                    }
                }
            }
            return vnosi;
        }

        public static void DodajVnos(TezaVnos v)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "INSERT INTO teza_vnosi (clan_id, datum, teza_kg, opomba) VALUES (@clan, @datum, @teza, @opomba)";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@clan", v.ClanId);
                    ukaz.Parameters.AddWithValue("@datum", Oblika.ZaBazo(v.Datum.Date));
                    ukaz.Parameters.AddWithValue("@teza", v.TezaKg);
                    ukaz.Parameters.AddWithValue("@opomba", string.IsNullOrWhiteSpace(v.Opomba) ? (object)DBNull.Value : v.Opomba.Trim());
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // clan_id v pogoju poskrbi, da član ne more izbrisati tujega vnosa
        public static void IzbrisiVnos(int id, int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("DELETE FROM teza_vnosi WHERE id = @id AND clan_id = @clan", povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", id);
                    ukaz.Parameters.AddWithValue("@clan", clanId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }
    }
}
