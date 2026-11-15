using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GymManager.Pomocniki
{
    // Preprost sistem za dva jezika (slovenščina / angleščina).
    //
    // Vsa besedila v programu pišemo v slovenščini in jih pošljemo skozi Jezik.T(...):
    //   lblNaslov.Text = Jezik.T("Shrani");
    // Če je izbrana angleščina, T() poišče prevod v slovarju (JezikSlovar.cs).
    // Če prevoda ni, vrne kar slovensko besedilo (program se zato nikoli ne "zlomi").
    public static class Jezik
    {
        public const string Slovenscina = "sl";
        public const string Anglescina = "en";

        // Trenutno izbran jezik ("sl" ali "en")
        public static string Trenutni = Slovenscina;

        // Sproži se, ko uporabnik zamenja jezik. Odprti obrazci se nanj prijavijo
        // in ponovno nastavijo svoja besedila.
        public static event EventHandler JezikSpremenjen;

        public static bool JeAnglescina => Trenutni == Anglescina;

        public static string T(string besedilo)
        {
            if (!JeAnglescina || string.IsNullOrEmpty(besedilo))
                return besedilo;

            string prevod;
            if (JezikSlovar.Besede.TryGetValue(besedilo, out prevod))
                return prevod;

            return besedilo;
        }

        // Besedilo z vrednostmi, npr. Jezik.T("Zasedenost: {0}/{1}", 8, 12)
        public static string T(string besedilo, params object[] vrednosti)
        {
            return string.Format(T(besedilo), vrednosti);
        }

        // Zamenja jezik, ga shrani in obvesti odprte obrazce
        public static void Nastavi(string jezik)
        {
            Trenutni = jezik;
            Nastavitve.Shrani("jezik", jezik);

            if (JezikSpremenjen != null)
                JezikSpremenjen(null, EventArgs.Empty);
        }

        // ===== Prevajanje besedil, ki so nastavljena v Designerju =====
        // Ob prvem klicu si zapomnimo slovensko (izvirno) besedilo vsake kontrole,
        // da lahko kasneje preklopimo nazaj iz angleščine v slovenščino.
        private static readonly Dictionary<Control, string> izvirnaBesedila = new Dictionary<Control, string>();
        private static readonly HashSet<ComboBox> prevedeniComboBoxi = new HashSet<ComboBox>();

        // Kliči na koncu konstruktorja obrazca (po InitializeComponent) in ob menjavi jezika.
        // POZOR: besedila, ki jih nastavi koda (npr. ime prijavljenega uporabnika),
        // mora obrazec po tem klicu nastaviti znova sam.
        public static void PrevediKontrole(Control kontrola)
        {
            bool imaBesedilo = kontrola is Form || kontrola is Label || kontrola is ButtonBase
                               || kontrola is GroupBox || kontrola is TabPage;

            if (imaBesedilo)
            {
                if (!izvirnaBesedila.ContainsKey(kontrola))
                {
                    izvirnaBesedila[kontrola] = kontrola.Text;
                    // Ko se kontrola zapre, jo odstranimo iz slovarja
                    kontrola.Disposed += (s, e) => izvirnaBesedila.Remove(kontrola);
                }

                kontrola.Text = T(izvirnaBesedila[kontrola]);
            }

            // ComboBox: vrednosti ostanejo slovenske (uporablja jih koda), prevede se samo prikaz.
            // Dogodek Format se pokliče za vsako vrstico, preden se izriše.
            if (kontrola is ComboBox izbira && !prevedeniComboBoxi.Contains(izbira))
            {
                prevedeniComboBoxi.Add(izbira);
                izbira.Disposed += (s, e) => prevedeniComboBoxi.Remove(izbira);
                izbira.FormattingEnabled = true;
                izbira.Format += (s, e) =>
                {
                    if (e.ListItem is string besedilo)
                        e.Value = T(besedilo);
                };
            }
            if (kontrola is ComboBox osvezi)
                osvezi.Invalidate();

            // Glave stolpcev v tabeli: izvirno besedilo shranimo v Tag stolpca
            if (kontrola is DataGridView tabela)
            {
                foreach (DataGridViewColumn stolpec in tabela.Columns)
                {
                    if (stolpec.Tag == null)
                        stolpec.Tag = stolpec.HeaderText;
                    stolpec.HeaderText = T((string)stolpec.Tag);
                }
            }

            foreach (Control otrok in kontrola.Controls)
            {
                PrevediKontrole(otrok);
            }
        }
    }
}
