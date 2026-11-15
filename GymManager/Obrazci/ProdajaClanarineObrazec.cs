using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Receptor proda članu novo članarino ali podaljša obstoječo.
    // Obdobje se izračuna po pravilu "podaljšanje se doda na konec trenutne članarine"
    // (ClanarinePravila) in se sproti prikaže, ko izbereš vrsto.
    public partial class ProdajaClanarineObrazec : Form
    {
        private readonly Uporabnik clan;
        private readonly DateTime? konecTrenutne;

        public ProdajaClanarineObrazec(int clanId)
        {
            InitializeComponent();

            clan = UporabnikiBaza.PoisciPoId(clanId);
            konecTrenutne = ClanarineBaza.KonecVeljavneClanarine(clanId);

            // Vrste članarin; privzeto izberemo priporočeno
            List<VrstaClanarine> vrste = ClanarineBaza.PreberiAktivneVrste();
            foreach (VrstaClanarine vrsta in vrste)
            {
                cmbVrsta.Items.Add(vrsta);
                if (vrsta.Priporocena)
                    cmbVrsta.SelectedItem = vrsta;
            }
            if (cmbVrsta.SelectedIndex < 0 && cmbVrsta.Items.Count > 0)
                cmbVrsta.SelectedIndex = 0;
            cmbNacin.SelectedIndex = 0;

            Jezik.PrevediKontrole(this);
            PrikaziClana();
            PrikaziPovzetek();
            Tema.Uporabi(this);

            // Barva vrstice s trenutno članarino (po Tema.Uporabi, ki bi jo sicer prepisala)
            lblTrenutna.ForeColor = konecTrenutne.HasValue && konecTrenutne.Value >= DateTime.Today
                ? Tema.Poudarek : Tema.BesediloSekundarno;
        }

        // Preveri pravila prodaje, preden okno sploh odpremo.
        // Če prodaja ni dovoljena, pokaže razlog in vrne false.
        public static bool LahkoProdamo(int clanId)
        {
            try
            {
                string napaka = ClanarineBaza.PreveriProdajo(clanId);
                if (napaka != null)
                {
                    Sporocilo.Opozorilo(napaka);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
                return false;
            }
        }

        private void PrikaziClana()
        {
            lblClanIme.Text = clan.PolnoIme;
            lblClanEmail.Text = clan.Email;

            if (konecTrenutne.HasValue && konecTrenutne.Value >= DateTime.Today)
                lblTrenutna.Text = Jezik.T("Trenutna članarina velja do {0}", Oblika.Datum(konecTrenutne.Value));
            else
                lblTrenutna.Text = Jezik.T("Član nima veljavne članarine");
        }

        // Obdobje in znesek za izbrano vrsto
        private void PrikaziPovzetek()
        {
            VrstaClanarine vrsta = cmbVrsta.SelectedItem as VrstaClanarine;
            if (vrsta == null)
                return;

            DateTime od = ClanarinePravila.IzracunajZacetek(konecTrenutne);
            DateTime @do = ClanarinePravila.IzracunajKonec(od, vrsta.TrajanjeDni);

            lblObdobje.Text = Oblika.Datum(od) + "  –  " + Oblika.Datum(@do);
            lblZnesek.Text = Oblika.Cena(vrsta.Cena);
            lblOpomba.Text = od > DateTime.Today
                ? Jezik.T("Podaljšanje se začne dan po izteku trenutne članarine.")
                : Jezik.T("Članarina začne veljati danes.");
        }

        private void cmbVrsta_SelectedIndexChanged(object sender, EventArgs e)
        {
            PrikaziPovzetek();
        }

        private void btnProdaj_Click(object sender, EventArgs e)
        {
            VrstaClanarine vrsta = cmbVrsta.SelectedItem as VrstaClanarine;
            if (vrsta == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Izberite članarino."));
                return;
            }

            // V bazi je način zapisan z malo začetnico
            string nacin = cmbNacin.SelectedIndex == 1 ? "kartica" : "gotovina";

            try
            {
                DateTime od, @do;
                ClanarineBaza.ProdajClanarino(clan.Id, vrsta, nacin, Seja.Uporabnik.Id, out od, out @do);

                Sporocilo.Info(Jezik.T("Članarina je prodana. Velja od {0} do {1}.", Oblika.Datum(od), Oblika.Datum(@do)));
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                // Kršeno poslovno pravilo (npr. član ima že kupljeno podaljšanje)
                Sporocilo.Opozorilo(ex.Message);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
