using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Baza
{
    // SQL poizvedbe za vrste članarin in članarine
    public static class ClanarineBaza
    {
        // Vrne aktivne vrste članarin, urejene po trajanju (dnevna, mesečna, letna)
        public static List<VrstaClanarine> PreberiAktivneVrste()
        {
            List<VrstaClanarine> vrste = new List<VrstaClanarine>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "SELECT * FROM vrste_clanarin WHERE aktivna = 1 ORDER BY trajanje_dni";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                using (var bralec = ukaz.ExecuteReader())
                {
                    while (bralec.Read())
                    {
                        VrstaClanarine v = new VrstaClanarine();
                        v.Id = Convert.ToInt32(bralec["id"]);
                        v.Naziv = bralec["naziv"].ToString();
                        v.TrajanjeDni = Convert.ToInt32(bralec["trajanje_dni"]);
                        v.Cena = Convert.ToDouble(bralec["cena"]);
                        v.Opis = bralec["opis"].ToString();
                        v.Priporocena = Convert.ToInt32(bralec["priporocena"]) == 1;
                        v.Aktivna = Convert.ToInt32(bralec["aktivna"]) == 1;
                        vrste.Add(v);
                    }
                }
            }

            return vrste;
        }

        // ===================== Cenik (vrste članarin) – ureja admin =====================

        // Vse vrste članarin, tudi neaktivne (za admina)
        public static List<VrstaClanarine> PreberiVseVrste()
        {
            List<VrstaClanarine> vrste = new List<VrstaClanarine>();

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand("SELECT * FROM vrste_clanarin ORDER BY aktivna DESC, trajanje_dni", povezava))
                using (var bralec = ukaz.ExecuteReader())
                {
                    while (bralec.Read())
                    {
                        VrstaClanarine v = new VrstaClanarine();
                        v.Id = Convert.ToInt32(bralec["id"]);
                        v.Naziv = bralec["naziv"].ToString();
                        v.TrajanjeDni = Convert.ToInt32(bralec["trajanje_dni"]);
                        v.Cena = Convert.ToDouble(bralec["cena"]);
                        v.Opis = bralec["opis"].ToString();
                        v.Priporocena = Convert.ToInt32(bralec["priporocena"]) == 1;
                        v.Aktivna = Convert.ToInt32(bralec["aktivna"]) == 1;
                        vrste.Add(v);
                    }
                }
            }

            return vrste;
        }

        // Shrani vrsto članarine: Id = 0 pomeni novo (INSERT), sicer spremembo (UPDATE).
        // Priporočena je lahko samo ena, zato ob shranjevanju priporočene drugim odvzamemo oznako.
        public static void ShraniVrsto(VrstaClanarine v)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    if (v.Priporocena)
                    {
                        using (var ukaz = new SQLiteCommand("UPDATE vrste_clanarin SET priporocena = 0", povezava, transakcija))
                            ukaz.ExecuteNonQuery();
                    }

                    string sql = v.Id == 0
                        ? @"INSERT INTO vrste_clanarin (naziv, trajanje_dni, cena, opis, priporocena, aktivna)
                            VALUES (@naziv, @trajanje, @cena, @opis, @priporocena, @aktivna)"
                        : @"UPDATE vrste_clanarin SET naziv = @naziv, trajanje_dni = @trajanje, cena = @cena,
                            opis = @opis, priporocena = @priporocena, aktivna = @aktivna WHERE id = @id";

                    using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@naziv", v.Naziv);
                        ukaz.Parameters.AddWithValue("@trajanje", v.TrajanjeDni);
                        ukaz.Parameters.AddWithValue("@cena", v.Cena);
                        ukaz.Parameters.AddWithValue("@opis", v.Opis);
                        ukaz.Parameters.AddWithValue("@priporocena", v.Priporocena ? 1 : 0);
                        ukaz.Parameters.AddWithValue("@aktivna", v.Aktivna ? 1 : 0);
                        ukaz.Parameters.AddWithValue("@id", v.Id);
                        ukaz.ExecuteNonQuery();
                    }

                    transakcija.Commit();
                }
            }
        }

        // ===================== Članarine =====================

        // Osnova SELECT-a za članarine: članarina + ime člana + vrsta (JOIN)
        private const string SelectClanarine = @"
            SELECT c.id, c.clan_id, c.vrsta_id, c.datum_od, c.datum_do, c.status, c.cena,
                   u.ime || ' ' || u.priimek AS clan_ime, u.email AS clan_email, u.ustvarjen, u.aktiven AS clan_aktiven,
                   v.naziv AS vrsta_naziv, v.trajanje_dni
            FROM clanarine c
            JOIN uporabniki u ON u.id = c.clan_id
            JOIN vrste_clanarin v ON v.id = c.vrsta_id";

        // Seznam članarin z iskanjem po članu in filtrom po statusu ("" = vsi statusi).
        // "aktivna" in "prihodnja" sta v bazi isti status ('aktivna'), razlikujeta se po datumu začetka:
        //   aktivna   = se je že začela (datum_od <= danes)
        //   prihodnja = kupljeno podaljšanje, ki se še ni začelo (datum_od > danes)
        public static List<Clanarina> PreberiClanarine(string iskanje, string status)
        {
            string sql = SelectClanarine + @"
                WHERE (@status = ''
                       OR (@status = 'aktivna' AND c.status = 'aktivna' AND c.datum_od <= @danes AND u.aktiven = 1)
                       OR (@status = 'prihodnja' AND c.status = 'aktivna' AND c.datum_od > @danes AND u.aktiven = 1)
                       OR (@status NOT IN ('aktivna', 'prihodnja') AND c.status = @status))
                  AND (@iskanje = '' OR (u.ime || ' ' || u.priimek) LIKE @vzorec OR u.email LIKE @vzorec)
                ORDER BY c.id DESC";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    string besedilo = iskanje == null ? "" : iskanje.Trim();
                    ukaz.Parameters.AddWithValue("@status", status ?? "");
                    ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));
                    ukaz.Parameters.AddWithValue("@iskanje", besedilo);
                    ukaz.Parameters.AddWithValue("@vzorec", "%" + besedilo + "%");
                    return PreberiSeznam(ukaz);
                }
            }
        }

        // Vse članarine enega člana (za razdelek "Moja članarina"), najnovejša najprej
        public static List<Clanarina> PreberiClanarineClana(int clanId)
        {
            string sql = SelectClanarine + " WHERE c.clan_id = @id ORDER BY c.id DESC";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    return PreberiSeznam(ukaz);
                }
            }
        }

        // Članarine, ki čakajo na plačilo (najstarejša registracija najprej)
        public static List<Clanarina> PreberiCakajoce()
        {
            string sql = SelectClanarine + " WHERE c.status = 'caka_placilo' ORDER BY u.ustvarjen";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                    return PreberiSeznam(ukaz);
            }
        }

        private static List<Clanarina> PreberiSeznam(SQLiteCommand ukaz)
        {
            List<Clanarina> seznam = new List<Clanarina>();

            using (var bralec = ukaz.ExecuteReader())
            {
                while (bralec.Read())
                {
                    Clanarina c = new Clanarina();
                    c.Id = Convert.ToInt32(bralec["id"]);
                    c.ClanId = Convert.ToInt32(bralec["clan_id"]);
                    c.ClanIme = bralec["clan_ime"].ToString();
                    c.ClanEmail = bralec["clan_email"].ToString();
                    c.ClanAktiven = Convert.ToInt32(bralec["clan_aktiven"]) == 1;
                    c.VrstaId = Convert.ToInt32(bralec["vrsta_id"]);
                    c.VrstaNaziv = bralec["vrsta_naziv"].ToString();
                    c.TrajanjeDni = Convert.ToInt32(bralec["trajanje_dni"]);
                    c.Status = bralec["status"].ToString();
                    c.Cena = bralec["cena"] == DBNull.Value ? 0 : Convert.ToDouble(bralec["cena"]);

                    if (bralec["datum_od"] != DBNull.Value)
                        c.DatumOd = Oblika.IzBaze(bralec["datum_od"].ToString());
                    if (bralec["datum_do"] != DBNull.Value)
                        c.DatumDo = Oblika.IzBaze(bralec["datum_do"].ToString());
                    if (bralec["ustvarjen"] != DBNull.Value)
                        c.Registriran = Oblika.IzBaze(bralec["ustvarjen"].ToString());

                    seznam.Add(c);
                }
            }

            return seznam;
        }

        // "Najpomembnejša" članarina za razlago, zakaj član nima veljavne članarine:
        // najprej zamrznjena, nato kupljena vnaprej (aktivna, ki se še ni začela), nato čakajoča,
        // sicer zadnja (potekla). Preklicane ne štejejo. Vrne null, če člana nima nobene.
        public static Clanarina ZadnjaClanarina(int clanId)
        {
            string sql = SelectClanarine + @"
                WHERE c.clan_id = @id AND c.status <> 'preklicana'
                ORDER BY CASE c.status WHEN 'zamrznjena' THEN 0 WHEN 'aktivna' THEN 1
                                       WHEN 'caka_placilo' THEN 2 ELSE 3 END,
                         c.datum_do DESC, c.id DESC
                LIMIT 1";

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    List<Clanarina> seznam = PreberiSeznam(ukaz);
                    return seznam.Count > 0 ? seznam[0] : null;
                }
            }
        }

        // Ali ima član na podani dan veljavno (aktivno) članarino?
        // Uporabimo pri prijavi na vadbo: članarina mora veljati na dan vadbe.
        // Zamrznjena ne šteje (med zamrznitvijo prijava na vadbe ni mogoča).
        public static bool VeljaNaDan(int clanId, DateTime dan)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = @"SELECT COUNT(*) FROM clanarine c
                               JOIN uporabniki u ON u.id = c.clan_id
                               WHERE c.clan_id = @id AND c.status = 'aktivna' AND u.aktiven = 1
                                 AND c.datum_od <= @dan AND c.datum_do >= @dan";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanId);
                    ukaz.Parameters.AddWithValue("@dan", Oblika.ZaBazo(dan.Date));
                    return Convert.ToInt32(ukaz.ExecuteScalar()) > 0;
                }
            }
        }

        // Do kdaj velja člana trenutna (aktivna ali zamrznjena) članarina. null = nima veljavne članarine.
        // Uporabimo jo pri podaljšanju: nova članarina se začne dan po tem datumu.
        public static DateTime? KonecVeljavneClanarine(int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                return KonecVeljavneClanarine(povezava, null, clanId);
            }
        }

        private static DateTime? KonecVeljavneClanarine(SQLiteConnection povezava, SQLiteTransaction transakcija, int clanId)
        {
            string sql = @"SELECT MAX(datum_do) FROM clanarine
                           WHERE clan_id = @id AND status IN ('aktivna', 'zamrznjena')";
            using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
            {
                ukaz.Parameters.AddWithValue("@id", clanId);
                object rezultat = ukaz.ExecuteScalar();
                if (rezultat == null || rezultat == DBNull.Value)
                    return null;
                return Oblika.IzBaze(rezultat.ToString());
            }
        }

        // Ali sme receptor članu zdaj prodati članarino?
        // Vrne null, če sme, sicer besedilo napake (za MessageBox). Pravila:
        //   1. Član nima neporavnane registracije (članarina "caka_placilo").
        //   2. Član nima že kupljenega podaljšanja (aktivna članarina, ki se še ni začela).
        //   3. Če ima veljavno članarino, je podaljšanje mogoče šele v zadnjih 7 dneh pred iztekom.
        public static string PreveriProdajo(int clanId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                return PreveriProdajo(povezava, null, clanId);
            }
        }

        private static string PreveriProdajo(SQLiteConnection povezava, SQLiteTransaction transakcija, int clanId)
        {
            // 1. Neporavnana registracija
            string sqlCaka = "SELECT COUNT(*) FROM clanarine WHERE clan_id = @id AND status = 'caka_placilo'";
            using (var ukaz = new SQLiteCommand(sqlCaka, povezava, transakcija))
            {
                ukaz.Parameters.AddWithValue("@id", clanId);
                if (Convert.ToInt32(ukaz.ExecuteScalar()) > 0)
                    return Jezik.T("Član ima članarino, ki še čaka na plačilo. Potrdite ali prekličite jo v razdelku \"Spletne registracije\".");
            }

            // 2. Že kupljeno podaljšanje (aktivna, ki se začne v prihodnosti)
            string sqlPrihodnja = @"SELECT MIN(datum_od) FROM clanarine
                                    WHERE clan_id = @id AND status = 'aktivna' AND datum_od > @danes";
            using (var ukaz = new SQLiteCommand(sqlPrihodnja, povezava, transakcija))
            {
                ukaz.Parameters.AddWithValue("@id", clanId);
                ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));
                object rezultat = ukaz.ExecuteScalar();
                if (rezultat != null && rezultat != DBNull.Value)
                {
                    DateTime zacetek = Oblika.IzBaze(rezultat.ToString());
                    return Jezik.T("Član že ima kupljeno podaljšanje, ki začne veljati {0}. Naenkrat je mogoče kupiti samo eno podaljšanje.",
                        Oblika.Datum(zacetek));
                }
            }

            // 3. Veljavna članarina: podaljšanje šele v zadnjih 7 dneh
            DateTime? konec = KonecVeljavneClanarine(povezava, transakcija, clanId);
            if (konec.HasValue && konec.Value >= DateTime.Today)
            {
                DateTime mogoceOd = ClanarinePravila.PodaljsanjeMogoceOd(konec.Value);
                if (DateTime.Today < mogoceOd)
                    return Jezik.T("Član že ima veljavno članarino do {0}. Podaljšanje je mogoče od {1} naprej.",
                        Oblika.Datum(konec.Value), Oblika.Datum(mogoceOd));
            }

            return null;
        }

        // Receptor proda (ali podaljša) članarino in takoj prejme plačilo.
        // V eni transakciji: nova članarina (aktivna) + zapis plačila.
        // Vrne obdobje, da ga lahko pokažemo v sporočilu.
        public static void ProdajClanarino(int clanId, VrstaClanarine vrsta, string nacin, int prejelId,
                                           out DateTime datumOd, out DateTime datumDo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    // Pravila preverimo še enkrat tik pred zapisom (tudi če jih je okno že preverilo)
                    string napaka = PreveriProdajo(povezava, transakcija, clanId);
                    if (napaka != null)
                        throw new InvalidOperationException(napaka);

                    DateTime? konec = KonecVeljavneClanarine(povezava, transakcija, clanId);
                    datumOd = ClanarinePravila.IzracunajZacetek(konec);
                    datumDo = ClanarinePravila.IzracunajKonec(datumOd, vrsta.TrajanjeDni);

                    string sql = @"INSERT INTO clanarine (clan_id, vrsta_id, datum_od, datum_do, status, osnovna_cena, cena)
                                   VALUES (@clan_id, @vrsta_id, @od, @do, 'aktivna', @cena, @cena);
                                   SELECT last_insert_rowid();";
                    int clanarinaId;
                    using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@clan_id", clanId);
                        ukaz.Parameters.AddWithValue("@vrsta_id", vrsta.Id);
                        ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(datumOd));
                        ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(datumDo));
                        ukaz.Parameters.AddWithValue("@cena", vrsta.Cena);
                        clanarinaId = Convert.ToInt32(ukaz.ExecuteScalar());
                    }

                    VstaviPlacilo(povezava, transakcija, clanarinaId, vrsta.Cena, nacin, prejelId);
                    transakcija.Commit();
                }
            }
        }

        // Receptor potrdi plačilo čakajoče članarine (gost se je registriral na začetni strani).
        // Članarina postane aktivna od danes (ali od konca že veljavne članarine) in dobi plačilo.
        public static void PotrdiPlacilo(int clanarinaId, string nacin, int prejelId,
                                         out DateTime datumOd, out DateTime datumDo)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    // Preberemo člana, trajanje in ceno čakajoče članarine
                    int clanId;
                    int trajanje;
                    double cena;
                    string sqlBeri = @"SELECT c.clan_id, c.cena, v.trajanje_dni FROM clanarine c
                                       JOIN vrste_clanarin v ON v.id = c.vrsta_id
                                       WHERE c.id = @id AND c.status = 'caka_placilo'";
                    using (var ukaz = new SQLiteCommand(sqlBeri, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@id", clanarinaId);
                        using (var bralec = ukaz.ExecuteReader())
                        {
                            if (!bralec.Read())
                                throw new InvalidOperationException(Jezik.T("Članarina ne čaka več na plačilo."));
                            clanId = Convert.ToInt32(bralec["clan_id"]);
                            cena = Convert.ToDouble(bralec["cena"]);
                            trajanje = Convert.ToInt32(bralec["trajanje_dni"]);
                        }
                    }

                    DateTime? konec = KonecVeljavneClanarine(povezava, transakcija, clanId);
                    datumOd = ClanarinePravila.IzracunajZacetek(konec);
                    datumDo = ClanarinePravila.IzracunajKonec(datumOd, trajanje);

                    string sqlPosodobi = @"UPDATE clanarine SET status = 'aktivna', datum_od = @od, datum_do = @do
                                           WHERE id = @id";
                    using (var ukaz = new SQLiteCommand(sqlPosodobi, povezava, transakcija))
                    {
                        ukaz.Parameters.AddWithValue("@od", Oblika.ZaBazo(datumOd));
                        ukaz.Parameters.AddWithValue("@do", Oblika.ZaBazo(datumDo));
                        ukaz.Parameters.AddWithValue("@id", clanarinaId);
                        ukaz.ExecuteNonQuery();
                    }

                    VstaviPlacilo(povezava, transakcija, clanarinaId, cena, nacin, prejelId);
                    transakcija.Commit();
                }
            }
        }

        private static void VstaviPlacilo(SQLiteConnection povezava, SQLiteTransaction transakcija, int clanarinaId, double znesek, string nacin, int prejelId)
        {
            string sql = @"INSERT INTO placila (clanarina_id, znesek, nacin, datum, prejel_id)
                           VALUES (@clanarina_id, @znesek, @nacin, @datum, @prejel_id)";
            using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
            {
                ukaz.Parameters.AddWithValue("@clanarina_id", clanarinaId);
                ukaz.Parameters.AddWithValue("@znesek", znesek);
                ukaz.Parameters.AddWithValue("@nacin", nacin);
                ukaz.Parameters.AddWithValue("@datum", Oblika.ZaBazo(DateTime.Now));
                ukaz.Parameters.AddWithValue("@prejel_id", prejelId);
                ukaz.ExecuteNonQuery();
            }
        }

        // Prekliče čakajočo članarino (npr. gost si je premislil in ne bo plačal)
        public static void PrekliciClanarino(int clanarinaId)
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                string sql = "UPDATE clanarine SET status = 'preklicana' WHERE id = @id AND status = 'caka_placilo'";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@id", clanarinaId);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        //   Vse članarine s statusom 'aktivna', ki jim je datum_do PRED današnjim dnem, označi kot 'potekla'.

        //   Preizkus: v DB Browserju nastavi neki aktivni članarini datum_do na včeraj
        //   (npr. 2026-11-14 00:00:00), zaženi program -> v seznamu članov ima status "Potekla".
        public static int PosodobiPotekle()
        {
            using (var povezava = PovezavaBaze.PridobiPovezavo()) {
            povezava.Open();
                string sql = "UPDATE clanarine SET status = 'potekla' WHERE status = 'aktivna' AND datum_do < @danes";
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@danes", Oblika.ZaBazo(DateTime.Today));
                    return ukaz.ExecuteNonQuery();
                }
            }
        }
    }
}
