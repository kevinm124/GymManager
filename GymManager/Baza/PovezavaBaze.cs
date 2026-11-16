using System;
using System.Data.SQLite; 
using System.IO;

namespace GymManager.Baza
{
    // Vse v zvezi s povezavo na SQLite bazo in ustvarjanjem tabel.
    public static class PovezavaBaze
    {
        // Baza je vedno poleg .exe datoteke (ne glede na to, iz katere mape zaženemo program)
        private static readonly string potBaze = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gymmanager.db");

        // ForeignKeys = true pomeni, da se ob vsaki povezavi izvede PRAGMA foreign_keys = ON
        private static readonly string povezavaString = new SQLiteConnectionStringBuilder
        {
            DataSource = potBaze,
            Version = 3,
            ForeignKeys = true
        }.ToString();

        public static string PotBaze => potBaze;

        // Mapa za slike (profilne slike, slike napredka) poleg .exe
        public static string MapaSlik => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Slike");

        public static SQLiteConnection PridobiPovezavo()
        {
            return new SQLiteConnection(povezavaString);
        }

        // Kliče se ob vsakem zagonu programa. Tabele se ustvarijo samo, če še ne obstajajo.
        public static void InicializirajBazo()
        {
            if (!File.Exists(potBaze))
                SQLiteConnection.CreateFile(potBaze);

            if (!Directory.Exists(MapaSlik))
                Directory.CreateDirectory(MapaSlik);

            using (var povezava = PridobiPovezavo())
            {
                povezava.Open();

                string ustvariTabele = @"
                    CREATE TABLE IF NOT EXISTS uporabniki (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ime TEXT NOT NULL,
                        priimek TEXT NOT NULL,
                        email TEXT NOT NULL UNIQUE,
                        geslo_hash TEXT NOT NULL,
                        telefon TEXT,
                        datum_rojstva TEXT,
                        visina_cm INTEGER,
                        cilj_teze_kg REAL,
                        jezik TEXT DEFAULT 'sl',
                        vloga TEXT NOT NULL DEFAULT 'clan',
                        pot_slike TEXT,
                        qr_koda TEXT UNIQUE,
                        aktiven INTEGER DEFAULT 1,
                        ustvarjen TEXT DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS vrste_clanarin (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        naziv TEXT NOT NULL,
                        trajanje_dni INTEGER NOT NULL,
                        cena REAL NOT NULL,
                        opis TEXT,
                        priporocena INTEGER DEFAULT 0,
                        aktivna INTEGER DEFAULT 1
                    );

                    CREATE TABLE IF NOT EXISTS clanarine (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clan_id INTEGER NOT NULL,
                        vrsta_id INTEGER NOT NULL,
                        datum_od TEXT,
                        datum_do TEXT,
                        status TEXT NOT NULL DEFAULT 'caka_placilo',
                        osnovna_cena REAL,
                        popust_zvestobe_odstotek REAL DEFAULT 0,
                        cena REAL,
                        FOREIGN KEY (clan_id) REFERENCES uporabniki(id),
                        FOREIGN KEY (vrsta_id) REFERENCES vrste_clanarin(id)
                    );

                    CREATE TABLE IF NOT EXISTS zamrznitve (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clanarina_id INTEGER NOT NULL,
                        datum_od TEXT NOT NULL,
                        datum_do TEXT NOT NULL,
                        razlog TEXT,
                        vnesel_id INTEGER,
                        FOREIGN KEY (clanarina_id) REFERENCES clanarine(id),
                        FOREIGN KEY (vnesel_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS placila (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clanarina_id INTEGER NOT NULL,
                        znesek REAL NOT NULL,
                        nacin TEXT NOT NULL,
                        datum TEXT DEFAULT CURRENT_TIMESTAMP,
                        prejel_id INTEGER,
                        FOREIGN KEY (clanarina_id) REFERENCES clanarine(id),
                        FOREIGN KEY (prejel_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS racuni (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        stevilka TEXT NOT NULL UNIQUE,
                        placilo_id INTEGER NOT NULL,
                        datum_izdaje TEXT DEFAULT CURRENT_TIMESTAMP,
                        znesek_brez_ddv REAL,
                        ddv REAL,
                        skupaj REAL,
                        FOREIGN KEY (placilo_id) REFERENCES placila(id)
                    );

                    CREATE TABLE IF NOT EXISTS vrste_vadb (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        naziv TEXT NOT NULL,
                        opis TEXT,
                        barva TEXT,
                        trajanje_min INTEGER DEFAULT 60
                    );

                    CREATE TABLE IF NOT EXISTS termini_vadb (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        vrsta_id INTEGER NOT NULL,
                        trener TEXT,
                        zacetek TEXT NOT NULL,
                        konec TEXT NOT NULL,
                        dvorana TEXT,
                        kapaciteta INTEGER NOT NULL DEFAULT 12,
                        odpovedan INTEGER DEFAULT 0,
                        FOREIGN KEY (vrsta_id) REFERENCES vrste_vadb(id)
                    );

                    CREATE TABLE IF NOT EXISTS prijave_vadbe (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        termin_id INTEGER NOT NULL,
                        clan_id INTEGER NOT NULL,
                        status TEXT NOT NULL DEFAULT 'prijavljen',
                        datum_prijave TEXT DEFAULT CURRENT_TIMESTAMP,
                        UNIQUE (termin_id, clan_id),
                        FOREIGN KEY (termin_id) REFERENCES termini_vadb(id),
                        FOREIGN KEY (clan_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS obiski (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clan_id INTEGER NOT NULL,
                        prihod TEXT NOT NULL,
                        odhod TEXT,
                        vpisal_id INTEGER,
                        FOREIGN KEY (clan_id) REFERENCES uporabniki(id),
                        FOREIGN KEY (vpisal_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS teza_vnosi (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clan_id INTEGER NOT NULL,
                        datum TEXT NOT NULL,
                        teza_kg REAL NOT NULL,
                        opomba TEXT,
                        FOREIGN KEY (clan_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS slike_napredka (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        clan_id INTEGER NOT NULL,
                        datum TEXT NOT NULL,
                        pot_slike TEXT NOT NULL,
                        opomba TEXT,
                        FOREIGN KEY (clan_id) REFERENCES uporabniki(id)
                    );

                    CREATE TABLE IF NOT EXISTS prijavni_zetoni (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        zeton TEXT NOT NULL UNIQUE,
                        ustvarjen TEXT DEFAULT CURRENT_TIMESTAMP,
                        velja_do TEXT NOT NULL,
                        status TEXT NOT NULL DEFAULT 'caka',
                        uporabnik_id INTEGER,
                        ip_telefona TEXT,
                        napacni_poskusi INTEGER DEFAULT 0,
                        FOREIGN KEY (uporabnik_id) REFERENCES uporabniki(id)
                    );

                    -- Telefoni, ki si zapomnijo prijavo (prijava s telefonom brez gesla, kot pri Discordu).
                    -- Shranimo samo SHA-256 hash žetona naprave, ne žetona samega.
                    CREATE TABLE IF NOT EXISTS naprave (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        uporabnik_id INTEGER NOT NULL,
                        zeton_hash TEXT NOT NULL UNIQUE,
                        ime TEXT,
                        ustvarjena TEXT NOT NULL,
                        zadnja_uporaba TEXT,
                        velja_do TEXT NOT NULL,
                        FOREIGN KEY (uporabnik_id) REFERENCES uporabniki(id)
                    );

                    -- Nastavitve so shranjene kot pari ključ -> vrednost (kot v CarRental)
                    CREATE TABLE IF NOT EXISTS nastavitve (
                        kljuc TEXT PRIMARY KEY,
                        vrednost TEXT
                    );
                ";

                using (var ukaz = new SQLiteCommand(ustvariTabele, povezava))
                {
                    ukaz.ExecuteNonQuery();
                }

                VstaviPrivzeteNastavitve(povezava);
                VstaviPrivzeteVrsteClanarin(povezava);
                VstaviPrivzeteUporabnike(povezava);
                VstaviPrivzeteVrsteVadb(povezava);
            }
        }

        // Privzete nastavitve. INSERT OR IGNORE pomeni: če ključ že obstaja, ga ne prepiši.
        private static void VstaviPrivzeteNastavitve(SQLiteConnection povezava)
        {
            string[,] privzete =
            {
                { "ime_fitnesa", "GymManager Fitness" },
                { "slogan", "Postani najboljša verzija sebe." },
                { "naslov", "Glavni trg 1, 1000 Ljubljana" },
                { "telefon", "01 234 56 78" },
                { "email", "info@gym.si" },
                { "delovni_cas", "Pon–Pet 6:00–22:00, Sob–Ned 8:00–20:00" },
                { "tema", "temna" },
                { "jezik", "sl" },
                { "ddv_odstotek", "22" },
                { "podjetje_naziv", "GymManager d.o.o." },
                { "podjetje_naslov", "Glavni trg 1, 1000 Ljubljana" },
                { "podjetje_davcna", "SI12345678" },
                { "prag_bronze", "3" },
                { "prag_silver", "6" },
                { "prag_gold", "12" },
                { "popust_bronze", "5" },
                { "popust_silver", "10" },
                { "popust_gold", "15" },
                { "min_dni_zamrznitve", "7" },
                { "max_dni_zamrznitve", "30" },
                { "vrata_streznika", "5000" },
                { "veljavnost_zetona_sekund", "120" },

                // ===== Besedila na začetni strani (ureja jih admin v nastavitvah) =====
                // Ključ s končnico "_en" je angleška različica (glej Nastavitve.PreberiBesedilo)
                { "slogan_en", "Become the best version of yourself." },
                { "delovni_cas_en", "Mon–Fri 6:00–22:00, Sat–Sun 8:00–20:00" },
                { "uvod_nadnaslov", "FITNES  ·  SKUPINSKE VADBE  ·  OSEBNI TRENER" },
                { "uvod_nadnaslov_en", "GYM  ·  GROUP CLASSES  ·  PERSONAL TRAINING" },
                { "uvod_opis", "Sodobno opremljen fitnes v središču mesta, vadbe za vse ravni in trenerji, ki te pripeljejo do cilja." },
                { "uvod_opis_en", "A modern gym in the city centre, classes for every level and trainers who get you to your goal." },
                { "o_nas_besedilo", "Smo fitnes, kjer se počutiš dobrodošlo, ne glede na to, ali začenjaš ali treniraš že leta. Na več kot 600 m² te čakajo najsodobnejše naprave, proste uteži, prostor za funkcionalno vadbo in savna. Naši trenerji ti pomagajo sestaviti program, ki ga boš z veseljem izvajal." },
                { "o_nas_besedilo_en", "We are a gym where you feel welcome, whether you are just starting or have been training for years. Over 600 m² of modern machines, free weights, a functional training area and a sauna are waiting for you. Our trainers will help you build a programme you will enjoy." },
                { "stat1_stevilka", "500+" },
                { "stat1_opis", "zadovoljnih članov" },
                { "stat1_opis_en", "happy members" },
                { "stat2_stevilka", "25+" },
                { "stat2_opis", "skupinskih vadb na teden" },
                { "stat2_opis_en", "group classes per week" },
                { "stat3_stevilka", "7 dni" },
                { "stat3_stevilka_en", "7 days" },
                { "stat3_opis", "v tednu odprto" },
                { "stat3_opis_en", "a week open" },
                { "ponudba1_naslov", "Fitnes" },
                { "ponudba1_naslov_en", "Gym floor" },
                { "ponudba1_opis", "Več kot 600 m² prostora z najsodobnejšimi napravami in prostimi utežmi." },
                { "ponudba1_opis_en", "Over 600 m² with the latest machines and free weights." },
                { "ponudba2_naslov", "Skupinske vadbe" },
                { "ponudba2_naslov_en", "Group classes" },
                { "ponudba2_opis", "HIIT, joga, pilates, spinning in funkcionalna vadba pod vodstvom trenerjev." },
                { "ponudba2_opis_en", "HIIT, yoga, pilates, spinning and functional training led by our trainers." },
                { "ponudba3_naslov", "Osebni trener" },
                { "ponudba3_naslov_en", "Personal trainer" },
                { "ponudba3_opis", "Individualen program vadbe in prehrane, prilagojen tvojim ciljem." },
                { "ponudba3_opis_en", "An individual training and nutrition plan tailored to your goals." },
                { "ponudba4_naslov", "Savna" },
                { "ponudba4_naslov_en", "Sauna" },
                { "ponudba4_opis", "Finska savna in prostor za sprostitev po napornem treningu." },
                { "ponudba4_opis_en", "A Finnish sauna and a relaxation area after a hard workout." }
            };

            string sql = "INSERT OR IGNORE INTO nastavitve (kljuc, vrednost) VALUES (@kljuc, @vrednost)";

            for (int i = 0; i < privzete.GetLength(0); i++)
            {
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@kljuc", privzete[i, 0]);
                    ukaz.Parameters.AddWithValue("@vrednost", privzete[i, 1]);
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Ob prvem zagonu (ko je tabela še prazna) vstavi tri privzete vrste članarin:
        // dnevno, mesečno (priporočena) in letno.
        private static void VstaviPrivzeteVrsteClanarin(SQLiteConnection povezava)
        {
            int stevilo; //koliko vrstic je v tabeli
            using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM vrste_clanarin", povezava))
            {
                stevilo = Convert.ToInt32(ukaz.ExecuteScalar());
            }

            // Vrste že obstajajo (to ni prvi zagon), zato ne vstavljamo ničesar
            if (stevilo > 0)
            {
                return;
            }

            // Prvi zagon: vstavimo tri privzete vrste članarin
            VstaviVrsto(povezava, "Dnevna", 1, 10.0, "Enkraten obisk fitnesa", 0);
            VstaviVrsto(povezava, "Mesečna", 30, 45.0, "Neomejen obisk za 30 dni", 1);
            VstaviVrsto(povezava, "Letna", 365, 420.0, "Neomejen obisk za celo leto", 0);
        }

        // Ob prvem zagonu vstavi nekaj vrst vadb (naziv, opis, barva v urniku, trajanje v minutah)
        private static void VstaviPrivzeteVrsteVadb(SQLiteConnection povezava)
        {
            using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM vrste_vadb", povezava))
            {
                if (Convert.ToInt32(ukaz.ExecuteScalar()) > 0)
                    return;
            }

            string[,] vrste =
            {
                { "Joga", "Raztezanje, dihanje in sprostitev", "#22C55E", "60" },
                { "HIIT", "Visoko intenzivna intervalna vadba", "#F59E0B", "45" },
                { "Pilates", "Krepitev globokih mišic in drže", "#3B82F6", "60" },
                { "Spinning", "Vadba na sobnem kolesu ob glasbi", "#EF4444", "45" },
                { "Funkcionalna vadba", "Vaje z lastno težo in rekviziti", "#A855F7", "60" }
            };

            string sql = "INSERT INTO vrste_vadb (naziv, opis, barva, trajanje_min) VALUES (@naziv, @opis, @barva, @trajanje)";
            for (int i = 0; i < vrste.GetLength(0); i++)
            {
                using (var ukaz = new SQLiteCommand(sql, povezava))
                {
                    ukaz.Parameters.AddWithValue("@naziv", vrste[i, 0]);
                    ukaz.Parameters.AddWithValue("@opis", vrste[i, 1]);
                    ukaz.Parameters.AddWithValue("@barva", vrste[i, 2]);
                    ukaz.Parameters.AddWithValue("@trajanje", int.Parse(vrste[i, 3]));
                    ukaz.ExecuteNonQuery();
                }
            }
        }

        // Ob prvem zagonu ustvari tri testne račune (po enega za vsako vlogo).
        // Gesla NIKOLI ne shranjujemo v bazo direktno, ampak samo njihov BCrypt hash.
        private static void VstaviPrivzeteUporabnike(SQLiteConnection povezava)
        {
            int stevilo;
            using (var ukaz = new SQLiteCommand("SELECT COUNT(*) FROM uporabniki", povezava))
            {
                stevilo = Convert.ToInt32(ukaz.ExecuteScalar());
            }

            if (stevilo > 0)
            {
                return;
            }

            VstaviUporabnika(povezava, "Admin", "Administrator", "admin@gym.si", "admin123", "admin");
            VstaviUporabnika(povezava, "Rok", "Receptor", "recepcija@gym.si", "recepcija123", "receptor");
            VstaviUporabnika(povezava, "Ana", "Novak", "clan@gym.si", "clan123", "clan");
        }

        private static void VstaviUporabnika(SQLiteConnection povezava, string ime, string priimek, string email, string geslo, string vloga)
        {
            string sql = "INSERT INTO uporabniki (ime, priimek, email, geslo_hash, vloga, qr_koda) " +
                         "VALUES (@ime, @priimek, @email, @geslo_hash, @vloga, @qr_koda)";

            using (var ukaz = new SQLiteCommand(sql, povezava))
            {
                ukaz.Parameters.AddWithValue("@ime", ime);
                ukaz.Parameters.AddWithValue("@priimek", priimek);
                ukaz.Parameters.AddWithValue("@email", email);
                ukaz.Parameters.AddWithValue("@geslo_hash", BCrypt.Net.BCrypt.HashPassword(geslo));
                ukaz.Parameters.AddWithValue("@vloga", vloga);
                // Unikatna koda za vstop s QR kodo (uporabimo jo v fazi 13)
                ukaz.Parameters.AddWithValue("@qr_koda", Guid.NewGuid().ToString("N"));
                ukaz.ExecuteNonQuery();
            }
        }

        // Vstavi eno vrsto članarine v tabelo vrste_clanarin
        private static void VstaviVrsto(SQLiteConnection povezava, string naziv, int trajanje, double cena, string opis, int priporocena)
        {
            string sql = "INSERT INTO vrste_clanarin (naziv, trajanje_dni, cena, opis, priporocena) " +
                         "VALUES (@naziv, @trajanje, @cena, @opis, @priporocena)";

            using (var ukaz = new SQLiteCommand(sql, povezava))
            {
                ukaz.Parameters.AddWithValue("@naziv", naziv);
                ukaz.Parameters.AddWithValue("@trajanje", trajanje);
                ukaz.Parameters.AddWithValue("@cena", cena);
                ukaz.Parameters.AddWithValue("@opis", opis);
                ukaz.Parameters.AddWithValue("@priporocena", priporocena);
                ukaz.ExecuteNonQuery();   // izvede INSERT (ne vrača podatkov)
            }
        }
    }
}
