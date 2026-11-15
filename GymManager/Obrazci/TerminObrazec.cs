using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Dodajanje ali urejanje termina vadbe (receptor in admin).
    // Konec se izračuna iz ure začetka in trajanja. Preveri se, da je termin v prihodnosti,
    // da dvorana ni zasedena in da kapaciteta ni manjša od števila že prijavljenih.
    public partial class TerminObrazec : Form
    {
        private readonly TerminVadbe termin; // null pri novem
        private bool nalagam = true;         // med nalaganjem ne spreminjamo trajanja ob izbiri vadbe

        // privzetZacetek: dan (in ura), ki ju predlagamo za nov termin (npr. kamor je uporabnik dvokliknil v urniku)
        public TerminObrazec(TerminVadbe obstojeci, DateTime privzetZacetek)
        {
            InitializeComponent();
            termin = obstojeci;

            List<VrstaVadbe> vrste = VadbeBaza.PreberiVrsteVadb();
            foreach (VrstaVadbe v in vrste)
            {
                cmbVadba.Items.Add(v);
                if (termin != null && v.Id == termin.VrstaId)
                    cmbVadba.SelectedItem = v;
            }
            if (cmbVadba.SelectedIndex < 0 && cmbVadba.Items.Count > 0)
                cmbVadba.SelectedIndex = 0;

            if (termin != null)
            {
                dtpDatum.Value = termin.Zacetek.Date;
                dtpUra.Value = DateTime.Today.Add(termin.Zacetek.TimeOfDay);
                nudTrajanje.Value = Math.Max(nudTrajanje.Minimum, Math.Min(nudTrajanje.Maximum, (int)(termin.Konec - termin.Zacetek).TotalMinutes));
                nudKapaciteta.Value = Math.Max(nudKapaciteta.Minimum, Math.Min(nudKapaciteta.Maximum, termin.Kapaciteta));
                txtTrener.Text = termin.Trener;
                cmbDvorana.Text = termin.Dvorana;
            }
            else
            {
                dtpDatum.Value = privzetZacetek.Date;
                // Če ura ni podana (polnoč), predlagamo 18:00
                TimeSpan ura = privzetZacetek.TimeOfDay == TimeSpan.Zero ? TimeSpan.FromHours(18) : privzetZacetek.TimeOfDay;
                dtpUra.Value = DateTime.Today.Add(ura);
                cmbDvorana.SelectedIndex = 0;
                PrevzemiTrajanje();
            }

            nalagam = false;
            Jezik.PrevediKontrole(this);
            lblNaslov.Text = termin == null ? Jezik.T("Nov termin") : Jezik.T("Uredi termin");
            PrikaziKonec();
            Tema.Uporabi(this);
        }

        // Začetek termina = izbrani datum + izbrana ura
        private DateTime Zacetek()
        {
            DateTime d = dtpDatum.Value;
            return new DateTime(d.Year, d.Month, d.Day, dtpUra.Value.Hour, dtpUra.Value.Minute, 0);
        }

        private DateTime Konec()
        {
            return Zacetek().AddMinutes((int)nudTrajanje.Value);
        }

        private void PrikaziKonec()
        {
            lblKonec.Text = Jezik.T("Vadba traja od {0} do {1}.", Oblika.Ura(Zacetek()), Oblika.Ura(Konec()));
        }

        // Ob izbiri vadbe prevzamemo njeno privzeto trajanje (npr. HIIT 45 min)
        private void PrevzemiTrajanje()
        {
            VrstaVadbe v = cmbVadba.SelectedItem as VrstaVadbe;
            if (v != null)
                nudTrajanje.Value = Math.Max(nudTrajanje.Minimum, Math.Min(nudTrajanje.Maximum, v.TrajanjeMin));
        }

        private void cmbVadba_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!nalagam)
                PrevzemiTrajanje();
        }

        private void Cas_Spremenjen(object sender, EventArgs e)
        {
            if (!nalagam)
                PrikaziKonec();
        }

        private void btnShrani_Click(object sender, EventArgs e)
        {
            VrstaVadbe vrsta = cmbVadba.SelectedItem as VrstaVadbe;
            if (vrsta == null || string.IsNullOrWhiteSpace(txtTrener.Text) || string.IsNullOrWhiteSpace(cmbDvorana.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Izpolnite vsa obvezna polja."));
                return;
            }

            if (Zacetek() <= DateTime.Now)
            {
                Sporocilo.Opozorilo(Jezik.T("Termin mora biti v prihodnosti."));
                dtpDatum.Focus();
                return;
            }

            if (termin != null && nudKapaciteta.Value < termin.Prijavljenih)
            {
                Sporocilo.Opozorilo(Jezik.T("Na vadbo je prijavljenih že {0} članov, zato število mest ne sme biti manjše.", termin.Prijavljenih));
                nudKapaciteta.Focus();
                return;
            }

            TerminVadbe t = new TerminVadbe();
            t.Id = termin == null ? 0 : termin.Id;
            t.VrstaId = vrsta.Id;
            t.Trener = txtTrener.Text.Trim();
            t.Dvorana = cmbDvorana.Text.Trim();
            t.Zacetek = Zacetek();
            t.Konec = Konec();
            t.Kapaciteta = (int)nudKapaciteta.Value;

            try
            {
                if (VadbeBaza.DvoranaZasedena(t))
                {
                    Sporocilo.Opozorilo(Jezik.T("{0} je ob tem času že zasedena z drugo vadbo.", t.Dvorana));
                    return;
                }

                VadbeBaza.ShraniTermin(t);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
