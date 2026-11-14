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

            // ===== Splošno (tabele, tema) =====
            { "Svetla tema", "Light theme" },
            { "Temna tema", "Dark theme" },
            { "V bazi ni vrst članarin.", "There are no membership types in the database." },
            { "Član", "Member" },
            { "Članarina", "Membership" },
            { "Velja do", "Valid until" },
            { "Status", "Status" },

            // ===== Začetna stran (faza 3) =====
            { "Domov", "Home" },
            { "O nas", "About us" },
            { "Ponudba", "Services" },
            { "Urnik", "Schedule" },
            { "Kontakt", "Contact" },
            { "Postani član", "Become a member" },
            { "Oglej si urnik", "View schedule" },
            { "O NAS", "ABOUT US" },
            { "Več kot samo fitnes", "More than just a gym" },
            { "KAJ PONUJAMO", "WHAT WE OFFER" },
            { "Vse za tvoj napredek na enem mestu", "Everything for your progress in one place" },
            { "CENIK", "PRICING" },
            { "Izberi svojo članarino", "Choose your membership" },
            { "URNIK", "SCHEDULE" },
            { "Vadbe ta teden", "Classes this week" },
            { "Ni vadb", "No classes" },
            { "Naslov", "Address" },
            { "Delovni čas", "Opening hours" },
            { "© 2026 GymManager. Vse pravice pridržane.", "© 2026 GymManager. All rights reserved." },
            { "Ponedeljek", "Monday" },
            { "Torek", "Tuesday" },
            { "Sreda", "Wednesday" },
            { "Četrtek", "Thursday" },
            { "Petek", "Friday" },
            { "Sobota", "Saturday" },
            { "Nedelja", "Sunday" },

            // ===== Registracija (faza 3) =====
            { "GymManager – nov član", "GymManager – new member" },
            { "Izbrana članarina", "Selected membership" },
            { "Nov član", "New member" },
            { "Že imam račun", "I already have an account" },
            { "Ime", "First name" },
            { "Priimek", "Last name" },
            { "Telefon", "Phone" },
            { "Datum rojstva", "Date of birth" },
            { "Višina (cm)", "Height (cm)" },
            { "Geslo (vsaj 6 znakov)", "Password (at least 6 characters)" },
            { "Ponovi geslo", "Repeat password" },
            { "Izberi sliko", "Choose photo" },
            { "Profilna slika (neobvezno)", "Profile photo (optional)" },
            { "Registriraj se", "Sign up" },
            { "Članarina bo aktivna, ko jo plačaš na recepciji.", "Your membership becomes active once you pay at the reception." },
            { "Že imaš račun?", "Already have an account?" },
            { "Prijavi se v svoj račun. Novo članarino ali podaljšanje uredi v profilu ali na recepciji.", "Sign in to your account. You can buy or extend a membership in your profile or at the reception." },
            { "Izpolnite vsa obvezna polja.", "Please fill in all required fields." },
            { "Vpišite veljaven e-mail naslov.", "Please enter a valid e-mail address." },
            { "Geslo mora imeti vsaj 6 znakov.", "The password must have at least 6 characters." },
            { "Gesli se ne ujemata.", "The passwords do not match." },
            { "Izberite članarino.", "Please choose a membership." },
            { "Uporabnik s tem e-mailom že obstaja. Prijavite se.", "A user with this e-mail already exists. Please sign in." },
            { "Registracija je uspela! Članarino plačaš na recepciji, nato bo aktivna.", "Registration successful! Pay for your membership at the reception and it will become active." },
            { "Napaka pri registraciji:", "Error during registration:" }
        };
    }
}
