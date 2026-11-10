using System.Collections.Generic;

namespace GymManager.Pomocniki
{
    // Slovar prevodov: slovensko besedilo -> angleško besedilo.
    // Ko dodaš novo besedilo v program, ga dodaj tudi sem.
    // {0}, {1} ... so mesta za vrednosti, npr. "Zasedenost: {0}/{1}".
    public static class JezikSlovar
    {
        public static readonly Dictionary<string, string> Besede = new Dictionary<string, string>
        {
            // ===== Splošno =====
            { "Shrani", "Save" },
            { "Prekliči", "Cancel" },
            { "Uredi", "Edit" },
            { "Izbriši", "Delete" },
            { "Dodaj", "Add" },
            { "Išči", "Search" },
            { "Zapri", "Close" },
            { "Da", "Yes" },
            { "Ne", "No" },
            { "Obvestilo", "Information" },
            { "Opozorilo", "Warning" },
            { "Napaka", "Error" },
            { "Potrditev", "Confirmation" },
            { "Napaka pri ustvarjanju baze:", "Error while creating the database:" },
            { "Napaka pri branju iz baze:", "Error while reading from the database:" },
            { "Napaka pri shranjevanju nastavitve:", "Error while saving the setting:" },

            // ===== Članarine =====
            { "Dnevna", "Daily" },
            { "Mesečna", "Monthly" },
            { "Letna", "Yearly" },
            { "Enkraten obisk fitnesa", "Single gym visit" },
            { "Neomejen obisk za 30 dni", "Unlimited access for 30 days" },
            { "Neomejen obisk za celo leto", "Unlimited access for a whole year" },
            { "Izberi", "Choose" },
            { "Priporočeno", "Recommended" },
            { "{0} dni", "{0} days" },
            { "1 dan", "1 day" },

            // ===== Statusi =====
            { "Aktivna", "Active" },
            { "Čaka na plačilo", "Awaiting payment" },
            { "Zamrznjena", "Frozen" },
            { "Potekla", "Expired" },
            { "Preklicana", "Cancelled" },

            // ===== Prijava (faza 2) =====
            { "GymManager – prijava", "GymManager – sign in" },
            { "Prijava", "Sign in" },
            { "Prijavi se v svoj račun", "Sign in to your account" },
            { "E-mail", "E-mail" },
            { "Geslo", "Password" },
            { "Vpišite e-mail in geslo.", "Enter your e-mail and password." },
            { "Napačen e-mail ali geslo.", "Wrong e-mail or password." },
            { "Odjava", "Sign out" },
            { "Ali se res želite odjaviti?", "Do you really want to sign out?" },
            { "Nimate pravic za ta razdelek.", "You do not have permission for this section." },

            // ===== Vloge =====
            { "Administrator", "Administrator" },
            { "Receptor", "Receptionist" },

            // ===== Glavni obrazec: razdelki =====
            { "Nadzorna plošča", "Dashboard" },
            { "Člani", "Members" },
            { "Članarine", "Memberships" },
            { "Čakajoča plačila", "Pending payments" },
            { "Evidenca obiskov", "Check-in" },
            { "Urnik vadb", "Class schedule" },
            { "Zaposleni", "Staff" },
            { "Cenik", "Price list" },
            { "Vrste vadb", "Class types" },
            { "Statistika", "Statistics" },
            { "Nastavitve", "Settings" },
            { "Moj profil", "My profile" },
            { "Moja članarina", "My membership" },
            { "Vadbe", "Classes" },
            { "Moja teža", "My weight" },
            { "Slike napredka", "Progress photos" },
            { "Obiski", "Visits" },
            { "Naslov strani", "Page title" },
            { "Ta razdelek bomo naredili v fazi {0}.", "This section will be built in phase {0}." },
            { "Prijavljeni ste kot: {0}", "Signed in as: {0}" },

            // ===== Preizkusni obrazec (faza 1) =====
            { "GymManager – preizkus teme", "GymManager – theme test" },
            { "Preizkus teme in kontrol", "Theme and controls test" },
            { "Faza 1: barve, pisave, kartice, gumbi, tabela in preklop jezika.", "Phase 1: colours, fonts, cards, buttons, table and language switch." },
            { "Svetla tema", "Light theme" },
            { "Temna tema", "Dark theme" },
            { "Cenik članarin (iz baze)", "Membership prices (from database)" },
            { "V bazi ni vrst članarin.", "There are no membership types in the database." },
            { "Vnosna polja in gumbi", "Inputs and buttons" },
            { "Ime in priimek", "Full name" },
            { "Primarni gumb", "Primary button" },
            { "Sekundarni gumb", "Secondary button" },
            { "Onemogočen", "Disabled" },
            { "Tabela", "Table" },
            { "Član", "Member" },
            { "Članarina", "Membership" },
            { "Velja do", "Valid until" },
            { "Status", "Status" },
            { "Izbrali ste: {0}", "You selected: {0}" },
            { "Primarni gumb deluje.", "The primary button works." }
        };
    }
}
