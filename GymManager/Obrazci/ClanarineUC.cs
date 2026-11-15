using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Članarine": pregled vseh članarin z iskanjem in filtrom po statusu.
    // Z gumbom "Podaljšaj" izbranemu članu prodamo novo članarino (doda se na konec trenutne).
    public partial class ClanarineUC : UserControl
    {
        private bool pripravljen = false;

        public ClanarineUC()
        {
            InitializeComponent();

            cmbStatus.Items.AddRange(StatusPomocnik.FiltriStatusov);
            cmbStatus.SelectedIndex = 0;

            Jezik.PrevediKontrole(this);
            pripravljen = true;

            try
            {
                ClanarineBaza.PosodobiPotekle();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }

            NaloziClanarine();
        }

        private void NaloziClanarine()
        {
            if (!pripravljen)
                return;

            try
            {
                string status = StatusPomocnik.StatusIzFiltra((string)cmbStatus.SelectedItem);
                List<Clanarina> clanarine = ClanarineBaza.PreberiClanarine(txtIskanje.Text, status);

                dgvClanarine.Rows.Clear();
                foreach (Clanarina c in clanarine)
                {
                    int indeks = dgvClanarine.Rows.Add(
                        c.Id,
                        c.ClanIme,
                        Jezik.T(c.VrstaNaziv),
                        c.DatumOd.HasValue ? Oblika.Datum(c.DatumOd.Value) : "–",
                        c.DatumDo.HasValue ? Oblika.Datum(c.DatumDo.Value) : "–",
                        Oblika.Cena(c.Cena),
                        c.Status);
                    dgvClanarine.Rows[indeks].Tag = c;
                }

                lblStevilo.Text = Jezik.T("Prikazanih članarin: {0}", clanarine.Count);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void dgvClanarine_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colStatus.Index || e.RowIndex < 0)
                return;

            string status = e.Value as string;
            Clanarina c = dgvClanarine.Rows[e.RowIndex].Tag as Clanarina;

            if (c != null && !c.ClanAktiven && (status == "aktivna" || status == "zamrznjena" || status == "caka_placilo"))
            {
                // Član je deaktiviran: članarina ostane zaradi evidence, a ne velja več
                e.Value = Jezik.T("Račun neaktiven");
                e.CellStyle.ForeColor = Tema.BesediloSekundarno;
            }
            else if (c != null && ClanarinePravila.JePrihodnja(status, c.DatumOd))
            {
                // Kupljeno podaljšanje, ki se še ni začelo
                e.Value = Jezik.T("Prihodnja");
                e.CellStyle.ForeColor = Tema.BesediloSekundarno;
            }
            else
            {
                e.Value = StatusPomocnik.ImeStatusa(status);
                e.CellStyle.ForeColor = StatusPomocnik.BarvaStatusa(status);
            }
            e.CellStyle.SelectionForeColor = Tema.BesediloNaPoudarku;
            e.FormattingApplied = true;
        }

        private void txtIskanje_TextChanged(object sender, EventArgs e)
        {
            NaloziClanarine();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            NaloziClanarine();
        }

        private void btnPodaljsaj_Click(object sender, EventArgs e)
        {
            Clanarina izbrana = dgvClanarine.CurrentRow == null ? null : dgvClanarine.CurrentRow.Tag as Clanarina;
            if (izbrana == null)
            {
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite članarino v tabeli."));
                return;
            }

            if (!izbrana.ClanAktiven)
            {
                Sporocilo.Opozorilo(Jezik.T("Račun tega člana ni aktiven. Najprej ga aktivirajte."));
                return;
            }

            if (!ProdajaClanarineObrazec.LahkoProdamo(izbrana.ClanId))
                return;

            using (ProdajaClanarineObrazec obrazec = new ProdajaClanarineObrazec(izbrana.ClanId))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziClanarine();
            }
        }
    }
}
