using System.Drawing;
using System.Windows.Forms;
using GymManager.Kontrole;

namespace GymManager.Pomocniki
{
    // Barve in pisave celotne aplikacije so na enem mestu.
    // Metoda Uporabi() gre čez vse kontrole na obrazcu in jim nastavi barve glede na vrsto kontrole.
    //
    // Labelam lahko v Designerju nastaviš lastnost Tag, da dobijo poseben slog:
    //   Tag = "naslov"      -> velika pisava (naslov strani)
    //   Tag = "podnaslov"   -> srednje velika pisava
    //   Tag = "sekundarno"  -> sivo besedilo (opisi, pomožna besedila)
    //   Tag = "poudarek"    -> zeleno besedilo
    //   Tag = "opozorilo"   -> oranžno besedilo
    // Panelu lahko nastaviš Tag = "povrsina", da dobi barvo površine (npr. stranski meni).
    public static class Tema
    {
        // true = temna tema (privzeta), false = svetla tema
        public static bool JeTemna = true;

        // ===== Barve =====
        public static Color Ozadje => JeTemna ? Barva("#0B0F0E") : Barva("#F5F7F6");
        public static Color Povrsina => JeTemna ? Barva("#131A18") : Barva("#FFFFFF");
        public static Color Povrsina2 => JeTemna ? Barva("#1B2421") : Barva("#EEF2F0");
        public static Color Robovi => JeTemna ? Barva("#26312D") : Barva("#DDE4E1");
        public static Color Besedilo => JeTemna ? Barva("#E8F0EC") : Barva("#0F1A16");
        public static Color BesediloSekundarno => JeTemna ? Barva("#8A9A94") : Barva("#5B6B65");
        public static Color Poudarek => JeTemna ? Barva("#22C55E") : Barva("#16A34A");
        public static Color PoudarekHover => JeTemna ? Barva("#4ADE80") : Barva("#15803D");
        public static Color Opozorilo => JeTemna ? Barva("#F59E0B") : Barva("#D97706");
        public static Color Napaka => JeTemna ? Barva("#EF4444") : Barva("#DC2626");

        // Besedilo na zelenem gumbu je vedno temno (dober kontrast)
        public static Color BesediloNaPoudarku => Barva("#0B0F0E");

        // ===== Pisave =====
        public static readonly Font Pisava = new Font("Segoe UI", 10f);
        public static readonly Font PisavaKrepka = new Font("Segoe UI Semibold", 10f);
        public static readonly Font PisavaPodnaslov = new Font("Segoe UI Semibold", 14f);
        public static readonly Font PisavaNaslov = new Font("Segoe UI Semibold", 22f);

