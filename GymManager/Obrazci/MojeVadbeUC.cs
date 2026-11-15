using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Vadbe" (član): tedenski koledar vseh vadb.
    // Vadbe, na katere je član prijavljen, imajo zelen rob in kljukico.
    // Klik na vadbo + "Prijavi se" / "Odjavi se" (ali dvoklik na vadbo).
    public partial class MojeVadbeUC : UserControl
    {
        private DateTime ponedeljek = VadbeBaza.PonedeljekTedna(DateTime.Today);

        public MojeVadbeUC()
        {
            InitializeComponent();
            urnik.TerminDvoklik += urnik_TerminDvoklik;

            Jezik.PrevediKontrole(this);
            NaloziTeden();
        }

        private int ClanId
        {
            get { return Seja.Uporabnik.Id; }
        }

        private void NaloziTeden()
        {
            lblTeden.Text = Oblika.Datum(ponedeljek) + "  –  " + Oblika.Datum(ponedeljek.AddDays(6));

            try
            {
                List<TerminVadbe> termini = VadbeBaza.PreberiTermine(ponedeljek, ponedeljek.AddDays(7), true);
                urnik.Oznaceni = VadbeBaza.PrijavljeniTermini(ClanId, ponedeljek, ponedeljek.AddDays(7));
                urnik.Nastavi(ponedeljek, termini);

                // Spodaj: koliko vadb ima ta teden in ali ima članarino
                if (!ClanarineBaza.VeljaNaDan(ClanId, DateTime.Today) && ClanarineBaza.KonecVeljavneClanarine(ClanId) == null)
                    lblInfo.Text = Jezik.T("Za prijavo na vadbe potrebuješ veljavno članarino. Kupiš jo lahko na recepciji.");
                else
                    lblInfo.Text = Jezik.T("Prijavljen si na {0} vadb ta teden.", urnik.Oznaceni.Count)
                        + "   ·   " + Jezik.T("Klikni vadbo in izberi Prijavi se ali Odjavi se (ali dvoklikni vadbo).");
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

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            TerminVadbe t = IzbraniTermin();
            if (t != null)
                Prijavi(t);
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            TerminVadbe t = IzbraniTermin();
            if (t != null)
                Odjavi(t);
        }

        // Dvoklik: če je član prijavljen, ga odjavi, sicer prijavi
        private void urnik_TerminDvoklik(object sender, EventArgs e)
        {
            TerminVadbe t = urnik.Izbrani;
            if (t == null)
                return;

            if (urnik.Oznaceni.Contains(t.Id))
                Odjavi(t);
            else
                Prijavi(t);
        }

        private void Prijavi(TerminVadbe t)
        {
            try
            {
                string napaka = PrijavaNaVadbo.PreveriPrijavo(t, ClanId);
                if (napaka != null)
                {
                    Sporocilo.Opozorilo(napaka);
                    return;
                }

                string vprasanje = Jezik.T("Prijavim te na vadbo {0} ({1} ob {2})?", t.Naziv, Oblika.Datum(t.Zacetek), Oblika.Ura(t.Zacetek));
                if (!Sporocilo.Vprasaj(vprasanje))
                    return;

                VadbeBaza.Prijavi(t.Id, ClanId);
                NaloziTeden();
            }
            catch (InvalidOperationException ex)
            {
                // Npr. zadnje mesto je medtem zasedel nekdo drug
                Sporocilo.Opozorilo(ex.Message);
                NaloziTeden();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void Odjavi(TerminVadbe t)
        {
            try
            {
                string napaka = PrijavaNaVadbo.PreveriOdjavo(t, ClanId);
                if (napaka != null)
                {
                    Sporocilo.Opozorilo(napaka);
                    return;
                }

                string vprasanje = Jezik.T("Odjavim te z vadbe {0} ({1} ob {2})?", t.Naziv, Oblika.Datum(t.Zacetek), Oblika.Ura(t.Zacetek));
                if (!Sporocilo.Vprasaj(vprasanje))
                    return;

                VadbeBaza.Odjavi(t.Id, ClanId);
                NaloziTeden();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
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
    }
}
