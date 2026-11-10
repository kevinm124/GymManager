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

        // Skrije prijavno okno in odpre glavno. Ko se glavno okno zapre:
        //   - pri odjavi se prijavno okno spet pokaže,
        //   - če ga uporabnik zapre z X, se program konča.
        private void OdpriGlavniObrazec()
        {
            GlavniObrazec glavni = new GlavniObrazec();

            glavni.FormClosed += (s, e) =>
            {
                if (glavni.Odjava)
                {
                    Jezik.PrevediKontrole(this); // uporabnik je morda zamenjal jezik
                    Show();
                }
                else
                {
                    Close();
                }
            };

            Hide();
            glavni.Show();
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
        // Če je vse pravilno, prijavi uporabnika in odpre glavno okno.
        private void btnPrijava_Click(object sender, EventArgs e)
        {
            // IsNullOrWhiteSpace ujame tudi polje, v katerem so samo presledki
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
                    OdpriGlavniObrazec();
                }
            }
            catch(Exception ex) {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }
    }
}
