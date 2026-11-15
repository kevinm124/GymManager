using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Obiski" (član): obiski ta mesec (in primerjava s prejšnjim), vsi obiski
    // s povprečnim trajanjem, zadnji obisk in seznam vseh obiskov.
    public partial class MojiObiskiUC : UserControl
    {
        public MojiObiskiUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);

            try
            {
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void Nalozi()
        {
            int clanId = Seja.Uporabnik.Id;

            // Ta mesec in primerjava s prejšnjim
            int taMesec = ObiskiBaza.SteviloObiskovVMesecu(clanId, DateTime.Today);
            int prejsnji = ObiskiBaza.SteviloObiskovVMesecu(clanId, DateTime.Today.AddMonths(-1));
            lblTaMesec.Text = taMesec.ToString();

            int razlika = taMesec - prejsnji;
            string znak = razlika > 0 ? "+" + razlika : razlika.ToString();
            lblPrimerjava.Text = Jezik.T("Prejšnji mesec: {0}", prejsnji) + (razlika != 0 ? "  (" + znak + ")" : "");

            // Vsi obiski in povprečno trajanje (samo končani obiski)
            List<Obisk> obiski = ObiskiBaza.ObiskiClana(clanId);
            lblSkupaj.Text = obiski.Count.ToString();

            double minutSkupaj = 0;
            int koncanih = 0;
            foreach (Obisk o in obiski)
            {
                if (o.Odhod.HasValue)
                {
                    minutSkupaj += o.Trajanje.TotalMinutes;
                    koncanih++;
                }
            }
            if (koncanih > 0)
            {
                int povprecje = (int)(minutSkupaj / koncanih);
                lblPovprecno.Text = Jezik.T("Povprečno: {0}", povprecje >= 60 ? (povprecje / 60) + " h " + (povprecje % 60) + " min" : povprecje + " min");
            }
            else
            {
                lblPovprecno.Text = "";
            }

            // Zadnji obisk
            if (obiski.Count > 0)
            {
                Obisk zadnji = obiski[0];
                lblZadnji.Text = Oblika.Datum(zadnji.Prihod);
                lblZadnjiUra.Text = zadnji.Odhod.HasValue
                    ? Oblika.Ura(zadnji.Prihod) + " – " + Oblika.Ura(zadnji.Odhod.Value)
                    : Jezik.T("Trenutno si v fitnesu (od {0})", Oblika.Ura(zadnji.Prihod));
            }
            else
            {
                lblZadnji.Text = "–";
                lblZadnjiUra.Text = Jezik.T("Še nimaš obiskov.");
            }

            // Seznam
            dgvObiski.Rows.Clear();
            foreach (Obisk o in obiski)
            {
                dgvObiski.Rows.Add(
                    Oblika.Datum(o.Prihod),
                    Oblika.Ura(o.Prihod),
                    o.Odhod.HasValue ? Oblika.Ura(o.Odhod.Value) : "–",
                    o.Odhod.HasValue ? o.TrajanjeBesedilo : Jezik.T("še v fitnesu"));
            }
        }
    }
}
