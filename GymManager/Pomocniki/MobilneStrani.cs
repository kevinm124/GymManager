using System.Net;
using GymManager.Baza;
using GymManager.Modeli;

namespace GymManager.Pomocniki
{
    // HTML strani, ki jih vidi telefon pri prijavi s telefonom.
    //   GET  /prijava?zeton=...  -> obrazec z e-mailom in geslom ALI "Prijava kot Ana?" (zapomnjen telefon)
    //   POST /prijava            -> preveri geslo
    //   POST /potrdi             -> potrditev z zapomnjenim telefonom (brez gesla)
    //   POST /odjava             -> telefon pozabi prijavo
    // Pravila so v PrijavaSTelefonomServis, tukaj je samo izgled.
    public static class MobilneStrani
    {
        private const string ImePiskotka = "gm_naprava";

        public static Odgovor Obdelaj(Zahteva z)
        {
            if (z.Pot == "/prijava" && z.Metoda == "GET")
                return PrijavaGet(z);
            if (z.Pot == "/prijava" && z.Metoda == "POST")
                return PrijavaPost(z);
            if (z.Pot == "/potrdi" && z.Metoda == "POST")
                return PotrdiPost(z);
            if (z.Pot == "/odjava")
                return Odjava(z);
            if (z.Pot == "/")
                return new Odgovor { Html = StranSporocila(true, Jezik.T("Prijava s telefonom"), Jezik.T("Za prijavo skeniraj QR kodo na računalniku.")) };

            return new Odgovor { Status = "404 Not Found", Html = StranSporocila(false, "404", Jezik.T("Stran ne obstaja.")) };
        }

        private static Odgovor PrijavaGet(Zahteva z)
        {
            string zeton = z.Parameter("zeton");
            string napaka = PrijavaSTelefonomServis.PreveriZeton(PrijavaTelefonBaza.PoisciZeton(zeton));
            if (napaka != null)
                return new Odgovor { Html = StranSporocila(false, Jezik.T("Prijava ni mogoča"), napaka) };

            // Če si je telefon zapomnil prijavo, samo vprašamo "Prijava kot Ana?" (kot Discord)
            Uporabnik uporabnik = z.Parameter("drug") == "1" ? null : PrijavaSTelefonomServis.UporabnikNaprave(z.Piskotek(ImePiskotka));
            if (uporabnik != null)
                return new Odgovor { Html = StranPotrdi(zeton, uporabnik) };

            return new Odgovor { Html = StranObrazca(zeton, "", null) };
        }

        private static Odgovor PrijavaPost(Zahteva z)
        {
            string zeton = z.Parameter("zeton");
            string email = z.Parameter("email");
            bool zapomni = z.Parameter("zapomni") == "1";

            string ime, napravaZeton;
            string napaka = PrijavaSTelefonomServis.PrijaviZGeslom(zeton, email, z.Parameter("geslo"), zapomni,
                                                                   ImeNaprave(z.Brskalnik), z.Ip, out ime, out napravaZeton);
            if (napaka != null)
            {
                // Če je težava s kodo (potekla, preveč poskusov), obrazec nima smisla
                string napakaKode = PrijavaSTelefonomServis.PreveriZeton(PrijavaTelefonBaza.PoisciZeton(zeton));
                if (napakaKode != null)
                    return new Odgovor { Html = StranSporocila(false, Jezik.T("Prijava ni mogoča"), napakaKode) };

                return new Odgovor { Html = StranObrazca(zeton, email, napaka) };
            }

            Odgovor odgovor = new Odgovor { Html = StranUspeha(ime) };
            if (napravaZeton != null)
            {
                // HttpOnly: JavaScript na strani piškotka ne more prebrati.
                // Secure ne moremo nastaviti, ker je povezava HTTP (v pravem okolju bi bil HTTPS).
                odgovor.Piskotek = ImePiskotka + "=" + napravaZeton + "; Max-Age=" + (PrijavaSTelefonomServis.DniNaprave * 24 * 3600)
                                   + "; Path=/; HttpOnly; SameSite=Lax";
            }
            return odgovor;
        }

