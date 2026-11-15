using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Urnik vadb" (receptor in admin): termini po tednih z zasedenostjo,
    // dodajanje, urejanje in odpoved terminov.
    public partial class UrnikUC : UserControl
    {
        private static readonly string[] dnevi = { "Ponedeljek", "Torek", "Sreda", "Četrtek", "Petek", "Sobota", "Nedelja" };

        // Ponedeljek tedna, ki ga trenutno gledamo
        private DateTime ponedeljek = VadbeBaza.PonedeljekTedna(DateTime.Today);

        public UrnikUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            NaloziTeden();
        }

        private void NaloziTeden()
        {
            DateTime nedelja = ponedeljek.AddDays(6);
            lblTeden.Text = Oblika.Datum(ponedeljek) + "  –  " + Oblika.Datum(nedelja);

            try
            {
                List<TerminVadbe> termini = VadbeBaza.PreberiTermine(ponedeljek, ponedeljek.AddDays(7), true);

                dgvTermini.Rows.Clear();
                foreach (TerminVadbe t in termini)
                {
                    // (int)DayOfWeek: nedelja = 0, ponedeljek = 1 ... zato zamik
                    int indeksDneva = ((int)t.Zacetek.DayOfWeek + 6) % 7;

                    int indeks = dgvTermini.Rows.Add(
                        "",
                        Jezik.T(dnevi[indeksDneva]) + ", " + t.Zacetek.ToString("d. M."),
                        Oblika.Ura(t.Zacetek) + " – " + Oblika.Ura(t.Konec),
                        t.Naziv,
                        t.Trener,
                        t.Dvorana,
                        t.Prijavljenih + "/" + t.Kapaciteta,
                        "");
                    dgvTermini.Rows[indeks].Tag = t;
                }

                lblStevilo.Text = Jezik.T("Terminov v tednu: {0}", termini.Count);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Barvni trak (barva vadbe) in status termina
        private void dgvTermini_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            TerminVadbe t = dgvTermini.Rows[e.RowIndex].Tag as TerminVadbe;
            if (t == null)
                return;

            if (e.ColumnIndex == colBarva.Index && !string.IsNullOrEmpty(t.Barva))
            {
                e.CellStyle.BackColor = Tema.Barva(t.Barva);
                e.CellStyle.SelectionBackColor = Tema.Barva(t.Barva);
            }
            else if (e.ColumnIndex == colStatus.Index)
            {
                if (t.Odpovedan)
                {
                    e.Value = Jezik.T("Odpovedan");
                    e.CellStyle.ForeColor = Tema.Napaka;
                }
                else if (t.Konec < DateTime.Now)
                {
                    e.Value = Jezik.T("Končan");
                    e.CellStyle.ForeColor = Tema.BesediloSekundarno;
                }
                else if (t.JePoln)
                {
                    e.Value = Jezik.T("Polno");
                    e.CellStyle.ForeColor = Tema.Opozorilo;
                }
                else
                {
                    e.Value = Jezik.T("Prosta mesta: {0}", t.Kapaciteta - t.Prijavljenih);
                    e.CellStyle.ForeColor = Tema.Poudarek;
                }
                e.CellStyle.SelectionForeColor = Tema.BesediloNaPoudarku;
                e.FormattingApplied = true;
            }
        }

        private TerminVadbe IzbraniTermin()
        {
            TerminVadbe t = dgvTermini.CurrentRow == null ? null : dgvTermini.CurrentRow.Tag as TerminVadbe;
            if (t == null)
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite termin v tabeli."));
            return t;
        }

        private void btnPrejsnji_Click(object sender, EventArgs e)
        {
            ponedeljek = ponedeljek.AddDays(-7);
            NaloziTeden();
        }

        private void btnNaslednji_Click(object sender, EventArgs e)
        {
            ponedeljek = ponedeljek.AddDays(7);
            NaloziTeden();
        }

        private void btnTaTeden_Click(object sender, EventArgs e)
        {
            ponedeljek = VadbeBaza.PonedeljekTedna(DateTime.Today);
            NaloziTeden();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            // Privzeti dan novega termina: jutri, če gledamo ta teden, sicer ponedeljek izbranega tedna
            DateTime privzetDan = ponedeljek > DateTime.Today ? ponedeljek : DateTime.Today.AddDays(1);

            using (TerminObrazec obrazec = new TerminObrazec(null, privzetDan))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziTeden();
            }
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            UrediIzbranega();
        }

        private void dgvTermini_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UrediIzbranega();
        }

        private void UrediIzbranega()
        {
            TerminVadbe t = IzbraniTermin();
            if (t == null)
                return;

            if (t.Odpovedan || t.Konec < DateTime.Now)
            {
                Sporocilo.Opozorilo(Jezik.T("Odpovedanega ali končanega termina ni mogoče urejati."));
                return;
            }

            using (TerminObrazec obrazec = new TerminObrazec(t, t.Zacetek.Date))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziTeden();
            }
        }

        private void btnOdpovej_Click(object sender, EventArgs e)
        {
            TerminVadbe t = IzbraniTermin();
            if (t == null)
                return;

            if (t.Odpovedan || t.Konec < DateTime.Now)
            {
                Sporocilo.Opozorilo(Jezik.T("Odpovedanega ali končanega termina ni mogoče urejati."));
                return;
            }

            string vprasanje = Jezik.T("Ali res želite odpovedati termin {0} ({1} ob {2})? Prijavljenih članov: {3}.",
                t.Naziv, Oblika.Datum(t.Zacetek), Oblika.Ura(t.Zacetek), t.Prijavljenih);
            if (!Sporocilo.Vprasaj(vprasanje))
                return;

            try
            {
                VadbeBaza.OdpovejTermin(t.Id);
                NaloziTeden();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
