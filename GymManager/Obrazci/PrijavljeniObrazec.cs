using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Receptor/admin: seznam prijavljenih na termin, prijava člana (npr. ko pokliče po telefonu)
    // in odjava. Uporablja ista pravila kot član (PrijavaNaVadbo).
    public partial class PrijavljeniObrazec : Form
    {
        private TerminVadbe termin;

        public PrijavljeniObrazec(TerminVadbe izbrani)
        {
            InitializeComponent();

            termin = izbrani;
            NaloziClane();

            Jezik.PrevediKontrole(this);
            Osvezi();
            Tema.Uporabi(this);
        }

        // V ComboBox naložimo vse aktivne člane; vpisovanje predlaga ujemanja (AutoComplete)
        private void NaloziClane()
        {
            List<ClanPregled> clani = ClaniBaza.PreberiClane("", ClaniBaza.FilterVsi);
            cmbClan.DisplayMember = "Prikaz";
            foreach (ClanPregled c in clani)
                cmbClan.Items.Add(c);
        }

        // Ponovno preberemo termin (zasedenost) in seznam prijavljenih
        private void Osvezi()
        {
            try
            {
                termin = VadbeBaza.PoisciTermin(termin.Id);

                lblVadba.Text = termin.Naziv;
                lblPodrobnosti.Text = Oblika.Datum(termin.Zacetek) + ", " + Oblika.Ura(termin.Zacetek) + " – " + Oblika.Ura(termin.Konec)
                    + "   ·   " + termin.Dvorana + "   ·   " + Jezik.T("Trener") + ": " + termin.Trener;
                lblZasedenost.Text = termin.Prijavljenih + "/" + termin.Kapaciteta;
                // Tag za Tema.Uporabi (ob odprtju), ForeColor za kasnejše osvežitve
                lblZasedenost.Tag = termin.JePoln ? "opozorilo" : "poudarek";
                lblZasedenost.ForeColor = termin.JePoln ? Tema.Opozorilo : Tema.Poudarek;

                dgvPrijavljeni.Rows.Clear();
                foreach (PrijavaVadbe p in VadbeBaza.PreberiPrijavljene(termin.Id))
                {
                    int indeks = dgvPrijavljeni.Rows.Add(p.ClanIme, p.ClanEmail,
                        Oblika.Datum(p.DatumPrijave) + " " + Oblika.Ura(p.DatumPrijave));
                    dgvPrijavljeni.Rows[indeks].Tag = p;
                }

                // Pri odpovedanem ali že začetem terminu prijav ni mogoče spreminjati
                bool mogoce = !termin.Odpovedan && termin.Zacetek > DateTime.Now;
                btnPrijaviClana.Enabled = mogoce;
                btnOdjaviClana.Enabled = mogoce;
                cmbClan.Enabled = mogoce;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Izbrani član: izbran s seznama ali vpisan (poiščemo ujemanje po besedilu)
        private ClanPregled IzbraniClan()
        {
            ClanPregled clan = cmbClan.SelectedItem as ClanPregled;
            if (clan != null)
                return clan;

            foreach (ClanPregled c in cmbClan.Items)
            {
                if (string.Equals(c.Prikaz, cmbClan.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;
        }

        private void btnPrijaviClana_Click(object sender, EventArgs e)
        {
            ClanPregled clan = IzbraniClan();
            if (clan == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Izberite člana s seznama."));
                cmbClan.Focus();
                return;
            }

            try
            {
                string napaka = PrijavaNaVadbo.PreveriPrijavo(termin, clan.Id);
                if (napaka != null)
                {
                    Sporocilo.Opozorilo(clan.PolnoIme + ": " + napaka);
                    return;
                }

                VadbeBaza.Prijavi(termin.Id, clan.Id);
                cmbClan.SelectedIndex = -1;
                cmbClan.Text = "";
                Osvezi();
            }
            catch (InvalidOperationException ex)
            {
                Sporocilo.Opozorilo(ex.Message);
                Osvezi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnOdjaviClana_Click(object sender, EventArgs e)
        {
            PrijavaVadbe p = dgvPrijavljeni.CurrentRow == null ? null : dgvPrijavljeni.CurrentRow.Tag as PrijavaVadbe;
            if (p == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite člana v tabeli."));
                return;
            }

            if (!Sporocilo.Vprasaj(Jezik.T("Ali res želite odjaviti člana {0} z vadbe?", p.ClanIme)))
                return;

            try
            {
                VadbeBaza.Odjavi(termin.Id, p.ClanId);
                Osvezi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
