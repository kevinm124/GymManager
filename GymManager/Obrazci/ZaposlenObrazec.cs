using System;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Dodajanje ali urejanje zaposlenega (samo admin).
    // Zaščita: admin ne more sam sebi odvzeti vloge ali deaktivirati računa,
    // in vedno mora ostati vsaj en aktiven admin (sicer se nihče ne bi mogel več prijaviti kot admin).
    public partial class ZaposlenObrazec : Form
    {
        private readonly Uporabnik zaposlen; // null pri novem

        public ZaposlenObrazec(int? id)
        {
            InitializeComponent();

            cmbVloga.SelectedIndex = 0;

            if (id.HasValue)
            {
                zaposlen = UporabnikiBaza.PoisciPoId(id.Value);
                txtIme.Text = zaposlen.Ime;
                txtPriimek.Text = zaposlen.Priimek;
                txtEmail.Text = zaposlen.Email;
                txtTelefon.Text = zaposlen.Telefon;
                cmbVloga.SelectedIndex = zaposlen.Vloga == Pravice.Admin ? 1 : 0;
                chkAktiven.Checked = zaposlen.Aktiven;

                // Svoje vloge in aktivnosti si admin ne more spremeniti
                bool jazSam = zaposlen.Id == Seja.Uporabnik.Id;
                cmbVloga.Enabled = !jazSam;
                chkAktiven.Enabled = !jazSam;
            }

            Jezik.PrevediKontrole(this);
            lblNaslov.Text = zaposlen == null ? Jezik.T("Nov zaposleni") : Jezik.T("Uredi zaposlenega");
            lblGeslo.Text = zaposlen == null ? Jezik.T("Geslo (vsaj 6 znakov)") : Jezik.T("Novo geslo (neobvezno)");
            Tema.Uporabi(this);
        }

        private bool PreveriVnos()
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text) || string.IsNullOrWhiteSpace(txtPriimek.Text)
                || string.IsNullOrWhiteSpace(txtEmail.Text))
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

            bool gesloVpisano = txtGeslo.Text != "" || txtGeslo2.Text != "";
            if (zaposlen == null || gesloVpisano)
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

            string novaVloga = cmbVloga.SelectedIndex == 1 ? Pravice.Admin : Pravice.Receptor;

            try
            {
                // Zadnjemu aktivnemu adminu ne smemo odvzeti vloge ali ga deaktivirati
                if (zaposlen != null && zaposlen.Vloga == Pravice.Admin && zaposlen.Aktiven
                    && (novaVloga != Pravice.Admin || !chkAktiven.Checked)
                    && UporabnikiBaza.SteviloAktivnihAdminov() <= 1)
                {
                    Sporocilo.Opozorilo(Jezik.T("To je zadnji aktivni administrator. Vsaj en administrator mora ostati."));
                    return;
                }

                string email = txtEmail.Text.Trim();
                bool emailSpremenjen = zaposlen == null || !string.Equals(zaposlen.Email, email, StringComparison.OrdinalIgnoreCase);
                if (emailSpremenjen && UporabnikiBaza.EmailZeObstaja(email))
                {
                    Sporocilo.Opozorilo(Jezik.T("Uporabnik s tem e-mailom že obstaja."));
                    txtEmail.Focus();
                    return;
                }

                Uporabnik u = zaposlen ?? new Uporabnik { Jezik = Jezik.Trenutni };
                u.Ime = txtIme.Text.Trim();
                u.Priimek = txtPriimek.Text.Trim();
                u.Email = email;
                u.Telefon = txtTelefon.Text.Trim();
                u.Vloga = novaVloga;
                u.Aktiven = chkAktiven.Checked;

                if (zaposlen == null)
                {
                    UporabnikiBaza.DodajUporabnika(u, txtGeslo.Text);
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
