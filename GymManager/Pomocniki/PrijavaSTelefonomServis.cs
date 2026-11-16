using System;
using System.Security.Cryptography;
using System.Text;
using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // Logika prijave s telefonom (kot pri Discordu / WhatsApp Webu).
    //
    // Potek:
    //   1. Računalnik ustvari naključen žeton in pokaže QR kodo z naslovom
    //      http://<IP računalnika>:5000/prijava?zeton=...
    //   2. Član kodo skenira s kamero telefona, odpre se mobilna stran (SpletniStreznik + MobilneStrani).
    //      - prvič vpiše e-mail in geslo in lahko obkljuka "Zapomni si ta telefon"
    //      - če si ga je telefon zapomnil, samo klikne "Potrdi"
    //   3. Strežnik žeton označi kot "potrjen" in shrani, kdo ga je potrdil.
    //   4. Okno na računalniku vsako sekundo vpraša PreveriPotrditev. Ko je žeton potrjen,
    //      ga označi kot "porabljen" (enkraten!) in prijavi tega uporabnika.
    //
    // Strežnik samo kliče metode tega razreda; vsa pravila so tukaj.
    public static class PrijavaSTelefonomServis
    {
        public const int VeljavnostSekund = 120;   // QR koda velja 2 minuti
        public const int NajvecPoskusov = 5;       // največ 5 napačnih gesel na eno kodo
        public const int DniNaprave = 30;          // telefon si prijavo zapomni 30 dni

        // Ustvari nov žeton, ga shrani v bazo in vrne
        public static string NovZeton()
        {
            PrijavaTelefonBaza.OznaciPotekle();

            string zeton = NakljucniNiz(32);
            PrijavaTelefonBaza.DodajZeton(zeton, DateTime.Now.AddSeconds(VeljavnostSekund));
            return zeton;
        }

        // Ali se žeton (QR koda) še lahko uporabi? Vrne besedilo napake ali null, če je vse v redu.
        public static string PreveriZeton(PrijavniZeton z)
        {
            if (z == null)
                return Jezik.T("Koda ne obstaja. Na računalniku klikni Nova koda.");

            // Žeton je enkraten: ko je potrjen ali porabljen, ga ni mogoče uporabiti znova
            if (z.Status != "caka")
                return Jezik.T("Koda je že bila uporabljena.");

            if (DateTime.Now > z.VeljaDo)
                return Jezik.T("Koda je potekla. Na računalniku klikni Nova koda.");

            // Zaščita pred ugibanjem gesla: po 5 napačnih poskusih je koda neuporabna
            if (z.NapacniPoskusi >= NajvecPoskusov)
                return Jezik.T("Preveč napačnih poskusov. Na računalniku klikni Nova koda.");

            return null;
        }

        // Telefon brez zapomnjene prijave: e-mail in geslo.
        // Vrne besedilo napake ali null. Če je zapomni = true, vrne v napravaZeton nov žeton telefona (za piškotek).
        public static string PrijaviZGeslom(string zeton, string email, string geslo, bool zapomni,
                                             string imeNaprave, string ipTelefona,
                                             out string ime, out string napravaZeton)
        {
            ime = null;
            napravaZeton = null;

            PrijavniZeton z = PrijavaTelefonBaza.PoisciZeton(zeton);
            string napaka = PreveriZeton(z);
            if (napaka != null)
                return napaka;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(geslo))
                return Jezik.T("Vpišite e-mail in geslo.");

            // Isto preverjanje kot na navadnem prijavnem oknu (BCrypt, aktiven račun)
            Uporabnik uporabnik = PrijavaPomocnik.PreveriPrijavo(email, geslo);
            if (uporabnik == null)
            {
                PrijavaTelefonBaza.PovecajNapacnePoskuse(z.Id);
                return Jezik.T("Napačen e-mail ali geslo.");
            }

            if (!PrijavaTelefonBaza.PotrdiZeton(z.Id, uporabnik.Id, ipTelefona))
                return Jezik.T("Koda je že bila uporabljena.");

            if (zapomni)
            {
                // Telefon dobi naključen žeton (v piškotku), v bazi pa je samo njegov hash.
                // Če bi kdo ukradel bazo, s hashi ne bi mogel narediti nič.
                napravaZeton = NakljucniNiz(32);
                PrijavaTelefonBaza.DodajNapravo(uporabnik.Id, Hash(napravaZeton), imeNaprave, DateTime.Now.AddDays(DniNaprave));
            }

            ime = uporabnik.Ime;
            return null;
        }

        // Telefon z zapomnjeno prijavo: samo klik na "Potrdi". Vrne besedilo napake ali null.
        public static string PotrdiZNapravo(string zeton, string napravaZeton, string ipTelefona, out string ime)
        {
            ime = null;

            PrijavniZeton z = PrijavaTelefonBaza.PoisciZeton(zeton);
            string napaka = PreveriZeton(z);
            if (napaka != null)
                return napaka;

            Uporabnik uporabnik = UporabnikNaprave(napravaZeton);
            if (uporabnik == null)
                return Jezik.T("Ta telefon ni več povezan. Prijavi se z geslom.");

            if (!PrijavaTelefonBaza.PotrdiZeton(z.Id, uporabnik.Id, ipTelefona))
                return Jezik.T("Koda je že bila uporabljena.");

            PrijavaTelefonBaza.ZabeleziUporaboNaprave(Hash(napravaZeton));
            ime = uporabnik.Ime;
            return null;
        }

        // Komu pripada zapomnjeni telefon? null, če ga ni, je potekel ali je račun neaktiven.
        public static Uporabnik UporabnikNaprave(string napravaZeton)
        {
            if (string.IsNullOrEmpty(napravaZeton))
                return null;

            int? uporabnikId = PrijavaTelefonBaza.PoisciNapravo(Hash(napravaZeton));
            if (uporabnikId == null)
                return null;

            Uporabnik uporabnik = UporabnikiBaza.PoisciPoId(uporabnikId.Value);
            if (uporabnik == null || !uporabnik.Aktiven)
                return null;

            return uporabnik;
        }

        public static void OdjaviNapravo(string napravaZeton)
        {
            if (!string.IsNullOrEmpty(napravaZeton))
                PrijavaTelefonBaza.IzbrisiNapravo(Hash(napravaZeton));
        }

        // Kliče okno na računalniku vsako sekundo. Ko telefon potrdi prijavo, vrne uporabnika
        // in žeton označi kot "porabljen", da ga ni mogoče uporabiti še enkrat.
        public static Uporabnik PreveriPotrditev(string zeton)
        {
            PrijavniZeton z = PrijavaTelefonBaza.PoisciZeton(zeton);
            if (z == null || z.Status != "potrjen" || z.UporabnikId == null)
                return null;

            PrijavaTelefonBaza.NastaviStatus(z.Id, "porabljen");

            Uporabnik uporabnik = UporabnikiBaza.PoisciPoId(z.UporabnikId.Value);
            if (uporabnik == null || !uporabnik.Aktiven)
                return null;

            return uporabnik;
        }

        // Kriptografsko varen naključen niz (ne Random!), zapisan kot 64 šestnajstiških znakov
        private static string NakljucniNiz(int bajtov)
        {
            byte[] podatki = new byte[bajtov];
            using (RNGCryptoServiceProvider generator = new RNGCryptoServiceProvider())
            {
                generator.GetBytes(podatki);
            }
            return BitConverter.ToString(podatki).Replace("-", "").ToLower();
        }

        private static string Hash(string besedilo)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(besedilo));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
