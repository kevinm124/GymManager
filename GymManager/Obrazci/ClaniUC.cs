using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Člani" (receptor in admin): seznam z iskanjem in filtri,
    // dodajanje, urejanje, prodaja članarine, brisanje oziroma deaktivacija.
    public partial class ClaniUC : UserControl
    {
        // Med nastavljanjem ComboBoxa ne nalagamo seznama (sicer bi se naložil večkrat)
        private bool pripravljen = false;

        public ClaniUC()
        {
            InitializeComponent();

            cmbFilter.Items.AddRange(ClaniBaza.Filtri);
            cmbFilter.SelectedIndex = 0;

            // Prazna sličica naj ne prikaže rdečega križca
            colSlika.DefaultCellStyle.NullValue = null;

            // Brisati sme samo admin (gumb skrijemo, pravico pa preverimo še ob kliku)
            btnIzbrisi.Visible = Pravice.LahkoBrise(Seja.Vloga);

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

            NaloziClane();
        }

        private void NaloziClane()
        {
            if (!pripravljen)
                return;

            try
            {
                List<ClanPregled> clani = ClaniBaza.PreberiClane(txtIskanje.Text, (string)cmbFilter.SelectedItem);

                // Stare sličice sprostimo, preden jih zamenjamo z novimi
                foreach (DataGridViewRow vrstica in dgvClani.Rows)
                {
                    Image stara = vrstica.Cells[colSlika.Index].Value as Image;
                    if (stara != null)
                        stara.Dispose();
                }
                dgvClani.Rows.Clear();

                foreach (ClanPregled clan in clani)
                {
                    Image slika = SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(clan.PotSlike));
                    Bitmap slicica = SlikePomocnik.OkroglaSlicica(slika, clan.Ime, clan.Priimek, 30);
                    if (slika != null)
                        slika.Dispose();

                    int indeks = dgvClani.Rows.Add(
                        slicica,
                        clan.Id,
                        clan.PolnoIme,
                        clan.Email,
                        clan.Telefon,
                        clan.VrstaClanarine == null ? "–" : Jezik.T(clan.VrstaClanarine),
                        clan.VeljaDo.HasValue ? Oblika.Datum(clan.VeljaDo.Value) : "–",
                        clan.StatusClanarine);

                    // V Tag vrstice shranimo celoten objekt, da ga ob kliku hitro dobimo nazaj
                    dgvClani.Rows[indeks].Tag = clan;
                }

                lblStevilo.Text = Jezik.T("Prikazanih članov: {0}", clani.Count);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Status: prevedeno besedilo in barva (zelena / oranžna / rdeča)
        private void dgvClani_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colStatus.Index || e.RowIndex < 0)
                return;

            string status = e.Value as string;
            ClanPregled clan = dgvClani.Rows[e.RowIndex].Tag as ClanPregled;

            if (clan != null && !clan.Aktiven)
            {
                e.Value = Jezik.T("Račun neaktiven");
                e.CellStyle.ForeColor = Tema.BesediloSekundarno;
            }
            else if (clan != null && ClanarinePravila.JePrihodnja(status, clan.VeljaOd))
            {
                // Kupljena vnaprej, a se še ni začela
                e.Value = Jezik.T("Prihodnja (od {0})", Oblika.Datum(clan.VeljaOd.Value));
                e.CellStyle.ForeColor = Tema.BesediloSekundarno;
            }
            else if (clan != null && status == "aktivna" && clan.VeljaDo.HasValue
                     && ClanarinePravila.KmaluPotece(clan.VeljaDo.Value))
            {
                // Opozorilo receptorju: članu kmalu poteče (in nima še kupljenega podaljšanja)
                e.Value = ClanarinePravila.BesediloIzteka(clan.VeljaDo.Value);
                e.CellStyle.ForeColor = Tema.Opozorilo;
            }
            else
            {
                e.Value = StatusPomocnik.ImeStatusa(status);
                e.CellStyle.ForeColor = StatusPomocnik.BarvaStatusa(status);
            }
            e.CellStyle.SelectionForeColor = Tema.BesediloNaPoudarku;
            e.FormattingApplied = true;
        }

        // Vrne izbranega člana ali null (in pokaže opozorilo)
        private ClanPregled IzbraniClan()
        {
            ClanPregled clan = dgvClani.CurrentRow == null ? null : dgvClani.CurrentRow.Tag as ClanPregled;
            if (clan == null)
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite člana v tabeli."));
            return clan;
        }

        private void txtIskanje_TextChanged(object sender, EventArgs e)
        {
            NaloziClane();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            NaloziClane();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (ClanObrazec obrazec = new ClanObrazec(null))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziClane();
            }
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            UrediIzbranega();
        }

        private void dgvClani_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UrediIzbranega();
        }

        private void UrediIzbranega()
        {
            ClanPregled clan = IzbraniClan();
            if (clan == null)
                return;

            using (ClanObrazec obrazec = new ClanObrazec(clan.Id))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziClane();
            }
        }

        private void btnProdaj_Click(object sender, EventArgs e)
        {
            ClanPregled clan = IzbraniClan();
            if (clan == null)
                return;

            if (!clan.Aktiven)
            {
                Sporocilo.Opozorilo(Jezik.T("Račun tega člana ni aktiven. Najprej ga aktivirajte."));
                return;
            }

            if (!ProdajaClanarineObrazec.LahkoProdamo(clan.Id))
                return;

            using (ProdajaClanarineObrazec obrazec = new ProdajaClanarineObrazec(clan.Id))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziClane();
            }
        }

        // Člana brez plačil lahko izbrišemo, člana s plačili pa samo deaktiviramo.
        // Neaktivnega člana lahko ponovno aktiviramo.
        private void btnIzbrisi_Click(object sender, EventArgs e)
        {
            if (!Pravice.LahkoBrise(Seja.Vloga))
            {
                Sporocilo.Opozorilo(Jezik.T("Nimate pravic za ta razdelek."));
                return;
            }

            ClanPregled clan = IzbraniClan();
            if (clan == null)
                return;

            try
            {
                if (!clan.Aktiven)
                {
                    if (Sporocilo.Vprasaj(Jezik.T("Ali želite ponovno aktivirati račun člana {0}?", clan.PolnoIme)))
                    {
                        UporabnikiBaza.NastaviAktiven(clan.Id, true);
                        NaloziClane();
                    }
                    return;
                }

                if (UporabnikiBaza.ImaPlacila(clan.Id))
                {
                    if (Sporocilo.Vprasaj(Jezik.T("Član {0} ima plačila, zato ga ni mogoče izbrisati (plačila in članarine ostanejo shranjeni zaradi evidence).\n\nAli želite njegov račun deaktivirati? Član se ne bo mogel več prijaviti, njegove članarine pa ne bodo več veljale.", clan.PolnoIme)))
                    {
                        UporabnikiBaza.NastaviAktiven(clan.Id, false);
                        NaloziClane();
                    }
                }
                else
                {
                    if (Sporocilo.Vprasaj(Jezik.T("Ali res želite izbrisati člana {0}? Tega ni mogoče razveljaviti.", clan.PolnoIme)))
                    {
                        UporabnikiBaza.IzbrisiClana(clan.Id);
                        NaloziClane();
                    }
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
