using System;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Dodajanje ali urejanje vrste vadbe (samo admin)
    public partial class VrstaVadbeObrazec : Form
    {
        private readonly VrstaVadbe vrsta; // null pri novi

        public VrstaVadbeObrazec(VrstaVadbe obstojeca)
        {
            InitializeComponent();

            vrsta = obstojeca;
            if (vrsta != null)
            {
                txtNaziv.Text = vrsta.Naziv;
                nudTrajanje.Value = Math.Max(nudTrajanje.Minimum, Math.Min(nudTrajanje.Maximum, vrsta.TrajanjeMin));
                txtOpis.Text = vrsta.Opis;
                if (!string.IsNullOrEmpty(vrsta.Barva))
                    pnlBarva.BackColor = Tema.Barva(vrsta.Barva);
            }

            Jezik.PrevediKontrole(this);
            lblNaslov.Text = vrsta == null ? Jezik.T("Nova vadba") : Jezik.T("Uredi vadbo");
            Tema.Uporabi(this);
        }

        // ColorDialog je vgrajeno okno Windows za izbiro barve
        private void btnBarva_Click(object sender, EventArgs e)
        {
            cdBarva.Color = pnlBarva.BackColor;
            if (cdBarva.ShowDialog(this) == DialogResult.OK)
                pnlBarva.BackColor = cdBarva.Color;
        }

        private void btnShrani_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Izpolnite vsa obvezna polja."));
                txtNaziv.Focus();
                return;
            }

            VrstaVadbe v = vrsta ?? new VrstaVadbe();
            v.Naziv = txtNaziv.Text.Trim();
            v.TrajanjeMin = (int)nudTrajanje.Value;
            v.Opis = txtOpis.Text.Trim();
            // Barvo shranimo kot besedilo "#RRGGBB"
            v.Barva = ColorTranslator.ToHtml(Color.FromArgb(pnlBarva.BackColor.R, pnlBarva.BackColor.G, pnlBarva.BackColor.B));

            try
            {
                VadbeBaza.ShraniVrstoVadbe(v);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
