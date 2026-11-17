using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Nadzorna plošča (receptor in admin, začetna stran zaposlenih):
    // 4 kartice s številkami, graf obiskov zadnjih 14 dni, današnje vadbe in članarine, ki kmalu potečejo.
    public partial class NadzornaPloscaUC : UserControl
    {
        private const int DniGrafa = 14;

        public NadzornaPloscaUC()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            GrafPomocnik.Oblikuj(chtObiski);
            chtObiski.ChartAreas[0].AxisY.Minimum = 0;
            chtObiski.ChartAreas[0].AxisY.LabelStyle.Format = "0";   // obiski so cela števila
            chtObiski.ChartAreas[0].AxisX.IsLabelAutoFit = false;      // datumi vedno poševno v eni vrstici
            chtObiski.ChartAreas[0].AxisX.LabelStyle.Angle = -45;

            try
            {
                Nalozi();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Seznama sta samo za pregled, zato prva vrstica ne sme biti obarvana kot izbrana
        private void NadzornaPloscaUC_Load(object sender, EventArgs e)
        {
            dgvVadbe.ClearSelection();
            dgvPotekajo.ClearSelection();
        }

        private void Nalozi()
        {
            DateTime danes = DateTime.Today;
            DateTime zacetekMeseca = new DateTime(danes.Year, danes.Month, 1);
            DateTime zacetekPrejsnjega = zacetekMeseca.AddMonths(-1);
            DateTime zacetekNaslednjega = zacetekMeseca.AddMonths(1);

            // Kartica 1: člani z veljavno članarino + koliko jih čaka na plačilo
            lblClani.Text = StatistikaBaza.SteviloAktivnihClanov(danes).ToString();
            int cakajo = ClanarineBaza.PreberiCakajoce().Count;
            lblCakajo.Text = Jezik.T("Čaka na plačilo: {0}", cakajo);
            lblCakajo.Tag = cakajo > 0 ? "opozorilo" : "sekundarno";

            // Kartica 2: kdo je zdaj v fitnesu in koliko obiskov je bilo danes
            lblDanes.Text = ObiskiBaza.TrenutnoPrisotni().Count.ToString();
            lblDanesObiskov.Text = Jezik.T("Danes obiskov: {0}", StatistikaBaza.SteviloObiskov(danes, danes.AddDays(1)));

            // Kartica 3: obiski ta mesec in prejšnji mesec
            lblMesec.Text = StatistikaBaza.SteviloObiskov(zacetekMeseca, zacetekNaslednjega).ToString();
            lblMesecPrejsnji.Text = Jezik.T("Prejšnji mesec: {0}", StatistikaBaza.SteviloObiskov(zacetekPrejsnjega, zacetekMeseca));

            // Kartica 4: prihodki ta mesec in prejšnji mesec
            lblPrihodki.Text = Oblika.Cena(StatistikaBaza.Prihodki(zacetekMeseca, zacetekNaslednjega));
            lblPrihodkiPrejsnji.Text = Jezik.T("Prejšnji mesec: {0}", Oblika.Cena(StatistikaBaza.Prihodki(zacetekPrejsnjega, zacetekMeseca)));

            // Graf: zadnjih 14 dni, vključno z današnjim
            Dictionary<DateTime, int> obiski = StatistikaBaza.ObiskiPoDnevih(danes.AddDays(-(DniGrafa - 1)), danes.AddDays(1));
            chtObiski.Series[0].Points.Clear();
            NapolniGrafObiskov(obiski);

            // Os Y v celih korakih (1, 2, 3 ... ali 5, 10, 15 ...), nikoli 0,5
            int najvec = 0;
            foreach (int stevilo in obiski.Values)
                najvec = Math.Max(najvec, stevilo);
            chtObiski.ChartAreas[0].AxisY.Interval = Math.Max(1, Math.Ceiling(najvec / 6.0));

            PrikaziDanasnjeVadbe();
            PrikaziKmaluPotecejo();
        }

        
        //   V slovarju "obiski" so SAMO dnevi, ko je kdo prišel (ključ = dan, vrednost = število obiskov).
        //   Graf pa mora pokazati VSE dni – tudi tiste brez obiskov kot stolpec 0, sicer bi dnevi manjkali.
        //   Na dan brez obiskov je stolpec prazen (0), dan pa je še vedno napisan pod grafom.
        private void NapolniGrafObiskov(Dictionary<DateTime, int> obiski)
        {
            for (int i = DniGrafa - 1; i >= 0; i--)
            {
                DateTime dan = DateTime.Today.AddDays(-i);
                int stevilo;
                if (!obiski.TryGetValue(dan, out stevilo))
                    stevilo = 0;
                chtObiski.Series[0].Points.AddXY(dan.ToString("d. M."), stevilo);
            }

        }

        private void PrikaziDanasnjeVadbe()
        {
            dgvVadbe.Rows.Clear();
            foreach (TerminVadbe t in VadbeBaza.PreberiTermine(DateTime.Today, DateTime.Today.AddDays(1), false))
            {
                int indeks = dgvVadbe.Rows.Add(Oblika.Ura(t.Zacetek), t.Naziv, t.Prijavljenih + " / " + t.Kapaciteta);
                if (t.JePoln)
                    dgvVadbe.Rows[indeks].Cells[colZasedenost.Index].Style.ForeColor = Tema.Opozorilo;
            }
            if (dgvVadbe.Rows.Count == 0)
                dgvVadbe.Rows.Add("", Jezik.T("Danes ni vadb."), "");
        }

        // Aktivne članarine, ki potečejo v naslednjih 3 dneh in nimajo kupljenega podaljšanja
        // (receptor jih lahko ob prihodu opozori)
        private void PrikaziKmaluPotecejo()
        {
            HashSet<int> zPodaljsanjem = new HashSet<int>();
            foreach (Clanarina c in ClanarineBaza.PreberiClanarine("", "prihodnja"))
                zPodaljsanjem.Add(c.ClanId);

            List<Clanarina> potekajo = new List<Clanarina>();
            foreach (Clanarina c in ClanarineBaza.PreberiClanarine("", "aktivna"))
            {
                if (c.DatumDo.HasValue && ClanarinePravila.KmaluPotece(c.DatumDo.Value) && !zPodaljsanjem.Contains(c.ClanId))
                    potekajo.Add(c);
            }
            potekajo.Sort((a, b) => a.DatumDo.Value.CompareTo(b.DatumDo.Value));

            dgvPotekajo.Rows.Clear();
            foreach (Clanarina c in potekajo)
                dgvPotekajo.Rows.Add(c.ClanIme, ClanarinePravila.BesediloIzteka(c.DatumDo.Value));
            if (potekajo.Count == 0)
                dgvPotekajo.Rows.Add(Jezik.T("Ni takih članarin."), "");
        }
    }
}
