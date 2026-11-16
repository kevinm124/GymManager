using System;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Član si sam spremeni geslo: najprej mora vpisati trenutno geslo (da ga ne more spremeniti
    // nekdo, ki je le sedel za odklenjenim računalnikom), nato dvakrat novo.
    public partial class SpremembaGeslaObrazec : Form
    {
        public SpremembaGeslaObrazec()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
        }

        private void btnPotrdi_Click(object sender, EventArgs e)
        {
            if (!BCrypt.Net.BCrypt.Verify(txtStaro.Text, Seja.Uporabnik.GesloHash))
            {
                Sporocilo.Opozorilo(Jezik.T("Trenutno geslo ni pravilno."));
                txtStaro.Clear();
                txtStaro.Focus();
                return;
            }
            if (txtNovo.Text.Length < 6)
            {
                Sporocilo.Opozorilo(Jezik.T("Geslo mora imeti vsaj 6 znakov."));
                return;
            }
            if (txtNovo.Text != txtPonovi.Text)
            {
                Sporocilo.Opozorilo(Jezik.T("Gesli se ne ujemata."));
                return;
            }

            try
            {
                UporabnikiBaza.NastaviGeslo(Seja.Uporabnik.Id, txtNovo.Text);
                Seja.Uporabnik.GesloHash = UporabnikiBaza.PoisciPoId(Seja.Uporabnik.Id).GesloHash;
                Sporocilo.Info(Jezik.T("Geslo je spremenjeno."));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju:") + "\n" + ex.Message);
            }
        }
    }
}
