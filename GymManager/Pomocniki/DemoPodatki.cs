using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Napolni bazo z realističnimi demo podatki za predstavitev:
    //   - 24 članov (registrirani v zadnjih 6 mesecih), geslo vseh je "demo123"
    //   - zgodovina članarin in plačil (nekateri redno podaljšujejo, drugi so prenehali)
    //   - 2 nova člana, ki čakata na plačilo
    //   - obiski v zadnjih 90 dneh (samo na dneve z veljavno članarino), nekaj jih je zdaj v fitnesu
    //   - vadbe ta in naslednji teden s prijavami
    //   - dnevnik teže za testno članico Ano (clan@gym.si)
    //
    // Vse se zapiše v ENI povezavi in ENI transakciji: hitro (več tisoč vrstic v sekundi)
    // in če gre kaj narobe, se ne shrani nič (baza ne ostane napol napolnjena).
    public static class DemoPodatki
    {
        public const string GesloDemo = "demo123";

        // Obdobje veljavnosti ene članarine
        public class Obdobje
        {
            public DateTime Od;
            public DateTime Do;
        }

        private class DemoClan
        {
            public int Id;
            public List<Obdobje> Obdobja = new List<Obdobje>();
            public double Zagnanost;   // verjetnost, da na veljaven dan pride v fitnes (0,15–0,6)
        }

        private static readonly string[,] Imena =
        {
            { "Luka", "Kovač" }, { "Maja", "Horvat" }, { "Nejc", "Zupan" }, { "Eva", "Krajnc" },
            { "Jan", "Potočnik" }, { "Nika", "Mlakar" }, { "Žiga", "Vidmar" }, { "Lara", "Kos" },
            { "Matic", "Golob" }, { "Tina", "Turk" }, { "Rok", "Božič" }, { "Sara", "Kralj" },
            { "Miha", "Zajc" }, { "Ana", "Pirc" }, { "Gašper", "Hribar" }, { "Urška", "Kavčič" },
            { "Tim", "Rozman" }, { "Neža", "Petek" }, { "Blaž", "Kolar" }, { "Pia", "Koren" },
            { "Aljaž", "Jerman" }, { "Zala", "Medved" }, { "David", "Bizjak" }, { "Hana", "Zorko" }
        };

        private static readonly string[] Trenerji = { "Nina Kos", "Rok Bevc", "Tjaša Lah", "Marko Žagar" };

        // Ure prihodov: večer je najbolj poln, zato se 17, 18 in 19 ponovijo
        private static readonly int[] UrePrihodov = { 6, 7, 7, 8, 9, 11, 12, 12, 15, 16, 16, 17, 17, 17, 18, 18, 18, 18, 19, 19, 19, 20, 20, 21 };

        // TODO (Kevin): Ali ima član na ta dan veljavno članarino?
        //   Član ima seznam obdobij (vsaka plačana članarina je eno obdobje od Od do Do, oba dneva vključena).
        //   Vrni true, če "dan" leži v KATEREM KOLI obdobju, sicer false.
        //   Uporabi se, da demo član pride v fitnes samo na dneve, ko ima veljavno članarino.
        //
        //   Ogrodje:
        //       foreach (Obdobje o in obdobja)
        //       {
        //           if (dan >= ___ && dan <= ___)
        //               return ___;
        //       }
        //       return ___;
        //
        //   POZOR: to napiši, PREDEN v Nastavitvah klikneš "Naloži demo podatke".
        //   Dokler metoda vrača vedno false, demo podatki ne bodo imeli obiskov in prijav na vadbe.
        public static bool JeVeljavnaNaDan(List<Obdobje> obdobja, DateTime dan)
        {

            foreach (Obdobje o in obdobja)
            {
                if (dan >= o.Od && dan <= o.Do)
                    return true;
            }

            return false;
        }

        public static bool SoZeNalozeni()
        {
            return Nastavitve.Preberi("demo_podatki", "0") == "1";
        }

        // Vrne kratek povzetek, kaj je bilo dodano
        public static string Nalozi()
        {
            if (SoZeNalozeni())
                throw new InvalidOperationException(Jezik.T("Demo podatki so že naloženi."));

            Random nakljucno = new Random(2026);   // vedno isto seme -> vsakič enaki podatki
            DateTime danes = DateTime.Today;
            DateTime zdaj = DateTime.Now;

            List<VrstaClanarine> vrste = ClanarineBaza.PreberiAktivneVrste();
            VrstaClanarine dnevna = PoisciVrsto(vrste, 1);
            VrstaClanarine mesecna = PoisciVrsto(vrste, 30);
            VrstaClanarine letna = PoisciVrsto(vrste, 365);

            // Isti hash za vse demo člane (BCrypt je namenoma počasen, 24x bi trajalo predolgo)
            string hash = BCrypt.Net.BCrypt.HashPassword(GesloDemo);

            int stClanov = 0, stClanarin = 0, stObiskov = 0, stTerminov = 0, stPrijav = 0;

            using (var povezava = PovezavaBaze.PridobiPovezavo())
            {
                povezava.Open();
                using (var transakcija = povezava.BeginTransaction())
                {
                    int receptorId = Skalar(povezava, transakcija, "SELECT IFNULL(MIN(id), 1) FROM uporabniki WHERE vloga = 'receptor'");
                    List<DemoClan> clani = new List<DemoClan>();

                    // ===== Člani, članarine in plačila =====
                    for (int i = 0; i < Imena.GetLength(0); i++)
                    {
                        DateTime registriran = danes.AddDays(-nakljucno.Next(10, 180));
                        DemoClan clan = new DemoClan { Zagnanost = 0.15 + nakljucno.NextDouble() * 0.45 };
                        clan.Id = DodajClana(povezava, transakcija, Imena[i, 0], Imena[i, 1], hash, registriran, nakljucno);
                        stClanov++;

                        // Zgodovina članarin: vsaka se začne dan po koncu prejšnje
                        DateTime zacetek = registriran;
                        bool letnaZe = false;
                        while (zacetek <= danes)
                        {
                            VrstaClanarine vrsta = mesecna;
                            int kocka = nakljucno.Next(100);
                            if (kocka < 8) vrsta = dnevna;
                            else if (kocka < 18 && !letnaZe) { vrsta = letna; letnaZe = true; }

                            DateTime konec = zacetek.AddDays(vrsta.TrajanjeDni - 1);
                            string status = konec < danes ? "potekla" : "aktivna";
                            DodajClanarinoInPlacilo(povezava, transakcija, clan.Id, vrsta, zacetek, konec, status, receptorId, nakljucno);
                            clan.Obdobja.Add(new Obdobje { Od = zacetek, Do = konec });
                            stClanarin++;

                            // 80 % podaljša takoj, 10 % se vrne po premoru, 10 % preneha
                            int odlocitev = nakljucno.Next(100);
                            if (odlocitev < 80)
                                zacetek = konec.AddDays(1);
                            else if (odlocitev < 90)
                                zacetek = konec.AddDays(nakljucno.Next(15, 45));
                            else
                                break;
                        }
                        clani.Add(clan);
                    }

                    // Dva nova člana, ki se še nista oglasila na recepciji (čakata na plačilo)
                    string[,] novi = { { "Klemen", "Vrhovnik" }, { "Iza", "Hočevar" } };
                    for (int i = 0; i < 2; i++)
                    {
                        int id = DodajClana(povezava, transakcija, novi[i, 0], novi[i, 1], hash, danes.AddDays(-i - 1), nakljucno);
                        Izvedi(povezava, transakcija,
                            "INSERT INTO clanarine (clan_id, vrsta_id, status, osnovna_cena, cena) VALUES (@p0, @p1, 'caka_placilo', @p2, @p2)",
                            id, mesecna.Id, mesecna.Cena);
                        stClanov++;
                    }

                    // ===== Obiski v zadnjih 90 dneh =====
                    foreach (DemoClan clan in clani)
                    {
                        for (DateTime dan = danes.AddDays(-89); dan <= danes; dan = dan.AddDays(1))
                        {
                            if (!JeVeljavnaNaDan(clan.Obdobja, dan) || nakljucno.NextDouble() > clan.Zagnanost)
                                continue;

                            DateTime prihod = dan.AddHours(UrePrihodov[nakljucno.Next(UrePrihodov.Length)]).AddMinutes(nakljucno.Next(60));
                            DateTime odhod = prihod.AddMinutes(nakljucno.Next(45, 121));
                            if (prihod > zdaj)
                                continue;   // danes, a še ni prišel

                            // Kdor je prišel danes in še ni končal, je zdaj v fitnesu (odhod je prazen)
                            object odhodBaza = odhod > zdaj ? (object)DBNull.Value : Oblika.ZaBazo(odhod);
                            Izvedi(povezava, transakcija,
                                "INSERT INTO obiski (clan_id, prihod, odhod, vpisal_id) VALUES (@p0, @p1, @p2, @p3)",
                                clan.Id, Oblika.ZaBazo(prihod), odhodBaza, receptorId);
                            stObiskov++;
                        }
                    }

                    // ===== Vadbe ta in naslednji teden (pon–sob) s prijavami =====
                    List<VrstaVadbe> vrsteVadb = VadbeBaza.PreberiVrsteVadb();
                    int[] ure = { 7, 12, 17, 18, 19 };
                    string[] dvorane = { "Dvorana A", "Dvorana B", "Dvorana A", "Dvorana B", "Dvorana A" };
                    DateTime ponedeljek = VadbeBaza.PonedeljekTedna(danes);

                    for (int d = 0; d < 14 && vrsteVadb.Count > 0; d++)
                    {
                        DateTime dan = ponedeljek.AddDays(d);
                        if (dan.DayOfWeek == DayOfWeek.Sunday)
                            continue;

                        for (int s = 0; s < ure.Length; s++)
                        {
                            VrstaVadbe vrsta = vrsteVadb[(d + s) % vrsteVadb.Count];
                            DateTime zacetek = dan.AddHours(ure[s]);
                            DateTime konec = zacetek.AddMinutes(vrsta.TrajanjeMin);

                            // Če je dvorana ob tem času že zasedena (npr. s Kevinovim terminom), termin izpustimo
                            if (Skalar(povezava, transakcija,
                                    "SELECT COUNT(*) FROM termini_vadb WHERE dvorana = @p0 AND odpovedan = 0 AND zacetek < @p1 AND konec > @p2",
                                    dvorane[s], Oblika.ZaBazo(konec), Oblika.ZaBazo(zacetek)) > 0)
                                continue;

                            int kapaciteta = vrsta.Naziv == "Spinning" ? 15 : 12;
                            Izvedi(povezava, transakcija,
                                "INSERT INTO termini_vadb (vrsta_id, trener, zacetek, konec, dvorana, kapaciteta) VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                                vrsta.Id, Trenerji[(d + s) % Trenerji.Length], Oblika.ZaBazo(zacetek), Oblika.ZaBazo(konec), dvorane[s], kapaciteta);
                            int terminId = Skalar(povezava, transakcija, "SELECT last_insert_rowid()");
                            stTerminov++;

                            // Prijavijo se le člani z veljavno članarino na ta dan; nekatere vadbe so polne
                            List<DemoClan> kandidati = new List<DemoClan>();
                            foreach (DemoClan c in clani)
                                if (JeVeljavnaNaDan(c.Obdobja, dan))
                                    kandidati.Add(c);

                            int prijav = Math.Min(kandidati.Count, nakljucno.Next(2, kapaciteta + 1));
                            for (int p = 0; p < prijav; p++)
                            {
                                int izbran = nakljucno.Next(kandidati.Count);
                                Izvedi(povezava, transakcija,
                                    "INSERT INTO prijave_vadbe (termin_id, clan_id, status, datum_prijave) VALUES (@p0, @p1, 'prijavljen', @p2)",
                                    terminId, kandidati[izbran].Id, Oblika.ZaBazo(zacetek.AddDays(-nakljucno.Next(1, 5))));
                                kandidati.RemoveAt(izbran);   // isti član se na isti termin ne prijavi dvakrat
                                stPrijav++;
                            }
                        }
                    }

                    // ===== Dnevnik teže za Ano (clan@gym.si) =====
                    int ana = Skalar(povezava, transakcija, "SELECT IFNULL(MIN(id), 0) FROM uporabniki WHERE email = 'clan@gym.si'");
                    if (ana > 0)
                    {
                        Izvedi(povezava, transakcija, "UPDATE uporabniki SET visina_cm = IFNULL(visina_cm, 168) WHERE id = @p0", ana);
                        double teza = 71.8;
                        for (int t = 11; t >= 0; t--)
                        {
                            Izvedi(povezava, transakcija,
                                "INSERT INTO teza_vnosi (clan_id, datum, teza_kg, opomba) VALUES (@p0, @p1, @p2, @p3)",
                                ana, Oblika.ZaBazo(danes.AddDays(-7 * t)), Math.Round(teza, 1), t == 11 ? "Začetek" : null);
                            teza -= 0.2 + nakljucno.NextDouble() * 0.4;
                        }
                    }

                    // Oznaka, da so demo podatki naloženi (da jih nihče ne naloži dvakrat)
                    Izvedi(povezava, transakcija, "INSERT OR REPLACE INTO nastavitve (kljuc, vrednost) VALUES ('demo_podatki', '1')");

                    transakcija.Commit();
                }
            }

            return Jezik.T("Dodano: {0} članov, {1} članarin s plačili, {2} obiskov, {3} vadb in {4} prijav na vadbe.",
                stClanov, stClanarin, stObiskov, stTerminov, stPrijav);
        }

        // ===== Pomožne metode =====

        private static VrstaClanarine PoisciVrsto(List<VrstaClanarine> vrste, int trajanjeDni)
        {
            foreach (VrstaClanarine v in vrste)
                if (v.TrajanjeDni == trajanjeDni)
                    return v;
            return vrste[0];   // če admin cenik spremeni, vzamemo prvo vrsto
        }

        private static int DodajClana(SQLiteConnection povezava, SQLiteTransaction transakcija,
                                      string ime, string priimek, string hash, DateTime registriran, Random nakljucno)
        {
            string email = (BrezSumnikov(ime) + "." + BrezSumnikov(priimek)).ToLower() + "@demo.si";
            Izvedi(povezava, transakcija,
                @"INSERT INTO uporabniki (ime, priimek, email, geslo_hash, telefon, datum_rojstva, visina_cm, jezik, vloga, qr_koda, ustvarjen)
                  VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, 'sl', 'clan', @p7, @p8)",
                ime, priimek, email, hash,
                "04" + nakljucno.Next(0, 2) + " " + nakljucno.Next(100, 999) + " " + nakljucno.Next(100, 999),
                Oblika.ZaBazo(new DateTime(nakljucno.Next(1970, 2007), nakljucno.Next(1, 13), nakljucno.Next(1, 29))),
                nakljucno.Next(158, 196),
                Guid.NewGuid().ToString("N"),
                Oblika.ZaBazo(registriran.AddHours(nakljucno.Next(8, 21))));
            return Skalar(povezava, transakcija, "SELECT last_insert_rowid()");
        }

        private static void DodajClanarinoInPlacilo(SQLiteConnection povezava, SQLiteTransaction transakcija, int clanId,
                                                    VrstaClanarine vrsta, DateTime od, DateTime @do, string status, int receptorId, Random nakljucno)
        {
            Izvedi(povezava, transakcija,
                "INSERT INTO clanarine (clan_id, vrsta_id, datum_od, datum_do, status, osnovna_cena, cena) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p5)",
                clanId, vrsta.Id, Oblika.ZaBazo(od), Oblika.ZaBazo(@do), status, vrsta.Cena);
            int clanarinaId = Skalar(povezava, transakcija, "SELECT last_insert_rowid()");

            // Plačilo na dan začetka (podaljšanje je lahko plačano nekaj dni prej)
            DateTime placano = od.AddDays(-nakljucno.Next(0, 4)).AddHours(nakljucno.Next(8, 20));
            if (placano > DateTime.Now)
                placano = DateTime.Now.AddMinutes(-5);
            Izvedi(povezava, transakcija,
                "INSERT INTO placila (clanarina_id, znesek, nacin, datum, prejel_id) VALUES (@p0, @p1, @p2, @p3, @p4)",
                clanarinaId, vrsta.Cena, nakljucno.Next(2) == 0 ? "gotovina" : "kartica", Oblika.ZaBazo(placano), receptorId);
        }

        // Ukaz s parametri @p0, @p1, ... (krajše, ker jih je v tem razredu veliko)
        private static void Izvedi(SQLiteConnection povezava, SQLiteTransaction transakcija, string sql, params object[] vrednosti)
        {
            using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
            {
                for (int i = 0; i < vrednosti.Length; i++)
                    ukaz.Parameters.AddWithValue("@p" + i, vrednosti[i] ?? DBNull.Value);
                ukaz.ExecuteNonQuery();
            }
        }

        private static int Skalar(SQLiteConnection povezava, SQLiteTransaction transakcija, string sql, params object[] vrednosti)
        {
            using (var ukaz = new SQLiteCommand(sql, povezava, transakcija))
            {
                for (int i = 0; i < vrednosti.Length; i++)
                    ukaz.Parameters.AddWithValue("@p" + i, vrednosti[i] ?? DBNull.Value);
                return Convert.ToInt32(ukaz.ExecuteScalar());
            }
        }

        private static string BrezSumnikov(string besedilo)
        {
            return besedilo.Replace("č", "c").Replace("š", "s").Replace("ž", "z")
                           .Replace("Č", "C").Replace("Š", "S").Replace("Ž", "Z");
        }
    }
}
