using System;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Dodajanje ali urejanje vrste članarine (samo admin)
    public partial class VrstaClanarineObrazec : Form
    {
        private readonly VrstaClanarine vrsta; // null pri novi

        public VrstaClanarineObrazec(VrstaClanarine obstojeca)
        {
            InitializeComponent();

            vrsta = obstojeca;
            if (vrsta != null)
            {
                txtNaziv.Text = vrsta.Naziv;
                nudTrajanje.Value = Math.Max(nudTrajanje.Minimum, Math.Min(nudTrajanje.Maximum, vrsta.TrajanjeDni));
                nudCena.Value = (decimal)vrsta.Cena;
                txtOpis.Text = vrsta.Opis;
                chkPriporocena.Checked = vrsta.Priporocena;
                chkAktivna.Checked = vrsta.Aktivna;
            }

            Jezik.PrevediKontrole(this);
            lblNaslov.Text = vrsta == null ? Jezik.T("Nova vrsta članarine") : Jezik.T("Uredi vrsto članarine");
            Tema.Uporabi(this);
        }

        private void btnShrani_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Izpolnite vsa obvezna polja."));
                txtNaziv.Focus();
                return;
            }

            if (nudCena.Value <= 0)
            {
                Sporocilo.Opozorilo(Jezik.T("Cena mora biti večja od 0."));
                nudCena.Focus();
                return;
            }

            if (chkPriporocena.Checked && !chkAktivna.Checked)
            {
                Sporocilo.Opozorilo(Jezik.T("Priporočena vrsta mora biti aktivna."));
                return;
            }

            VrstaClanarine v = vrsta ?? new VrstaClanarine();
            v.Naziv = txtNaziv.Text.Trim();
            v.TrajanjeDni = (int)nudTrajanje.Value;
            v.Cena = (double)nudCena.Value;
            v.Opis = txtOpis.Text.Trim();
            v.Priporocena = chkPriporocena.Checked;
            v.Aktivna = chkAktivna.Checked;

            try
            {
                ClanarineBaza.ShraniVrsto(v);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
