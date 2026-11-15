using System;
using System.Windows.Forms;

namespace GymManager.Pomocniki
{
    // Poslovna pravila za obdobje članarine.
    // Pravilo iz navodil: "Podaljšanje se doda na konec trenutne članarine (brez prekrivanja)."
    // Uporabljata ju prodaja članarine in potrditev plačila (ClanarineBaza).
    public static class ClanarinePravila
    {
        // Od katerega dne velja nova članarina?
        //   konecTrenutne = do kdaj velja člana trenutna članarina (null, če je nima).

        //   Primeri (danes = 15. 11. 2026):
        //     null          -> 15. 11. 2026
        //     10. 11. 2026  -> 15. 11. 2026   (že potekla)
        //     30. 11. 2026  ->  1. 12. 2026   (podaljšanje na konec, brez prekrivanja)

        public static DateTime IzracunajZacetek(DateTime? konecTrenutne)
        {

            
            if (konecTrenutne == null || konecTrenutne < DateTime.Today || !konecTrenutne.HasValue)
            {
                return DateTime.Today;
            }

            return konecTrenutne.Value.AddDays(1);
        }

        // Do katerega dne (vključno) velja članarina, ki se začne na datumOd in traja trajanjeDni?
        //   Pazi: zadnji dan ŠTEJE zraven! Dnevna članarina (1 dan) od 15. 11. velja DO 15. 11., ne do 16. 11.
        //   Primeri:
        //     od 15. 11. 2026, 1 dan    -> do 15. 11. 2026
        //     od 15. 11. 2026, 30 dni   -> do 14. 12. 2026
        //     od  1. 1. 2027, 365 dni   -> do 31. 12. 2027
        public static DateTime IzracunajKonec(DateTime datumOd, int trajanjeDni)
        {
            DateTime datumDo = datumOd;

            if (trajanjeDni <= 0)
            {
                Sporocilo.Napaka(Jezik.T("Trajanje članarine mora biti pozitivno število dni."));
                return datumOd;
            }
            else   
            {
                datumDo = datumOd.AddDays(trajanjeDni - 1);
            }

            return datumDo;
        }

        // ===== Pravila za podaljšanje in opomnike =====

        // Članarino je mogoče podaljšati šele v zadnjih 7 dneh pred iztekom
        public const int DniZaPodaljsanje = 7;

        // Član in receptor dobita opozorilo 3 dni pred iztekom
        public const int DniOpomnika = 3;

        // Od katerega dne naprej je mogoče podaljšati članarino, ki velja do "konec"
        public static DateTime PodaljsanjeMogoceOd(DateTime konec)
        {
            return konec.AddDays(-DniZaPodaljsanje);
        }

        // Koliko dni še velja članarina (0 = poteče danes)
        public static int PreostaliDnevi(DateTime konec)
        {
            return (konec.Date - DateTime.Today).Days;
        }

        // Ali je članarina tik pred iztekom (med 0 in 3 dni)?
        public static bool KmaluPotece(DateTime konec)
        {
            int dni = PreostaliDnevi(konec);
            return dni >= 0 && dni <= DniOpomnika;
        }

        // "Poteče danes" / "Poteče jutri" / "Poteče čez 3 dni"
        public static string BesediloIzteka(DateTime konec)
        {
            int dni = PreostaliDnevi(konec);
            if (dni == 0)
                return Jezik.T("Poteče danes");
            if (dni == 1)
                return Jezik.T("Poteče jutri");
            return Jezik.T("Poteče čez {0} dni", dni);
        }

        // Aktivna članarina, ki se še ni začela (kupljeno podaljšanje), je "prihodnja"
        public static bool JePrihodnja(string status, DateTime? datumOd)
        {
            return status == "aktivna" && datumOd.HasValue && datumOd.Value.Date > DateTime.Today;
        }
    }
}
