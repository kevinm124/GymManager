using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Cenik" (samo admin): vrste članarin.
    // Vrst ne brišemo (nanje kažejo prodane članarine), lahko jih samo deaktiviramo.
    public partial class CenikUC : UserControl
    {
        public CenikUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            NaloziVrste();
        }

        private void NaloziVrste()
        {
            try
            {
                List<VrstaClanarine> vrste = ClanarineBaza.PreberiVseVrste();

                dgvVrste.Rows.Clear();
                foreach (VrstaClanarine v in vrste)
                {
                    int indeks = dgvVrste.Rows.Add(
                        Jezik.T(v.Naziv),
                        v.TrajanjeDni,
                        Oblika.Cena(v.Cena),
                        v.Priporocena ? Jezik.T("Da") : Jezik.T("Ne"),
                        v.Aktivna ? Jezik.T("Da") : Jezik.T("Ne"),
                        Jezik.T(v.Opis));
                    dgvVrste.Rows[indeks].Tag = v;
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (VrstaClanarineObrazec obrazec = new VrstaClanarineObrazec(null))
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
            VrstaClanarine v = dgvVrste.CurrentRow == null ? null : dgvVrste.CurrentRow.Tag as VrstaClanarine;
            if (v == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite vrsto članarine v tabeli."));
                return;
            }

            using (VrstaClanarineObrazec obrazec = new VrstaClanarineObrazec(v))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziVrste();
            }
        }
    }
}
