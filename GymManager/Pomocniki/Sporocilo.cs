using System.Windows.Forms;

namespace GymManager.Pomocniki
{
    // Kratka pomožna sporočila, da ne pišemo vsakič celega MessageBox.Show(...).
    // Vsa besedila gredo skozi Jezik.T, da so prevedena.
    public static class Sporocilo
    {
        public static void Info(string besedilo)
        {
            MessageBox.Show(besedilo, Jezik.T("Obvestilo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Opozorilo(string besedilo)
        {
            MessageBox.Show(besedilo, Jezik.T("Opozorilo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Napaka(string besedilo)
        {
            MessageBox.Show(besedilo, Jezik.T("Napaka"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Vrne true, če uporabnik klikne "Da"
        public static bool Vprasaj(string besedilo)
        {
            return MessageBox.Show(besedilo, Jezik.T("Potrditev"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
