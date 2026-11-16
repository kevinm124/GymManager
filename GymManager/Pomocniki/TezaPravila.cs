using System;

namespace GymManager.Pomocniki
{
    // Pravila za dnevnik teže: preverjanje vnosa in indeks telesne mase (ITM, angl. BMI)
    public static class TezaPravila
    {
        public const double NajmanjsaTeza = 30;
        public const double NajvecjaTeza = 300;

        // TODO (Kevin) 1: Preveri vnos teže. Vrni besedilo napake ali null, če je vse v redu.
        //   Dve pravili:
        //     1. teža mora biti med NajmanjsaTeza in NajvecjaTeza (konstanti zgoraj)
        //        -> Jezik.T("Teža mora biti med {0} in {1} kg.", NajmanjsaTeza, NajvecjaTeza)
        //     2. datum ne sme biti v prihodnosti (primerjaj z DateTime.Today)
        //        -> Jezik.T("Datum ne sme biti v prihodnosti.")
        //
        //   Ogrodje:
        //       if (teza < ___ || teza > ___)
        //           return ...;
        //       if (datum.Date > ___)
        //           return ...;
        //       return null;
        //
        //   Preizkus: v "Moja teža" vpiši 10 kg -> opozorilo; izberi jutrišnji datum -> opozorilo.
        public static string PreveriVnos(double teza, DateTime datum)
        {
            return null;
        }

        // TODO (Kevin) 2: Indeks telesne mase.
        //   Formula: ITM = teža v kg / (višina v METRIH na kvadrat)
        //   Primer: 70 kg, 175 cm -> 70 / (1,75 * 1,75) = 22,9
        //
        //   a) IzracunajItm:
        //        - višina pride v CENTIMETRIH, zato jo najprej deli s 100.0 (s .0, da ni celoštevilsko deljenje!)
        //        - vrni rezultat, zaokrožen na 1 decimalko: Math.Round(___, 1)
        //   b) OpisItm (meje Svetovne zdravstvene organizacije):
        //        manj kot 18,5  -> "Podhranjenost"
        //        manj kot 25    -> "Normalna teža"
        //        manj kot 30    -> "Prekomerna teža"
        //        sicer          -> "Debelost"
        //      Vsako besedilo daj v Jezik.T("..."). Uporabi if / else if, od najmanjše meje navzgor.
        //
        //   Preizkus: v profilu vpiši višino 175 cm, v "Moja teža" 70 kg -> ITM 22,9 "Normalna teža".
        public static double IzracunajItm(double tezaKg, int visinaCm)
        {
            return 0;
        }

        public static string OpisItm(double itm)
        {
            return "";
        }
    }
}
