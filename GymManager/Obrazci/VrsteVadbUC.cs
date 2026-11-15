using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Vrste vadb" (samo admin): joga, HIIT, pilates ... z barvo in trajanjem
    public partial class VrsteVadbUC : UserControl
    {
        public VrsteVadbUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            NaloziVrste();
        }

        private void NaloziVrste()
        {
            try
            {
                List<VrstaVadbe> vrste = VadbeBaza.PreberiVrsteVadb();

                dgvVrste.Rows.Clear();
                foreach (VrstaVadbe v in vrste)
                {
                    int indeks = dgvVrste.Rows.Add("", v.Naziv, v.TrajanjeMin, v.Opis);
                    dgvVrste.Rows[indeks].Tag = v;
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Prvi stolpec je pobarvan z barvo vadbe
        private void dgvVrste_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colBarva.Index || e.RowIndex < 0)
                return;

            VrstaVadbe v = dgvVrste.Rows[e.RowIndex].Tag as VrstaVadbe;
            if (v != null && !string.IsNullOrEmpty(v.Barva))
            {
                e.CellStyle.BackColor = Tema.Barva(v.Barva);
                e.CellStyle.SelectionBackColor = Tema.Barva(v.Barva);
            }
        }

        private VrstaVadbe IzbranaVrsta()
        {
            VrstaVadbe v = dgvVrste.CurrentRow == null ? null : dgvVrste.CurrentRow.Tag as VrstaVadbe;
            if (v == null)
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite vadbo v tabeli."));
            return v;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (VrstaVadbeObrazec obrazec = new VrstaVadbeObrazec(null))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziVrste();
            }
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            UrediIzbrano();
        }

        private void dgvVrste_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UrediIzbrano();
        }

        private void UrediIzbrano()
        {
            VrstaVadbe v = IzbranaVrsta();
            if (v == null)
                return;

            using (VrstaVadbeObrazec obrazec = new VrstaVadbeObrazec(v))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziVrste();
            }
        }

        // Vrsto lahko izbrišemo samo, če nima terminov (sicer bi termini ostali brez vrste)
        private void btnIzbrisi_Click(object sender, EventArgs e)
        {
            VrstaVadbe v = IzbranaVrsta();
            if (v == null)
                return;

            try
            {
                if (VadbeBaza.VrstaImaTermine(v.Id))
                {
                    Sporocilo.Opozorilo(Jezik.T("Vadba {0} ima termine v urniku, zato je ni mogoče izbrisati.", v.Naziv));
                    return;
                }

                if (Sporocilo.Vprasaj(Jezik.T("Ali res želite izbrisati vadbo {0}?", v.Naziv)))
                {
                    VadbeBaza.IzbrisiVrstoVadbe(v.Id);
                    NaloziVrste();
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