        // Pretvori zapis "#22C55E" v barvo
        public static Color Barva(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        // Nastavi barve kontroli in vsem kontrolam v njej (rekurzivno)
        public static void Uporabi(Control kontrola)
        {
            if (kontrola is Form obrazec)
            {
                obrazec.BackColor = Ozadje;
                obrazec.ForeColor = Besedilo;
                obrazec.Font = Pisava;
            }
            else if (kontrola is UserControl uc)
            {
                uc.BackColor = Ozadje;
                uc.ForeColor = Besedilo;
            }
            else if (kontrola is ZaobljenPanel kartica)
            {
                // Kartica sama nariše zaobljen rob, otroci pa podedujejo barvo površine
                kartica.BackColor = Povrsina;
                kartica.Invalidate();
            }
            else if (kontrola is ZeleniGumb zeleniGumb)
            {
                zeleniGumb.Invalidate();
            }
            else if (kontrola is Button gumb)
            {
                // Navaden gumb dobi slog "sekundarnega" gumba
                gumb.FlatStyle = FlatStyle.Flat;
                gumb.BackColor = Povrsina2;
                gumb.ForeColor = Besedilo;
                gumb.FlatAppearance.BorderColor = Robovi;
                gumb.FlatAppearance.MouseOverBackColor = Robovi;
                gumb.Cursor = Cursors.Hand;
            }
            else if (kontrola is TextBox vnos)
            {
                vnos.BackColor = Povrsina2;
                vnos.ForeColor = Besedilo;
                vnos.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (kontrola is ComboBox izbira)
            {
                izbira.FlatStyle = FlatStyle.Flat;
                izbira.BackColor = Povrsina2;
                izbira.ForeColor = Besedilo;
            }
            else if (kontrola is NumericUpDown stevilo)
            {
                stevilo.BackColor = Povrsina2;
                stevilo.ForeColor = Besedilo;
                stevilo.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (kontrola is DataGridView tabela)
            {
                UporabiNaTabeli(tabela);
            }
            else if (kontrola is Label napis)
            {
                UporabiNaNapisu(napis);
            }
            else if (kontrola is Panel panel && (panel.Tag as string) == "povrsina")
            {
                panel.BackColor = Povrsina;
            }
            else if (kontrola is CheckBox || kontrola is RadioButton)
            {
                kontrola.ForeColor = Besedilo;
            }

            // Kopija seznama, ker UporabiNaNapisu spreminja vrstni red kontrol (SendToBack)
            Control[] otroci = new Control[kontrola.Controls.Count];
            kontrola.Controls.CopyTo(otroci, 0);
            foreach (Control otrok in otroci)
            {
                Uporabi(otrok);
            }
        }

        private static void UporabiNaNapisu(Label napis)
        {
            string slog = napis.Tag as string;

            // Oznaka nad vnosnim poljem je lahko za nekaj pikslov višja od prostora nad njim.
            // Če je v ospredju, prekrije zgornji rob polja, zato jo damo v ozadje.
            // (Samo nezasidrane oznake: pri zasidranih bi to spremenilo postavitev.)
            if (napis.Dock == DockStyle.None)
                napis.SendToBack();

            if (slog == "naslov")
            {
                napis.Font = PisavaNaslov;
                napis.ForeColor = Besedilo;
            }
            else if (slog == "podnaslov")
            {
                napis.Font = PisavaPodnaslov;
                napis.ForeColor = Besedilo;
            }
            else if (slog == "sekundarno")
            {
                napis.ForeColor = BesediloSekundarno;
            }
            else if (slog == "poudarek")
            {
                napis.ForeColor = Poudarek;
            }
            else if (slog == "opozorilo")
            {
                napis.ForeColor = Opozorilo;
            }
            else
            {
                napis.ForeColor = Besedilo;
            }
        }

        // Tabela: temne vrstice, samo vodoravne črte, zelena izbrana vrstica, višje vrstice
        public static void UporabiNaTabeli(DataGridView tabela)
        {
            tabela.BackgroundColor = Povrsina;
            tabela.BorderStyle = BorderStyle.None;
            tabela.GridColor = Robovi;
            tabela.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabela.RowHeadersVisible = false;
            tabela.EnableHeadersVisualStyles = false; // brez tega Windows ignorira barve glave
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.AllowUserToResizeRows = false;
            tabela.RowTemplate.Height = 38;

            tabela.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabela.ColumnHeadersHeight = 42;
            tabela.ColumnHeadersDefaultCellStyle.BackColor = Povrsina2;
            tabela.ColumnHeadersDefaultCellStyle.ForeColor = BesediloSekundarno;
            tabela.ColumnHeadersDefaultCellStyle.SelectionBackColor = Povrsina2;
            tabela.ColumnHeadersDefaultCellStyle.Font = PisavaKrepka;
            tabela.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            tabela.DefaultCellStyle.BackColor = Povrsina;
            tabela.DefaultCellStyle.ForeColor = Besedilo;
            tabela.DefaultCellStyle.SelectionBackColor = Poudarek;
            tabela.DefaultCellStyle.SelectionForeColor = BesediloNaPoudarku;
            tabela.DefaultCellStyle.Font = Pisava;
            tabela.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // Že obstoječe vrstice dobijo novo višino
            foreach (DataGridViewRow vrstica in tabela.Rows)
                vrstica.Height = 38;
        }
    }
}
