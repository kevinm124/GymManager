using System;

namespace GymManager.Pomocniki
{
    // Pravila za dnevnik teže: preverjanje vnosa in indeks telesne mase (ITM, angl. BMI)
    public static class TezaPravila
    {
        public const double NajmanjsaTeza = 30;
        public const double NajvecjaTeza = 300;


        public static string PreveriVnos(double teza, DateTime datum)
        {
            if (teza < NajmanjsaTeza || teza > NajvecjaTeza)
                return Jezik.T("Teža mora biti med {0} in {1} kg.", NajmanjsaTeza, NajvecjaTeza);

            if (datum.Date > DateTime.Today)
                return Jezik.T("Datum ne sme biti v prihodnosti.");

            return null;
        }

 
        public static double IzracunajItm(double tezaKg, int visinaCm)
        {

            double ITM = tezaKg / Math.Pow(visinaCm / 100.0, 2);

            return Math.Round(ITM, 1);
        }

        public static string OpisItm(double itm)
        {
            if (itm < 18.5)
                return Jezik.T("Podhranjenost");
            else if (itm < 25)
                return Jezik.T("Normalna teža");
            else if (itm < 30)
                return Jezik.T("Prekomerna teža");
            else
                return Jezik.T("Debelost");
        }
    }
}
