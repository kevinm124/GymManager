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
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri ustvarjanju baze:") + "\n" + ex.Message);
                return;
            }

            // Tema in jezik se prebereta iz nastavitev (shranjeni sta v bazi)
            Tema.JeTemna = Nastavitve.Preberi("tema", "temna") == "temna";
            Jezik.Trenutni = Nastavitve.Preberi("jezik", "sl");

            // Faza 2: program se začne s prijavo.
            // V fazi 3 bo prvi zaslon ZacetniObrazec (landing page), prijava pa se odpre z gumbom.
            Application.Run(new PrijavaObrazec());
        }
    }
}
