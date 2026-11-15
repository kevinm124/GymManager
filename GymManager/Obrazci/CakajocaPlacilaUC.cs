using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Razdelek "Čakajoča plačila": člani, ki so se registrirali na začetni strani.
    // Receptor prejme plačilo na recepciji in ga potrdi -> članarina postane aktivna od danes.
    public partial class CakajocaPlacilaUC : UserControl
    {
        public CakajocaPlacilaUC()
        {
            InitializeComponent();

            cmbNacin.SelectedIndex = 0;
            Jezik.PrevediKontrole(this);
            NaloziCakajoce();
        }

        private void NaloziCakajoce()
        {
            try
            {
                List<Clanarina> cakajoce = ClanarineBaza.PreberiCakajoce();

                dgvCakajoce.Rows.Clear();
                foreach (Clanarina c in cakajoce)
                {
                    int indeks = dgvCakajoce.Rows.Add(
                        c.ClanIme,
                        c.ClanEmail,
                        Jezik.T(c.VrstaNaziv),
                        Oblika.Cena(c.Cena),
                        c.Registriran.HasValue ? Oblika.Datum(c.Registriran.Value) : "–");
                    dgvCakajoce.Rows[indeks].Tag = c;
                }

                lblStevilo.Text = cakajoce.Count == 0
                    ? Jezik.T("Ni čakajočih plačil.")
                    : Jezik.T("Čakajočih plačil: {0}", cakajoce.Count);
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        private Clanarina IzbranaClanarina()
        {
            Clanarina c = dgvCakajoce.CurrentRow == null ? null : dgvCakajoce.CurrentRow.Tag as Clanarina;
            if (c == null)
                Sporocilo.Opozorilo(Jezik.T("Najprej izberite člana v tabeli."));
            return c;
        }

        private void btnPotrdi_Click(object sender, EventArgs e)
        {
            Clanarina c = IzbranaClanarina();
            if (c == null)
                return;

            string nacin = cmbNacin.SelectedIndex == 1 ? "kartica" : "gotovina";

            string vprasanje = Jezik.T("Ali ste prejeli plačilo {0} ({1}) od člana {2}?",
                Oblika.Cena(c.Cena), StatusPomocnik.ImeNacina(nacin), c.ClanIme);
            if (!Sporocilo.Vprasaj(vprasanje))
                return;

            try
            {
                DateTime od, @do;
                ClanarineBaza.PotrdiPlacilo(c.Id, nacin, Seja.Uporabnik.Id, out od, out @do);
                Sporocilo.Info(Jezik.T("Plačilo je potrjeno. Članarina velja od {0} do {1}.", Oblika.Datum(od), Oblika.Datum(@do)));
                NaloziCakajoce();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }

        private void btnPreklici_Click(object sender, EventArgs e)
        {
            Clanarina c = IzbranaClanarina();
            if (c == null)
                return;

            if (!Sporocilo.Vprasaj(Jezik.T("Ali res želite preklicati čakajočo članarino člana {0}?", c.ClanIme)))
                return;

            try
            {
                ClanarineBaza.PrekliciClanarino(c.Id);
                NaloziCakajoce();
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
