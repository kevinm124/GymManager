using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace GymManager.Pomocniki
{
    // Zelo preprost spletni strežnik za prijavo s telefonom.
    //
    // Uporabljamo TcpListener (ne HttpListener), ker HttpListener v Windows potrebuje
    // administratorske pravice ali ukaz "netsh http add urlacl" na vsakem računalniku.
    // TcpListener ne potrebuje ničesar – ob prvem zagonu Windows samo vpraša, ali dovoli dostop (požarni zid).
    //
    // Strežnik zna le osnove HTTP: prebere zahtevo (vrstico, glave, telo obrazca),
    // MobilneStrani pripravijo HTML, strežnik ga pošlje nazaj.
    public static class SpletniStreznik
    {
        public const int PrvaVrata = 5000;

        private static TcpListener poslusalec;
        private static IPAddress naslovPoslusanja = IPAddress.Any;   // vsi omrežni vmesniki

        public static int Vrata { get; private set; }
        public static bool Tece => poslusalec != null;

        // Zažene strežnik (če še ne teče). Če so vrata 5000 zasedena, poskusi 5001, 5002 ... do 5010.
        public static void Zazeni()
        {
            if (Tece)
                return;

            for (int vrata = PrvaVrata; vrata <= PrvaVrata + 10; vrata++)
            {
                try
                {
                    TcpListener p = new TcpListener(naslovPoslusanja, vrata);
                    p.Start();
                    poslusalec = p;
                    Vrata = vrata;
                    break;
                }
                catch (SocketException)
                {
                    // vrata so zasedena, poskusimo naslednja
                }
            }

            if (poslusalec == null)
                throw new Exception(Jezik.T("Strežnika ni bilo mogoče zagnati (vrata 5000–5010 so zasedena)."));

            Thread nit = new Thread(Poslusaj);
            nit.IsBackground = true;   // se samodejno konča, ko se zapre program
            nit.Start(poslusalec);
        }

        public static void Ustavi()
        {
            if (poslusalec == null)
                return;

            poslusalec.Stop();
            poslusalec = null;
        }

        // Teče v ozadju: čaka na telefone in vsakega obdela v svoji niti
        private static void Poslusaj(object parameter)
        {
            TcpListener p = (TcpListener)parameter;
            while (true)
            {
                TcpClient odjemalec;
                try
                {
                    odjemalec = p.AcceptTcpClient();
                }
                catch (Exception)
                {
                    return;   // strežnik je bil ustavljen
                }

                ThreadPool.QueueUserWorkItem(_ => ObdelajOdjemalca(odjemalec));
            }
        }

        private static void ObdelajOdjemalca(TcpClient odjemalec)
        {
            try
            {
                using (odjemalec)
                using (NetworkStream tok = odjemalec.GetStream())
                {
                    tok.ReadTimeout = 5000;
                    Zahteva zahteva = PreberiZahtevo(tok);
                    if (zahteva == null)
                        return;

                    zahteva.Ip = ((IPEndPoint)odjemalec.Client.RemoteEndPoint).Address.ToString();

                    Odgovor odgovor;
                    try
                    {
                        odgovor = MobilneStrani.Obdelaj(zahteva);
                    }
                    catch (Exception ex)
                    {
                        odgovor = new Odgovor { Status = "500 Internal Server Error", Html = MobilneStrani.StranNapake(ex.Message) };
                    }

                    PosljiOdgovor(tok, odgovor);
                }
            }
            catch (Exception)
            {
                // telefon je prekinil povezavo ali ni nič poslal – ne sme zrušiti programa
            }
        }

        // Prebere npr.:
        //   POST /prijava HTTP/1.1
        //   Cookie: gm_naprava=abc...
        //   Content-Length: 52
        //
        //   zeton=...&email=ana%40gym.si&geslo=...
        private static Zahteva PreberiZahtevo(NetworkStream tok)
        {
            StreamReader bralec = new StreamReader(tok, Encoding.UTF8);

            string prvaVrstica = bralec.ReadLine();
            if (string.IsNullOrEmpty(prvaVrstica))
                return null;

            string[] deli = prvaVrstica.Split(' ');
            if (deli.Length < 2)
                return null;

            Zahteva zahteva = new Zahteva();
            zahteva.Metoda = deli[0].ToUpper();

            // Pot in parametri v naslovu (?zeton=...)
            string naslov = deli[1];
            int vprasaj = naslov.IndexOf('?');
            zahteva.Pot = vprasaj < 0 ? naslov : naslov.Substring(0, vprasaj);
            if (vprasaj >= 0)
                PreberiParametre(naslov.Substring(vprasaj + 1), zahteva.Parametri);

            // Glave do prazne vrstice
            int dolzinaTelesa = 0;
            string vrstica;
            while (!string.IsNullOrEmpty(vrstica = bralec.ReadLine()))
            {
                int dvopicje = vrstica.IndexOf(':');
                if (dvopicje < 0)
                    continue;

                string ime = vrstica.Substring(0, dvopicje).Trim().ToLower();
                string vrednost = vrstica.Substring(dvopicje + 1).Trim();

                if (ime == "content-length")
                    int.TryParse(vrednost, out dolzinaTelesa);
                else if (ime == "user-agent")
                    zahteva.Brskalnik = vrednost;
                else if (ime == "cookie")
                    PreberiPiskotke(vrednost, zahteva.Piskotki);
            }

            // Telo obrazca (POST). Obrazec je kodiran z %xx, zato so vsi znaki ASCII.
            if (dolzinaTelesa > 0 && dolzinaTelesa < 10000)
            {
                char[] telo = new char[dolzinaTelesa];
                int prebrano = 0;
                while (prebrano < dolzinaTelesa)
                {
                    int n = bralec.Read(telo, prebrano, dolzinaTelesa - prebrano);
                    if (n <= 0)
                        break;
                    prebrano += n;
                }
                PreberiParametre(new string(telo, 0, prebrano), zahteva.Parametri);
            }

            return zahteva;
        }

        // "a=1&b=ana%40gym.si" -> { a: "1", b: "ana@gym.si" }
        private static void PreberiParametre(string besedilo, Dictionary<string, string> parametri)
        {
            foreach (string par in besedilo.Split('&'))
            {
                int enacaj = par.IndexOf('=');
                if (enacaj <= 0)
                    continue;
                parametri[WebUtility.UrlDecode(par.Substring(0, enacaj))] = WebUtility.UrlDecode(par.Substring(enacaj + 1));
            }
        }

        // "gm_naprava=abc; drugo=x" -> { gm_naprava: "abc", drugo: "x" }
        private static void PreberiPiskotke(string besedilo, Dictionary<string, string> piskotki)
        {
            foreach (string par in besedilo.Split(';'))
            {
                int enacaj = par.IndexOf('=');
                if (enacaj <= 0)
                    continue;
                piskotki[par.Substring(0, enacaj).Trim()] = par.Substring(enacaj + 1).Trim();
            }
        }

        private static void PosljiOdgovor(NetworkStream tok, Odgovor odgovor)
        {
            byte[] telo = Encoding.UTF8.GetBytes(odgovor.Html ?? "");

            StringBuilder glava = new StringBuilder();
            glava.Append("HTTP/1.1 " + odgovor.Status + "\r\n");
            glava.Append("Content-Type: text/html; charset=utf-8\r\n");
            glava.Append("Content-Length: " + telo.Length + "\r\n");
            glava.Append("Cache-Control: no-store\r\n");
            glava.Append("Connection: close\r\n");
            if (odgovor.Piskotek != null)
                glava.Append("Set-Cookie: " + odgovor.Piskotek + "\r\n");
            glava.Append("\r\n");

            byte[] glavaBajti = Encoding.ASCII.GetBytes(glava.ToString());
            tok.Write(glavaBajti, 0, glavaBajti.Length);
            tok.Write(telo, 0, telo.Length);
        }
    }

    // Kar je telefon poslal
    public class Zahteva
    {
        public string Metoda;
        public string Pot;
        public string Ip;
        public string Brskalnik = "";
        public Dictionary<string, string> Parametri = new Dictionary<string, string>();
        public Dictionary<string, string> Piskotki = new Dictionary<string, string>();

        // Vrne parameter ali prazen niz, če ga ni
        public string Parameter(string ime)
        {
            string vrednost;
            return Parametri.TryGetValue(ime, out vrednost) ? vrednost : "";
        }

        public string Piskotek(string ime)
        {
            string vrednost;
            return Piskotki.TryGetValue(ime, out vrednost) ? vrednost : "";
        }
    }

    // Kar pošljemo nazaj telefonu
    public class Odgovor
    {
        public string Status = "200 OK";
        public string Html;
        public string Piskotek;   // vrednost glave Set-Cookie ali null
    }
}
