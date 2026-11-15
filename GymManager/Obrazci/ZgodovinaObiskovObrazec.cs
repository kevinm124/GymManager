using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Zgodovina obiskov za izbrano obdobje (privzeto zadnjih 7 dni) z iskanjem po članu
    public partial class ZgodovinaObiskovObrazec : Form
    {
        private bool pripravljen = false;

        public ZgodovinaObiskovObrazec()
        {
            InitializeComponent();

            dtpDo.Value = DateTime.Today;
            dtpOd.Value = DateTime.Today.AddDays(-6);

            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
            pripravljen = true;
            Nalozi();
        }

        private void Filter_Spremenjen(object sender, EventArgs e)
        {
            if (pripravljen)
                Nalozi();
        }

        private void Nalozi()
        {
            try
            {
                List<Obisk> obiski = ObiskiBaza.Zgodovina(dtpOd.Value, dtpDo.Value, txtIskanje.Text);

                dgvObiski.Rows.Clear();
                foreach (Obisk o in obiski)
                {
                    dgvObiski.Rows.Add(
                        Oblika.Datum(o.Prihod),
                        o.ClanIme,
                        Oblika.Ura(o.Prihod),
                        o.Odhod.HasValue ? Oblika.Ura(o.Odhod.Value) : Jezik.T("še v fitnesu"),
                        o.TrajanjeBesedilo,
                        o.VpisalIme);
                }

                lblSkupaj.Text = Jezik.T("Obiskov: {0}", obiski.Count);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }
    }
}
