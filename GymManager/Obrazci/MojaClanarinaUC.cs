using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Moja članarina" (član): trenutna članarina s preostalimi dnevi,
    // kartica, če članarina čaka na plačilo, kupljeno podaljšanje in zgodovina.
    public partial class MojaClanarinaUC : UserControl
    {
        private double delez = 0;   // kolikšen del članarine je še ostal (za vrstico napredka)

        public MojaClanarinaUC()
        {
            InitializeComponent();

            Jezik.PrevediKontrole(this);

            try
            {
                Nalozi();
                picQr.Image = QrPomocnik.UstvariQr(Seja.Uporabnik.QrKoda, 10);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private void Nalozi()
        {
            List<Clanarina> clanarine = ClanarineBaza.PreberiClanarineClana(Seja.Uporabnik.Id);

            // Poiščemo trenutno, prihodnjo (podaljšanje) in čakajočo članarino
            Clanarina trenutna = null;
            Clanarina prihodnja = null;
            Clanarina cakajoca = null;

            foreach (Clanarina c in clanarine)
            {
                bool velja = c.DatumOd.HasValue && c.DatumDo.HasValue
                             && c.DatumOd.Value <= DateTime.Today && c.DatumDo.Value >= DateTime.Today;

                if ((c.Status == "aktivna" && velja) || c.Status == "zamrznjena")
                    trenutna = c;
                else if (ClanarinePravila.JePrihodnja(c.Status, c.DatumOd))
                    prihodnja = c;
                else if (c.Status == "caka_placilo")
                    cakajoca = c;
            }

            PrikaziTrenutno(trenutna, prihodnja, cakajoca);
            PrikaziCakajoco(cakajoca);
            PrikaziZgodovino(clanarine);
        }

        private void PrikaziTrenutno(Clanarina trenutna, Clanarina prihodnja, Clanarina cakajoca)
        {
            if (trenutna == null)
            {
                lblVrsta.Text = Jezik.T("Nimaš veljavne članarine");
                lblStatus.Text = "";
                lblObdobje.Text = cakajoca != null
                    ? Jezik.T("Ko plačaš na recepciji, bo tukaj prikazana tvoja članarina.")
                    : Jezik.T("Članarino lahko kupiš na recepciji.");
                lblPreostalo.Text = "";
                pnlNapredekOzadje.Visible = false;
            }
            else
            {
                lblVrsta.Text = Jezik.T(trenutna.VrstaNaziv);
                lblStatus.Text = StatusPomocnik.ImeStatusa(trenutna.Status);
                lblStatus.Tag = trenutna.Status == "aktivna" ? "poudarek" : "opozorilo";
                lblObdobje.Text = Jezik.T("Velja od {0} do {1}", Oblika.Datum(trenutna.DatumOd.Value), Oblika.Datum(trenutna.DatumDo.Value));

                int preostalo = ClanarinePravila.PreostaliDnevi(trenutna.DatumDo.Value);
                bool kmalu = ClanarinePravila.KmaluPotece(trenutna.DatumDo.Value) && prihodnja == null;

                // "Poteče čez 2 dni" zadnje 3 dni, sicer "Še 25 dni" (oranžno samo, če ni podaljšanja)
                lblPreostalo.Text = preostalo <= ClanarinePravila.DniOpomnika
                    ? ClanarinePravila.BesediloIzteka(trenutna.DatumDo.Value)
                    : Jezik.T("Še {0} dni", preostalo);
                lblPreostalo.Tag = kmalu ? "opozorilo" : null;

                // Vrstica napredka: kolikšen del obdobja je še ostal
                delez = (double)(preostalo + 1) / Math.Max(1, trenutna.TrajanjeDni);
                delez = Math.Max(0, Math.Min(1, delez));
                pnlNapredek.Width = (int)(pnlNapredekOzadje.Width * delez);
                pnlNapredek.BackColor = kmalu ? Tema.Opozorilo : Tema.Poudarek;
                pnlNapredekOzadje.BackColor = Tema.Povrsina2;
            }

            lblPodaljsanje.Text = prihodnja == null ? "" : Jezik.T("Kupljeno podaljšanje: {0}, od {1} do {2}",
                Jezik.T(prihodnja.VrstaNaziv), Oblika.Datum(prihodnja.DatumOd.Value), Oblika.Datum(prihodnja.DatumDo.Value));
        }

        // Oranžna kartica z napotki, če članarina čaka na plačilo. Če je ni, zgodovino premaknemo višje.
        private void PrikaziCakajoco(Clanarina cakajoca)
        {
            if (cakajoca == null)
            {
                pnlCakajoca.Visible = false;
                int premik = pnlZgodovina.Top - lblZgodovina.Top;
                lblZgodovina.Top = pnlCakajoca.Top;
                pnlZgodovina.Top = lblZgodovina.Top + premik;
                pnlZgodovina.Height += pnlCakajoca.Height + 16;
                return;
            }

            lblCakaOpis.Text = Jezik.T("{0} – {1}. Plačaš jo ob prvem obisku na recepciji z gotovino ali kartico. Članarina začne veljati na dan plačila.",
                Jezik.T(cakajoca.VrstaNaziv), Oblika.Cena(cakajoca.Cena));
        }

        private void PrikaziZgodovino(List<Clanarina> clanarine)
        {
            dgvZgodovina.Rows.Clear();
            foreach (Clanarina c in clanarine)
            {
                int indeks = dgvZgodovina.Rows.Add(
                    Jezik.T(c.VrstaNaziv),
                    c.DatumOd.HasValue ? Oblika.Datum(c.DatumOd.Value) : "–",
                    c.DatumDo.HasValue ? Oblika.Datum(c.DatumDo.Value) : "–",
                    Oblika.Cena(c.Cena),
                    c.Status);
                dgvZgodovina.Rows[indeks].Tag = c;
            }
        }

        // Na ožjem zaslonu se leve kartice zožijo, da QR kartica desno ostane vidna
        private void MojaClanarinaUC_Resize(object sender, EventArgs e)
        {
            int sirina = Math.Max(420, Math.Min(700, Width - pnlQr.Width - 16));

            pnlTrenutna.Width = sirina;
            pnlCakajoca.Width = sirina;
            pnlZgodovina.Width = sirina;
            dgvZgodovina.Width = sirina - 24;
            pnlNapredekOzadje.Width = sirina - 44;
            pnlNapredek.Width = (int)(pnlNapredekOzadje.Width * delez);
            lblStatus.Left = sirina - 20 - lblStatus.Width;
            pnlQr.Left = sirina + 16;
        }

        // Shrani QR kodo kot PNG (npr. da si jo član pošlje na telefon in pokaže ob vhodu)
        private void btnShraniQr_Click(object sender, EventArgs e)
        {
            sfdQr.FileName = "GymManager-QR-" + Seja.Uporabnik.Ime + ".png";
            if (sfdQr.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                // Večja slika za shranjevanje (ostrejša na telefonu)
                using (System.Drawing.Bitmap velika = QrPomocnik.UstvariQr(Seja.Uporabnik.QrKoda, 20))
                    velika.Save(sfdQr.FileName, System.Drawing.Imaging.ImageFormat.Png);
                Sporocilo.Info(Jezik.T("QR koda je shranjena."));
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnNatisniKartico_Click(object sender, EventArgs e)
        {
            ClanskaKartica.Natisni(Seja.Uporabnik, FindForm());
        }

        private void dgvZgodovina_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colStatus.Index || e.RowIndex < 0)
                return;

            string status = e.Value as string;
            Clanarina c = dgvZgodovina.Rows[e.RowIndex].Tag as Clanarina;

            if (c != null && ClanarinePravila.JePrihodnja(status, c.DatumOd))
            {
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
    }
}
