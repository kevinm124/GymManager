using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Moja teža" (član): vnos teže, seznam vnosov, črtni graf teže skozi čas
    // ter kartice z začetno in trenutno težo, spremembo in ITM.
    public partial class MojaTezaUC : UserControl
    {
        public MojaTezaUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);

            dtpDatum.Value = DateTime.Today;
            NastaviGraf();

            try
            {
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Barve in oblika grafa, da se ujema s temo
        private void NastaviGraf()
        {
            chtTeza.BackColor = Tema.Povrsina;
            ChartArea obmocje = chtTeza.ChartAreas[0];
            obmocje.BackColor = Tema.Povrsina;

            foreach (Axis os in new[] { obmocje.AxisX, obmocje.AxisY })
            {
                os.LineColor = Tema.Robovi;
                os.LabelStyle.ForeColor = Tema.BesediloSekundarno;
                os.LabelStyle.Font = new Font("Segoe UI", 9F);
                os.MajorTickMark.LineColor = Tema.Robovi;
                os.MajorGrid.LineColor = Tema.Robovi;
            }
            obmocje.AxisX.MajorGrid.Enabled = false;
            obmocje.AxisX.LabelStyle.Format = "d. M.";
            obmocje.AxisY.LabelStyle.Format = "0";
            obmocje.AxisY.IsStartedFromZero = false;

            Series serija = chtTeza.Series[0];
            serija.Color = Tema.Poudarek;
            serija.MarkerColor = Tema.Poudarek;
            serija.MarkerBorderColor = Tema.Povrsina;
            serija.ToolTip = "#VALX{d. M. yyyy}: #VAL{0.0} kg";
        }

        private void Nalozi()
        {
            List<TezaVnos> vnosi = TezaBaza.PreberiVnose(Seja.Uporabnik.Id);

            PrikaziSeznam(vnosi);
            PrikaziGraf(vnosi);
            PrikaziKartice(vnosi);
        }

        // Seznam: najnovejši vnos na vrhu
        private void PrikaziSeznam(List<TezaVnos> vnosi)
        {
            dgvVnosi.Rows.Clear();
            for (int i = vnosi.Count - 1; i >= 0; i--)
            {
                TezaVnos v = vnosi[i];
                int indeks = dgvVnosi.Rows.Add(Oblika.Datum(v.Datum), v.TezaKg.ToString("0.0"), v.Opomba);
                dgvVnosi.Rows[indeks].Tag = v;
            }
        }

        private void PrikaziGraf(List<TezaVnos> vnosi)
        {
            Series serija = chtTeza.Series[0];
            serija.Points.Clear();

            bool imaPodatke = vnosi.Count > 0;
            chtTeza.Visible = imaPodatke;
            lblNiPodatkov.Visible = !imaPodatke;
            if (!imaPodatke)
                return;

            double najmanj = double.MaxValue, najvec = double.MinValue;
            foreach (TezaVnos v in vnosi)
            {
                serija.Points.AddXY(v.Datum, v.TezaKg);
                najmanj = Math.Min(najmanj, v.TezaKg);
                najvec = Math.Max(najvec, v.TezaKg);
            }

            // Os Y malo širše od podatkov, da črta ni prilepljena na rob
            ChartArea obmocje = chtTeza.ChartAreas[0];
            obmocje.AxisY.Minimum = Math.Floor(najmanj - 2);
            obmocje.AxisY.Maximum = Math.Ceiling(najvec + 2);
            // Približno 6 enakih razmikov na osi (npr. vsaka 2 kg)
            obmocje.AxisY.Interval = Math.Max(1, Math.Ceiling((obmocje.AxisY.Maximum - obmocje.AxisY.Minimum) / 6));
        }

        private void PrikaziKartice(List<TezaVnos> vnosi)
        {
            if (vnosi.Count == 0)
            {
                lblZacetna.Text = "–";
                lblTrenutna.Text = "–";
                lblSprememba.Text = "–";
                lblZacetnaDatum.Text = "";
                lblTrenutnaDatum.Text = "";
                lblItm.Text = "–";
                lblItmOpis.Text = "";
                return;
            }

            TezaVnos prvi = vnosi[0];
            TezaVnos zadnji = vnosi[vnosi.Count - 1];

            lblZacetna.Text = prvi.TezaKg.ToString("0.0") + " kg";
            lblZacetnaDatum.Text = Oblika.Datum(prvi.Datum);
            lblTrenutna.Text = zadnji.TezaKg.ToString("0.0") + " kg";
            lblTrenutnaDatum.Text = Oblika.Datum(zadnji.Datum);

            // Npr. "−3,5 kg" ali "+1,2 kg"
            double razlika = zadnji.TezaKg - prvi.TezaKg;
            lblSprememba.Text = razlika.ToString("+0.0;−0.0;0.0") + " kg";

            // ITM rabi višino iz profila
            Uporabnik u = UporabnikiBaza.PoisciPoId(Seja.Uporabnik.Id);
            if (u.VisinaCm.HasValue && u.VisinaCm.Value > 0)
            {
                double itm = TezaPravila.IzracunajItm(zadnji.TezaKg, u.VisinaCm.Value);
                lblItm.Text = itm > 0 ? itm.ToString("0.0") : "–";
                lblItmOpis.Text = itm > 0 ? TezaPravila.OpisItm(itm) : "";
                lblItm.ForeColor = BarvaItm(itm);
            }
            else
            {
                lblItm.Text = "–";
                lblItmOpis.Text = Jezik.T("Vpiši višino v profilu.");
            }
        }

        // Zeleno za normalno težo, oranžno za prekomerno/podhranjenost, rdeče za debelost
        private static Color BarvaItm(double itm)
        {
            if (itm <= 0) return Tema.Besedilo;
            if (itm < 18.5) return Tema.Opozorilo;
            if (itm < 25) return Tema.Poudarek;
            if (itm < 30) return Tema.Opozorilo;
            return Tema.Napaka;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            double teza = (double)nudTeza.Value;
            DateTime datum = dtpDatum.Value.Date;

            string napaka = TezaPravila.PreveriVnos(teza, datum);
            if (napaka != null)
            {
                Sporocilo.Opozorilo(napaka);
                return;
            }

            try
            {
                TezaBaza.DodajVnos(new TezaVnos
                {
                    ClanId = Seja.Uporabnik.Id,
                    Datum = datum,
                    TezaKg = teza,
                    Opomba = txtOpomba.Text
                });
                txtOpomba.Clear();
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnIzbrisi_Click(object sender, EventArgs e)
        {
            if (dgvVnosi.CurrentRow == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberi vnos v seznamu."));
                return;
            }

            TezaVnos v = (TezaVnos)dgvVnosi.CurrentRow.Tag;
            if (!Sporocilo.Vprasaj(Jezik.T("Izbrišem vnos {0} kg z dne {1}?", v.TezaKg.ToString("0.0"), Oblika.Datum(v.Datum))))
                return;

            try
            {
                TezaBaza.IzbrisiVnos(v.Id, Seja.Uporabnik.Id);
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
