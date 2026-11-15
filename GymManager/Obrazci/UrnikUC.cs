using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Urnik vadb" (receptor in admin): tedenski koledar terminov (UrnikKontrola),
    // dodajanje, urejanje in odpoved terminov.
    //   - klik na termin ga izbere, dvoklik ga odpre za urejanje
    //   - dvoklik na prazno mesto doda nov termin ob tisti uri
    public partial class UrnikUC : UserControl
    {
        // Ponedeljek tedna, ki ga trenutno gledamo
        private DateTime ponedeljek = VadbeBaza.PonedeljekTedna(DateTime.Today);

        public UrnikUC()
        {
            InitializeComponent();

            urnik.TerminDvoklik += urnik_TerminDvoklik;
            urnik.PraznoDvoklik += urnik_PraznoDvoklik;

            Jezik.PrevediKontrole(this);
            NaloziTeden();
        }

        private void NaloziTeden()
        {
            lblTeden.Text = Oblika.Datum(ponedeljek) + "  –  " + Oblika.Datum(ponedeljek.AddDays(6));

            try
            {
                List<TerminVadbe> termini = VadbeBaza.PreberiTermine(ponedeljek, ponedeljek.AddDays(7), true);
                urnik.Nastavi(ponedeljek, termini);
                lblStevilo.Text = Jezik.T("Terminov v tednu: {0}", termini.Count)
                    + "   ·   " + Jezik.T("Dvoklik na prazno mesto doda termin, dvoklik na termin ga odpre.");
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private TerminVadbe IzbraniTermin()
        {
            if (urnik.Izbrani == null)
                Sporocilo.Opozorilo(Jezik.T("Najprej kliknite termin v urniku."));
            return urnik.Izbrani;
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

        // Nov termin z gumbom: jutri ob 18:00 (ali ponedeljek izbranega tedna, če gledamo naprej)
        private void btnDodaj_Click(object sender, EventArgs e)
        {
            DateTime dan = ponedeljek > DateTime.Today ? ponedeljek : DateTime.Today.AddDays(1);
            DodajTermin(dan.AddHours(18));
        }

        // Nov termin z dvoklikom na prazno mesto: dan in ura, kamor je uporabnik kliknil
        private void urnik_PraznoDvoklik(object sender, DateTime zacetek)
        {
            if (zacetek <= DateTime.Now)
            {
                Sporocilo.Opozorilo(Jezik.T("Termin mora biti v prihodnosti."));
                return;
            }
            DodajTermin(zacetek);
        }

        private void DodajTermin(DateTime zacetek)
        {
            using (TerminObrazec obrazec = new TerminObrazec(null, zacetek))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziTeden();
            }
        }

        private void btnUredi_Click(object sender, EventArgs e)
        {
            UrediIzbranega();
        }

        private void urnik_TerminDvoklik(object sender, EventArgs e)
        {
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

            using (TerminObrazec obrazec = new TerminObrazec(t, t.Zacetek))
            {
                if (obrazec.ShowDialog(FindForm()) == DialogResult.OK)
                    NaloziTeden();
            }
        }

        // Seznam prijavljenih na izbrani termin (receptor lahko prijavi ali odjavi člana)
        private void btnPrijavljeni_Click(object sender, EventArgs e)
        {
            TerminVadbe t = IzbraniTermin();
            if (t == null)
                return;

            using (PrijavljeniObrazec obrazec = new PrijavljeniObrazec(t))
            {
                obrazec.ShowDialog(FindForm());
            }
            NaloziTeden(); // zasedenost se je morda spremenila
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