        private static Odgovor PotrdiPost(Zahteva z)
        {
            string ime;
            string napaka = PrijavaSTelefonomServis.PotrdiZNapravo(z.Parameter("zeton"), z.Piskotek(ImePiskotka), z.Ip, out ime);
            if (napaka != null)
                return new Odgovor { Html = StranSporocila(false, Jezik.T("Prijava ni mogoča"), napaka) };

            return new Odgovor { Html = StranUspeha(ime) };
        }

        private static Odgovor Odjava(Zahteva z)
        {
            PrijavaSTelefonomServis.OdjaviNapravo(z.Piskotek(ImePiskotka));
            return new Odgovor
            {
                Html = StranSporocila(true, Jezik.T("Telefon ni več povezan"), Jezik.T("Naslednjič se boš moral prijaviti z e-mailom in geslom.")),
                Piskotek = ImePiskotka + "=; Max-Age=0; Path=/"
            };
        }

        // Ime naprave iz glave User-Agent (za seznam povezanih telefonov)
        private static string ImeNaprave(string brskalnik)
        {
            if (brskalnik.Contains("iPhone")) return "iPhone";
            if (brskalnik.Contains("iPad")) return "iPad";
            if (brskalnik.Contains("Android")) return "Android";
            return Jezik.T("Brskalnik");
        }

        // ===== HTML =====

        private static string E(string besedilo)
        {
            return WebUtility.HtmlEncode(besedilo ?? "");
        }

        private static string StranObrazca(string zeton, string email, string napaka)
        {
            string vsebina =
                "<h1>" + E(Jezik.T("Prijava s telefonom")) + "</h1>" +
                "<p>" + E(Jezik.T("Vpiši e-mail in geslo. Prijavljen boš na računalniku, s katerega si skeniral kodo.")) + "</p>" +
                (napaka == null ? "" : "<div class='napaka'>" + E(napaka) + "</div>") +
                "<form method='post' action='/prijava'>" +
                "<input type='hidden' name='zeton' value='" + E(zeton) + "'>" +
                "<label>" + E(Jezik.T("E-mail")) + "</label>" +
                "<input type='email' name='email' value='" + E(email) + "' autocomplete='username' required>" +
                "<label>" + E(Jezik.T("Geslo")) + "</label>" +
                "<input type='password' name='geslo' autocomplete='current-password' required>" +
                "<label class='kljukica'><input type='checkbox' name='zapomni' value='1' checked> " +
                E(Jezik.T("Zapomni si ta telefon ({0} dni)", PrijavaSTelefonomServis.DniNaprave)) + "</label>" +
                "<button type='submit'>" + E(Jezik.T("Prijava")) + "</button>" +
                "</form>";
            return Stran(vsebina);
        }

        private static string StranPotrdi(string zeton, Uporabnik u)
        {
            string zacetnici = (u.Ime.Length > 0 ? u.Ime.Substring(0, 1) : "") + (u.Priimek.Length > 0 ? u.Priimek.Substring(0, 1) : "");
            string vsebina =
                "<div class='sredina'>" +
                "<div class='ikona ok'>" + E(zacetnici.ToUpper()) + "</div>" +
                "<h1>" + E(Jezik.T("Prijava kot {0}?", u.PolnoIme)) + "</h1>" +
                "<p>" + E(Jezik.T("Potrdi, da se želiš prijaviti na računalniku, s katerega si skeniral kodo.")) + "</p>" +
                "</div>" +
                "<form method='post' action='/potrdi'>" +
                "<input type='hidden' name='zeton' value='" + E(zeton) + "'>" +
                "<button type='submit'>" + E(Jezik.T("Potrdi prijavo")) + "</button>" +
                "</form>" +
                "<a class='gumb sekundarni' href='/prijava?zeton=" + E(zeton) + "&amp;drug=1'>" + E(Jezik.T("Prijava z drugim računom")) + "</a>" +
                "<form method='post' action='/odjava'><button type='submit' class='povezava'>" + E(Jezik.T("Pozabi ta telefon")) + "</button></form>";
            return Stran(vsebina);
        }

