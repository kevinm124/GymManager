using System.Drawing;

namespace GymManager.Pomocniki
{
    // Statusi so v bazi zapisani kratko (npr. "caka_placilo").
    // Tu jih pretvorimo v lepo besedilo za prikaz in jim določimo barvo.
    public static class StatusPomocnik
    {
        public static string ImeStatusa(string status)
        {
            switch (status)
            {
                case "aktivna": return Jezik.T("Aktivna");
                case "caka_placilo": return Jezik.T("Čaka na plačilo");
                case "zamrznjena": return Jezik.T("Zamrznjena");
                case "potekla": return Jezik.T("Potekla");
                case "preklicana": return Jezik.T("Preklicana");
                case null:
                case "": return Jezik.T("Brez članarine");
                default: return status;
            }
        }

        // Zelena = vse v redu, oranžna = čaka/zamrznjena, rdeča = potekla/preklicana
        public static Color BarvaStatusa(string status)
        {
            switch (status)
            {
                case "aktivna": return Tema.Poudarek;
                case "caka_placilo":
                case "zamrznjena": return Tema.Opozorilo;
                case "potekla":
                case "preklicana": return Tema.Napaka;
                default: return Tema.BesediloSekundarno;
            }
        }

        // Način plačila v bazi -> besedilo
        public static string ImeNacina(string nacin)
        {
            if (nacin == "gotovina") return Jezik.T("Gotovina");
            if (nacin == "kartica") return Jezik.T("Kartica");
            return nacin;
        }

        // Možnosti za izbiro statusa v filtrih: prikazano besedilo -> vrednost v bazi
        public static readonly string[] FiltriStatusov = { "Vsi statusi", "Aktivna", "Prihodnja", "Čaka na plačilo", "Zamrznjena", "Potekla", "Preklicana" };

        public static string StatusIzFiltra(string filter)
        {
            switch (filter)
            {
                case "Aktivna": return "aktivna";
                case "Prihodnja": return "prihodnja"; // ni pravi status v bazi, glej ClanarineBaza.PreberiClanarine
                case "Čaka na plačilo": return "caka_placilo";
                case "Zamrznjena": return "zamrznjena";
                case "Potekla": return "potekla";
                case "Preklicana": return "preklicana";
                default: return "";
            }
        }
    }
}
