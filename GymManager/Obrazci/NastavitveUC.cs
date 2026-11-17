using System;
using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Nastavitve (samo admin): podatki fitnesa, tema in jezik začetne strani,
    // besedila na začetni strani (slovensko in angleško) ter nalaganje demo podatkov.
    // Vse se shrani v tabelo "nastavitve" (ključ -> vrednost) prek razreda Nastavitve.
    public partial class NastavitveUC : UserControl
    {
        // Besedila začetne strani: ključ v bazi in ime v spustnem seznamu (isti vrstni red)
        private static readonly string[] KljuciBesedil =
        {
            "slogan", "uvod_nadnaslov", "uvod_opis", "o_nas_besedilo", "delovni_cas",
            "stat1_stevilka", "stat1_opis", "stat2_stevilka", "stat2_opis", "stat3_stevilka", "stat3_opis",
            "ponudba1_naslov", "ponudba1_opis", "ponudba2_naslov", "ponudba2_opis",
            "ponudba3_naslov", "ponudba3_opis", "ponudba4_naslov", "ponudba4_opis"
        };

        private static readonly string[] NaziviBesedil =
        {
            "Slogan", "Uvod – nadnaslov", "Uvod – opis", "O nas", "Delovni čas",
            "Številka 1", "Številka 1 – opis", "Številka 2", "Številka 2 – opis", "Številka 3", "Številka 3 – opis",
            "Ponudba 1 – naslov", "Ponudba 1 – opis", "Ponudba 2 – naslov", "Ponudba 2 – opis",
            "Ponudba 3 – naslov", "Ponudba 3 – opis", "Ponudba 4 – naslov", "Ponudba 4 – opis"
        };

        public NastavitveUC()
        {
            InitializeComponent();

            cmbBesedilo.Items.AddRange(NaziviBesedil);
            Jezik.PrevediKontrole(this);

            txtIme.Text = Nastavitve.Preberi("ime_fitnesa", "");
            txtNaslov.Text = Nastavitve.Preberi("naslov", "");
            txtTelefon.Text = Nastavitve.Preberi("telefon", "");
            txtEmail.Text = Nastavitve.Preberi("email", "");

            rbTemna.Checked = Tema.JeTemna;
            rbSvetla.Checked = !Tema.JeTemna;
            cmbJezik.SelectedIndex = Nastavitve.Preberi("jezik", "sl") == "en" ? 1 : 0;

            cmbBesedilo.SelectedIndex = 0;
            PrikaziStanjeDemo();
        }

        // ===== Podatki fitnesa =====

        // TODO (Kevin): Preden shraniš, preveri vnos (enako kot pri registraciji člana):
        //   1. ime fitnesa ne sme biti prazno
        //        if (string.IsNullOrWhiteSpace(txtIme.Text)) { Sporocilo.Opozorilo(Jezik.T("Vpiši ime fitnesa.")); return; }
        //   2. e-mail mora vsebovati znak @
        //        -> Jezik.T("Vpiši veljaven e-mail.")
        //   Oba if-a dodaj NAD vrstico "try". Za 2. uporabi txtEmail.Text.Contains("___").
        //
        //   Preizkus: izbriši ime in klikni Shrani -> opozorilo; v e-mail vpiši "abc" -> opozorilo.
        private void btnShraniPodatke_Click(object sender, EventArgs e)
        {
            try
            {
                Nastavitve.Shrani("ime_fitnesa", txtIme.Text.Trim());
                Nastavitve.Shrani("naslov", txtNaslov.Text.Trim());
                Nastavitve.Shrani("telefon", txtTelefon.Text.Trim());
                Nastavitve.Shrani("email", txtEmail.Text.Trim());
                Sporocilo.Info(Jezik.T("Podatki so shranjeni."));
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        // ===== Tema in jezik =====

        // Tema se nastavi ob zagonu programa (Program.cs), zato po spremembi program zaženemo znova
        private void btnShraniVidez_Click(object sender, EventArgs e)
        {
            bool novaTemna = rbTemna.Checked;
            Nastavitve.Shrani("tema", novaTemna ? "temna" : "svetla");
            Nastavitve.Shrani("jezik", cmbJezik.SelectedIndex == 1 ? "en" : "sl");

            if (novaTemna == Tema.JeTemna)
            {
                Sporocilo.Info(Jezik.T("Nastavitve so shranjene."));
                return;
            }

            if (Sporocilo.Vprasaj(Jezik.T("Nova tema se uporabi ob ponovnem zagonu. Zaženem program znova?")))
                Application.Restart();
        }

        // ===== Besedila na začetni strani =====

        private void cmbBesedilo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBesedilo.SelectedIndex < 0)
                return;

            string kljuc = KljuciBesedil[cmbBesedilo.SelectedIndex];
            txtSlovensko.Text = Nastavitve.Preberi(kljuc, "");
            txtAnglesko.Text = Nastavitve.Preberi(kljuc + "_en", "");
        }

        private void btnShraniBesedilo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSlovensko.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Slovensko besedilo ne sme biti prazno."));
                return;
            }

            string kljuc = KljuciBesedil[cmbBesedilo.SelectedIndex];
            Nastavitve.Shrani(kljuc, txtSlovensko.Text.Trim());
            // Prazno angleško besedilo pomeni: v angleščini pokaži slovensko (glej Nastavitve.PreberiBesedilo)
            Nastavitve.Shrani(kljuc + "_en", txtAnglesko.Text.Trim());
            Sporocilo.Info(Jezik.T("Besedilo je shranjeno. Vidiš ga na začetni strani po odjavi."));
        }

        // ===== Demo podatki =====

        private void PrikaziStanjeDemo()
        {
            bool nalozeni = DemoPodatki.SoZeNalozeni();
            btnDemo.Enabled = !nalozeni;
            lblDemoStanje.Text = nalozeni ? Jezik.T("Demo podatki so že naloženi.") : "";
        }

        private void btnDemo_Click(object sender, EventArgs e)
        {
            if (!Sporocilo.Vprasaj(Jezik.T("V bazo bodo dodani demo člani, članarine, plačila, obiski in vadbe. Nadaljujem?")))
                return;

            Cursor = Cursors.WaitCursor;
            try
            {
                string povzetek = DemoPodatki.Nalozi();
                Sporocilo.Info(povzetek);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
                PrikaziStanjeDemo();
            }
        }
    }
}
