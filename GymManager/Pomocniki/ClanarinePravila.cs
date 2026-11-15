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
    }
}
