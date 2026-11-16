using System;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Obrazci;
using GymManager.Pomocniki;

namespace GymManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Ob prvem zagonu se ustvari datoteka gymmanager.db z vsemi tabelami
                PovezavaBaze.InicializirajBazo();

                // Članarine, ki jim je potekel datum, označimo kot "potekla"
                ClanarineBaza.PosodobiPotekle();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri ustvarjanju baze:") + "\n" + ex.Message);
                return;
            }

            // Tema in jezik se prebereta iz nastavitev (shranjeni sta v bazi)
            Tema.JeTemna = Nastavitve.Preberi("tema", "temna") == "temna";
            Jezik.Trenutni = Nastavitve.Preberi("jezik", "sl");

            // Program se začne z začetnim zaslonom za goste (landing page).
            // Prijava in registracija se odpreta z gumbi na njem.
            Application.Run(new ZacetniObrazec());

            // Strežnik za prijavo s telefonom (če je bil zagnan) ustavimo ob zaprtju programa
            SpletniStreznik.Ustavi();
        }
    }
}
