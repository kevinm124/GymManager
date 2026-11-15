using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // Seznam članov za receptorja in admina (iskanje + filtri)
    public static class ClaniBaza
    {
        // Možnosti filtra v seznamu članov (prikažejo se v ComboBoxu, prevede jih Jezik)
        public const string FilterVsi = "Vsi člani";
        public const string FilterAktivna = "Z aktivno članarino";
        public const string FilterCaka = "Čaka na plačilo";
        public const string FilterPotekla = "Članarina potekla";
        public const string FilterBrez = "Brez članarine";
        public const string FilterNeaktivni = "Neaktivni računi";

        public static readonly string[] Filtri = { FilterVsi, FilterAktivna, FilterCaka, FilterPotekla, FilterBrez, FilterNeaktivni };

        // Vrne člane, ki ustrezajo iskanju (ime, priimek, e-mail ali ID) in izbranemu filtru.
        public static List<ClanPregled> PreberiClane(string iskanje, string filter)
        {
            List<ClanPregled> clani = new List<ClanPregled>();

            // Za vsakega člana poiščemo "trenutno" članarino: najprej tisto, ki velja ZDAJ,
            // nato zamrznjeno, nato kupljeno vnaprej, nato čakajočo, sicer zadnjo.
            // Podpoizvedba z ORDER BY ... LIMIT 1 vrne njen id.
            // "pokrit_do" = do kdaj je član pokrit skupaj s podaljšanji (zadnji datum_do veljavnih članarin).
            string sql = @"
                SELECT u.id, u.ime, u.priimek, u.email, u.telefon, u.pot_slike, u.aktiven,
                       v.naziv AS vrsta, c.datum_od, c.datum_do, c.status,
                       (SELECT MAX(c3.datum_do) FROM clanarine c3
                        WHERE c3.clan_id = u.id AND c3.status IN ('aktivna', 'zamrznjena')) AS pokrit_do
                FROM uporabniki u
                LEFT JOIN clanarine c ON c.id = (
                    SELECT c2.id FROM clanarine c2
                    WHERE c2.clan_id = u.id AND c2.status <> 'preklicana'
                    ORDER BY CASE WHEN c2.status = 'aktivna' AND c2.datum_od <= @danes THEN 0
                                  WHEN c2.status = 'zamrznjena' THEN 1
                                  WHEN c2.status = 'aktivna' THEN 2
                                  WHEN c2.status = 'caka_placilo' THEN 3
                                  ELSE 4 END,
                             c2.datum_do DESC, c2.id DESC
                    LIMIT 1)
                LEFT JOIN vrste_clanarin v ON v.id = c.vrsta_id
                WHERE u.vloga = 'clan'
                  AND (@iskanje = ''
                       OR (u.ime || ' ' || u.priimek) LIKE @vzorec
                       OR u.email LIKE @vzorec
                       OR CAST(u.id AS TEXT) = @iskanje)";

            // Filter doda še en pogoj
            if (filter == FilterNeaktivni)
                sql += " AND u.aktiven = 0";
            else
                sql += " AND u.aktiven = 1";

            if (filter == FilterAktivna)
                sql += " AND c.status IN ('aktivna', 'zamrznjena')";
            else if (filter == FilterCaka)
                sql += " AND c.status = 'caka_placilo'";
            else if (filter == FilterPotekla)
                sql += " AND c.status = 'potekla'";
            else if (filter == FilterBrez)
                sql += " AND c.id IS NULL";

            sql += " ORDER BY u.priimek, u.ime";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    string besedilo = iskanje == null ? "" : iskanje.Trim();
                    ukaz.Parameters.AddWithValue("@iskanje", besedilo);
                    // % pomeni "karkoli": "%ana%" najde Ana, Tatjana, ana@gym.si ...
                    ukaz.Parameters.AddWithValue("@vzorec", "%" + besedilo + "%");
                    ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));

                    using (var bralec = ukaz.ExecuteReader())
                    {
                        while (bralec.Read())
                        {
                            ClanPregled c = new ClanPregled();
                            c.Id = Convert.ToInt32(bralec["id"]);
                            c.Ime = bralec["ime"].ToString();
                            c.Priimek = bralec["priimek"].ToString();
                            c.Email = bralec["email"].ToString();
                            c.Telefon = bralec["telefon"].ToString();
                            c.PotSlike = bralec["pot_slike"].ToString();
                            c.Aktiven = Convert.ToInt32(bralec["aktiven"]) == 1;

                            if (bralec["vrsta"] != DBNull.Value)
                                c.VrstaClanarine = bralec["vrsta"].ToString();
                            if (bralec["datum_od"] != DBNull.Value)
                                c.VeljaOd = Oblika.IzBaze(bralec["datum_od"].ToString());

                            // Velja do: skupaj s podaljšanji (če ima veljavno članarino), sicer datum trenutne
                            if (bralec["pokrit_do"] != DBNull.Value)
                                c.VeljaDo = Oblika.IzBaze(bralec["pokrit_do"].ToString());
                            else if (bralec["datum_do"] != DBNull.Value)
                                c.VeljaDo = Oblika.IzBaze(bralec["datum_do"].ToString());
                            if (bralec["status"] != DBNull.Value)
                                c.StatusClanarine = bralec["status"].ToString();

                            clani.Add(c);
                        }
                    }
                }
            }

            return clani;
        }
    }
}
