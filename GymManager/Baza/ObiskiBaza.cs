using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe za evidenco obiskov (prihodi in odhodi)
    public static class ObiskiBaza
    {
        // Osnova SELECT-a: obisk + podatki člana + ime receptorja, ki je vpisal prihod
        private const string SelectObiski = @"
            SELECT o.id, o.clan_id, o.prihod, o.odhod,
                   u.ime || ' ' || u.priimek AS clan_ime, u.email AS clan_email, u.pot_slike,
                   z.ime || ' ' || z.priimek AS vpisal_ime
            FROM obiski o
            JOIN uporabniki u ON u.id = o.clan_id
            LEFT JOIN uporabniki z ON z.id = o.vpisal_id";

        private static List<Obisk> PreberiSeznam(SQLiteCommand ukaz)
        {
            List<Obisk> obiski = new List<Obisk>();
            using (var bralec = ukaz.ExecuteReader())
            {
                while (bralec.Read())
                {
                    Obisk o = new Obisk();
                    o.Id = Convert.ToInt32(bralec["id"]);
                    o.ClanId = Convert.ToInt32(bralec["clan_id"]);
                    o.ClanIme = bralec["clan_ime"].ToString();
                    o.ClanEmail = bralec["clan_email"].ToString();
                    o.ClanSlika = bralec["pot_slike"].ToString();
                    o.Prihod = Oblika.IzBaze(bralec["prihod"].ToString());
                    if (bralec["odhod"] != DBNull.Value)
                        o.Odhod = Oblika.IzBaze(bralec["odhod"].ToString());
                    o.VpisalIme = bralec["vpisal_ime"].ToString();
                    obiski.Add(o);
                }
            }
            return obiski;
        }

        // Odprt obisk člana DANES (prihod brez odhoda). null = član ni v fitnesu.
        // Gledamo samo današnje prihode: če je receptor včeraj pozabil vpisati odhod,
        // to člana danes ne sme blokirati.
        public static Obisk OdprtObisk(int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = SelectObiski + " WHERE o.clan_id = @id AND o.odhod IS NULL AND o.prihod >= @danes ORDER BY o.prihod DESC LIMIT 1";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));
                    List<Obisk> seznam = PreberiSeznam(ukaz);
                    return seznam.Count > 0 ? seznam[0] : null;
                }
            }
        }

        // Kdo je trenutno v fitnesu (današnji prihodi brez odhoda), najnovejši prvi
        public static List<Obisk> TrenutnoPrisotni()
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = SelectObiski + " WHERE o.odhod IS NULL AND o.prihod >= @danes ORDER BY o.prihod DESC";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));
                    return PreberiSeznam(ukaz);
                }
            }
        }

        // Zgodovina obiskov med datumoma (oba vključno) z iskanjem po imenu ali e-mailu
        public static List<Obisk> Zgodovina(DateTime od, DateTime @do, string iskanje)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = SelectObiski + @"
                    WHERE o.prihod >= @od AND o.prihod < @do
                      AND (@iskanje = '' OR (u.ime || ' ' || u.priimek) LIKE @vzorec OR u.email LIKE @vzorec)
                    ORDER BY o.prihod DESC";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    string besedilo = iskanje == null ? "" : iskanje.Trim();
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(od.Date));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(@do.Date.AddDays(1)));
                    ukaz.Parameters.AddWithValue("@iskanje", besedilo);
                    ukaz.Parameters.AddWithValue("@vzorec", "%" + besedilo + "%");
                    return PreberiSeznam(ukaz);
                }
            }
        }

        // Vsi obiski enega člana (za razdelek "Obiski" pri članu), najnovejši prvi
        public static List<Obisk> ObiskiClana(int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = SelectObiski + " WHERE o.clan_id = @id ORDER BY o.prihod DESC";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    return PreberiSeznam(ukaz);
                }
            }
        }

        // Koliko obiskov je imel član v mesecu, v katerem je podani dan
        public static int SteviloObiskovVMesecu(int clanId, DateTime dan)
        {
            DateTime prvi = new DateTime(dan.Year, dan.Month, 1);
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT COUNT(*) FROM obiski WHERE clan_id = @id AND prihod >= @od AND prihod < @do";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(prvi));
                    ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(prvi.AddMonths(1)));
                    return Convert.ToInt32(ukaz.ExecuteScalar());
                }
            }
        }

        // Vpiše prihod člana (pravila mora prej preveriti Vstop.PreveriVstop)
        public static void ZabeleziPrihod(int clanId, int vpisalId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "INSERT INTO obiski (clan_id, prihod, vpisal_id) VALUES (@clan, @prihod, @vpisal)";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@clan", clanId);
                    ukaz.Parameters.AddWithValue("@prihod", Oblika.ZaBazo(DateTime.Now));
                    ukaz.Parameters.AddWithValue("@vpisal", vpisalId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // TODO (Kevin): Vpiši odhod: obisku z id-jem obiskId nastavi stolpec "odhod" na trenutni čas.
        //   Ogrodje (odstrani "//" in dopolni ___):


        public static void ZabeleziOdhod(int obiskId)
        {

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "UPDATE obiski SET odhod = @odhod WHERE id = @id";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@odhod", Oblika.ZaBazo(DateTime.Now));   // trenutni datum IN ura
                    ukaz.Parameters.AddWithValue("@id", obiskId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }
    }
}
