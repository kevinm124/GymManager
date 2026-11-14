using System;
using System.Globalization;

namespace GymManager.Pomocniki
{
    // Enoten izpis cen in datumov po celem programu (slovenski zapis: 45,00 €, 14. 11. 2026)
    // ter enoten zapis datumov v bazo (SQLite nima posebnega tipa za datum, zato je besedilo).
    public static class Oblika
    {
        private static readonly CultureInfo slovenska = new CultureInfo("sl-SI");

        // Zapis datuma v bazi: "2026-11-14 18:30:00". Tak zapis se pravilno uredi tudi kot besedilo.
        public const string DatumVBazi = "yyyy-MM-dd HH:mm:ss";

        public static string Cena(double znesek)
        {
            return znesek.ToString("N2", slovenska) + " €";
        }

        public static string Datum(DateTime datum)
        {
            return datum.ToString("d. M. yyyy", slovenska);
        }

        public static string Ura(DateTime cas)
        {
            return cas.ToString("HH:mm");
        }

        public static string ZaBazo(DateTime datum)
        {
            return datum.ToString(DatumVBazi, CultureInfo.InvariantCulture);
        }

        public static DateTime IzBaze(string besedilo)
        {
            return DateTime.Parse(besedilo, CultureInfo.InvariantCulture);
        }
    }
}