        private static string StranUspeha(string ime)
        {
            return StranSporocila(true, Jezik.T("Prijava uspešna"), Jezik.T("Živjo, {0}! Vrni se k računalniku – že si prijavljen.", ime));
        }

        public static string StranNapake(string sporocilo)
        {
            return StranSporocila(false, Jezik.T("Napaka"), sporocilo);
        }

        private static string StranSporocila(bool uspeh, string naslov, string opis)
        {
            string vsebina =
                "<div class='sredina'>" +
                "<div class='ikona " + (uspeh ? "ok'>&#10003;" : "ne'>&#10005;") + "</div>" +
                "<h1>" + E(naslov) + "</h1>" +
                "<p>" + E(opis) + "</p>" +
                "</div>";
            return Stran(vsebina);
        }

        // Skupni okvir strani: temno ozadje, kartica na sredini, zelen gumb (iste barve kot Tema v programu)
        private static string Stran(string vsebina)
        {
            return "<!DOCTYPE html><html lang='" + Jezik.Trenutni + "'><head><meta charset='utf-8'>" +
                "<meta name='viewport' content='width=device-width, initial-scale=1'>" +
                "<title>" + E(Nastavitve.Preberi("ime_fitnesa", "GymManager")) + "</title>" +
                "<style>" +
                "body{margin:0;background:#0B0F0E;color:#E8F0EC;font-family:-apple-system,'Segoe UI',Roboto,sans-serif;" +
                "display:flex;min-height:100vh;align-items:center;justify-content:center;padding:16px;box-sizing:border-box}" +
                ".kartica{background:#131A18;border:1px solid #26312D;border-radius:16px;padding:28px 22px;width:100%;max-width:380px;box-sizing:border-box}" +
                ".logo{color:#22C55E;font-weight:600;font-size:15px;margin-bottom:20px}" +
                "h1{font-size:23px;margin:0 0 8px}" +
                "p{color:#8A9A94;line-height:1.5;margin:0 0 18px}" +
                "label{display:block;font-size:14px;margin:14px 0 6px}" +
                "input[type=email],input[type=password]{width:100%;box-sizing:border-box;padding:13px;border-radius:10px;" +
                "border:1px solid #26312D;background:#1B2421;color:#E8F0EC;font-size:16px}" +
                ".kljukica{display:flex;gap:10px;align-items:center;margin:18px 0 10px;font-size:15px}" +
                ".kljukica input{width:20px;height:20px;accent-color:#22C55E}" +
                "button,.gumb{display:block;width:100%;box-sizing:border-box;padding:14px;border:0;border-radius:10px;background:#22C55E;" +
                "color:#0B0F0E;font-size:16px;font-weight:600;margin-top:10px;text-align:center;text-decoration:none;font-family:inherit}" +
                ".sekundarni{background:transparent;color:#E8F0EC;border:1px solid #26312D}" +
                ".povezava{background:transparent;color:#8A9A94;font-weight:400;font-size:14px}" +
                ".napaka{background:rgba(239,68,68,.12);color:#EF4444;padding:10px 12px;border-radius:10px;margin-bottom:6px}" +
                ".sredina{text-align:center}" +
                ".ikona{width:72px;height:72px;border-radius:50%;display:flex;align-items:center;justify-content:center;" +
                "font-size:30px;font-weight:600;margin:0 auto 16px}" +
                ".ok{background:rgba(34,197,94,.15);color:#22C55E}.ne{background:rgba(239,68,68,.15);color:#EF4444}" +
                "</style></head><body><div class='kartica'>" +
                "<div class='logo'>&#9679; " + E(Nastavitve.Preberi("ime_fitnesa", "GymManager")) + "</div>" +
                vsebina +
                "</div></body></html>";
        }
    }
}
