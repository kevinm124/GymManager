using System;
using System.Windows.Forms;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Prijavno okno. Kontrole (polja, gumb) dodaš sam v Designerju.
    public partial class PrijavaObrazec : Form
    {
        public PrijavaObrazec()
        {
            InitializeComponent();

            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);

            Jezik.JezikSpremenjen += Jezik_JezikSpremenjen;
        }

        // Od faze 3 se prijava odpre kot dialog z začetne strani (ShowDialog).
        // Ko je prijava uspešna, okno zapremo z rezultatom OK,
        // ZacetniObrazec pa nato odpre glavno okno.
        private void ZakljuciPrijavo()
        {
            DialogResult = DialogResult.OK;
        }

        private void Jezik_JezikSpremenjen(object sender, EventArgs e)
        {
            Jezik.PrevediKontrole(this);
        }

        private void PrijavaObrazec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Jezik.JezikSpremenjen -= Jezik_JezikSpremenjen;
        }

        // Gumb "Prijava": preveri vnos, nato e-mail in geslo v bazi.
        // Če je vse pravilno, prijavi uporabnika in zapre okno (glavno okno odpre ZacetniObrazec).
        private void btnPrijava_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtGeslo.Text)) {
                Sporocilo.Opozorilo(Jezik.T("Vpišite e-mail in geslo."));
                return;
            }

            try{
                Uporabnik uporabnik = PrijavaPomocnik.PreveriPrijavo(txtEmail.Text, txtGeslo.Text);

                if (uporabnik == null)
                {
                    Sporocilo.Napaka(Jezik.T("Napačen e-mail ali geslo."));
                    txtGeslo.Text = string.Empty;
                    return;
                }
                else
                {
                    Seja.Prijavi(uporabnik);
                    ZakljuciPrijavo();
                }
            }
            catch(Exception ex) {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Prijava s telefonom: okno s QR kodo. Ko telefon potrdi prijavo, prijavimo tega uporabnika
        // (isti potek kot pri navadni prijavi).
        private void btnTelefon_Click(object sender, EventArgs e)
        {
            using (TelefonPrijavaObrazec okno = new TelefonPrijavaObrazec())
            {
                if (okno.ShowDialog(this) != DialogResult.OK)
                    return;

                Seja.Prijavi(okno.Prijavljen);
                ZakljuciPrijavo();
            }
        }
    }
}
