using System;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Dodajanje novega člana (clanId = null) ali urejanje obstoječega.
    // Pri urejanju je geslo neobvezno: če ga receptor vpiše, se članu nastavi novo geslo.
    public partial class ClanObrazec : Form
    {
        private readonly Uporabnik clan;   // null pri novem članu
        private string potSlike;           // relativna pot trenutne slike v bazi
        private string novaSlika;          // pot do na novo izbrane datoteke (še ni kopirana)

        public ClanObrazec(int? clanId)
        {
            InitializeComponent();

            dtpDatumRojstva.MaxDate = DateTime.Today;
            dtpDatumRojstva.Value = DateTime.Today.AddYears(-25);

            if (clanId.HasValue)
            {
                clan = UporabnikiBaza.PoisciPoId(clanId.Value);
                NapolniPolja();
            }

            Jezik.PrevediKontrole(this);

            // Besedila, ki so odvisna od tega, ali dodajamo ali urejamo (po prevajanju!)
            lblNaslov.Text = clan == null ? Jezik.T("Nov član") : Jezik.T("Uredi člana");
            lblGeslo.Text = clan == null ? Jezik.T("Geslo (vsaj 6 znakov)") : Jezik.T("Novo geslo (neobvezno)");

            Tema.Uporabi(this);
        }

        private void NapolniPolja()
        {
            txtIme.Text = clan.Ime;
            txtPriimek.Text = clan.Priimek;
            txtEmail.Text = clan.Email;
            txtTelefon.Text = clan.Telefon;
            if (clan.DatumRojstva.HasValue && clan.DatumRojstva.Value <= dtpDatumRojstva.MaxDate)
                dtpDatumRojstva.Value = clan.DatumRojstva.Value;
            if (clan.VisinaCm.HasValue)
                nudVisina.Value = Math.Max(nudVisina.Minimum, Math.Min(nudVisina.Maximum, clan.VisinaCm.Value));
            chkAktiven.Checked = clan.Aktiven;

            potSlike = clan.PotSlike;
            picProfilna.Image = SlikePomocnik.NaloziSliko(SlikePomocnik.PolnaPot(potSlike));
        }

        private void btnIzberiSliko_Click(object sender, EventArgs e)
        {
            if (ofdSlika.ShowDialog(this) != DialogResult.OK)
                return;

            novaSlika = ofdSlika.FileName;
            picProfilna.Image = SlikePomocnik.NaloziSliko(novaSlika);
        }

        private void btnOdstraniSliko_Click(object sender, EventArgs e)
        {
            novaSlika = null;
            potSlike = null;
            picProfilna.Image = null;
        }

        private bool PreveriVnos()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text) || string.IsNullOrWhiteSpace(txtPriimek.Text)
                || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                Sporocilo.Opozorilo(Jezik.T("Izpolnite vsa obvezna polja."));
                txtIme.Focus();
                return false;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                Sporocilo.Opozorilo(Jezik.T("Vpišite veljaven e-mail naslov."));
                txtEmail.Focus();
                return false;
            }

            // Pri novem članu je geslo obvezno, pri urejanju samo, če ga vpišemo
            bool gesloVpisano = txtGeslo.Text != "" || txtGeslo2.Text != "";
            if (clan == null || gesloVpisano)
            {
                if (txtGeslo.Text.Length < 6)
                {
                    Sporocilo.Opozorilo(Jezik.T("Geslo mora imeti vsaj 6 znakov."));
                    txtGeslo.Focus();
                    return false;
                }
                if (txtGeslo.Text != txtGeslo2.Text)
                {
                    Sporocilo.Opozorilo(Jezik.T("Gesli se ne ujemata."));
                    txtGeslo2.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnShrani_Click(object sender, EventArgs e)
        {
            if (!PreveriVnos())
                return;

            try
            {
                string email = txtEmail.Text.Trim();

                // E-mail mora biti unikaten (pri urejanju samo, če ga spremenimo)
                bool emailSpremenjen = clan == null || !string.Equals(clan.Email, email, StringComparison.OrdinalIgnoreCase);
                if (emailSpremenjen && UporabnikiBaza.EmailZeObstaja(email))
                {
                    Sporocilo.Opozorilo(Jezik.T("Uporabnik s tem e-mailom že obstaja."));
                    txtEmail.Focus();
                    return;
                }

                if (novaSlika != null)
                    potSlike = SlikePomocnik.KopirajVMapo(novaSlika, "Profilne");

                Uporabnik u = clan ?? new Uporabnik { Vloga = Pravice.Clan, Jezik = Jezik.Trenutni };
                u.Ime = txtIme.Text.Trim();
                u.Priimek = txtPriimek.Text.Trim();
                u.Email = email;
                u.Telefon = txtTelefon.Text.Trim();
                u.DatumRojstva = dtpDatumRojstva.Value.Date;
                u.VisinaCm = (int)nudVisina.Value;
                u.PotSlike = potSlike;
                u.Aktiven = chkAktiven.Checked;

                if (clan == null)
                {
                    UporabnikiBaza.DodajUporabnika(u, txtGeslo.Text);
                    Sporocilo.Info(Jezik.T("Član je dodan. Članarino mu prodate z gumbom \"Prodaj članarino\"."));
                }
                else
                {
                    UporabnikiBaza.PosodobiUporabnika(u);
                    if (txtGeslo.Text != "")
                        UporabnikiBaza.NastaviGeslo(u.Id, txtGeslo.Text);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
