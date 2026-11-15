using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Zaposleni" (samo admin): seznam adminov in receptorjev, dodajanje in urejanje.
    public partial class ZaposleniUC : UserControl
    {
        public ZaposleniUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            NaloziZaposlene();
        }

        private void NaloziZaposlene()
        {
            try
            {
                List<Uporabnik> zaposleni = UporabnikiBaza.PreberiZaposlene();

                dgvZaposleni.Rows.Clear();
                foreach (Uporabnik u in zaposleni)
                {
                    int indeks = dgvZaposleni.Rows.Add(
                        u.PolnoIme,
                        u.Email,
                        u.Telefon,
                        Jezik.T(GlavniObrazec.ImeVloge(u.Vloga)),
                        u.Aktiven ? Jezik.T("Da") : Jezik.T("Ne"));
                    dgvZaposleni.Rows[indeks].Tag = u;
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (ZaposlenObrazec obrazec = new ZaposlenObrazec(null))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziZaposlene();
            }
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            UrediIzbranega();
        }

        private void dgvZaposleni_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UrediIzbranega();
        }

        private void UrediIzbranega()
        {
            Uporabnik u = dgvZaposleni.CurrentRow == null ? null : dgvZaposleni.CurrentRow.Tag as Uporabnik;
            if (u == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite zaposlenega v tabeli."));
                return;
            }

            using (ZaposlenObrazec obrazec = new ZaposlenObrazec(u.Id))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziZaposlene();
            }
        }
    }
}
