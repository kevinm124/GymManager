using System;
using System.Drawing;
using System.Windows.Forms;
using GymManager.Modeli;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Okno s QR kodo za prijavo s telefonom.
    // Vsako sekundo preveri, ali je telefon že potrdil prijavo (PrijavaSTelefonomServis.PreveriPotrditev).
    // Ko jo, se okno zapre z rezultatom OK in v lastnosti Prijavljen vrne uporabnika.
    public partial class TelefonPrijavaObrazec : Form
    {
        private string ip;          // lokalni IP računalnika (npr. 192.168.1.23)
        private string zeton;       // žeton trenutne QR kode
        private DateTime veljaDo;   // do kdaj velja trenutna QR koda

        public Uporabnik Prijavljen { get; private set; }

        public TelefonPrijavaObrazec()
        {
            InitializeComponent();

            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
        }

        private void TelefonPrijavaObrazec_Load(object sender, EventArgs e)
        {
            ip = MrezaPomocnik.LokalniIp();
            if (ip == null)
            {
                PrikaziNapako(Jezik.T("Računalnik ni povezan v omrežje. Poveži ga na Wi-Fi ali hotspot telefona."));
                return;
            }

            try
            {
                // Ob prvem zagonu Windows tu vpraša za dovoljenje v požarnem zidu
                SpletniStreznik.Zazeni();
                NovaKoda();
            }
            catch (Exception ex)
            {
                PrikaziNapako(ex.Message);
            }
        }

        private void NovaKoda()
        {
            zeton = PrijavaSTelefonomServis.NovZeton();
            veljaDo = DateTime.Now.AddSeconds(PrijavaSTelefonomServis.VeljavnostSekund);

            string naslov = "http://" + ip + ":" + SpletniStreznik.Vrata + "/prijava?zeton=" + zeton;

            Image stara = picQr.Image;
            picQr.Image = QrPomocnik.UstvariQr(naslov, 8);
            if (stara != null)
                stara.Dispose();

            picQr.Visible = true;
            lblOdstevanje.ForeColor = Tema.Poudarek;
            lblNaslovStreznika.Text = "http://" + ip + ":" + SpletniStreznik.Vrata;
            OsveziOdstevanje();
            tmrPreveri.Start();
        }

        // Odštevanje pod QR kodo, npr. "Koda velja še 1:45" (105 s = 105 / 60 minut in 105 % 60 sekund)
        private void OsveziOdstevanje()
        {
            int sekunde = (int)Math.Ceiling((veljaDo - DateTime.Now).TotalSeconds);
            if (sekunde < 0) {
                sekunde = 0;
            }
            int min = sekunde / 60;
            int sek = sekunde % 60;
            lblOdstevanje.Text = Jezik.T("Koda velja še {0}:{1:00}", min, sek);
        }

        private void tmrPreveri_Tick(object sender, EventArgs e)
        {
            OsveziOdstevanje();

            if (DateTime.Now > veljaDo)
            {
                // Koda je potekla: skrijemo jo, da je nihče ne skenira zaman
                tmrPreveri.Stop();
                picQr.Visible = false;
                lblOdstevanje.Text = Jezik.T("Koda je potekla. Klikni Nova koda.");
                return;
            }

            try
            {
                Uporabnik uporabnik = PrijavaSTelefonomServis.PreveriPotrditev(zeton);
                if (uporabnik != null)
                {
                    tmrPreveri.Stop();
                    Prijavljen = uporabnik;
                    DialogResult = DialogResult.OK;
                }
            }
            catch (Exception)
            {
                // baza je za trenutek zaklenjena (telefon ravno piše vanjo) – poskusimo čez sekundo
            }
        }

        private void btnNovaKoda_Click(object sender, EventArgs e)
        {
            if (ip == null || !SpletniStreznik.Tece)
            {
                TelefonPrijavaObrazec_Load(sender, e);
                return;
            }

            try
            {
                NovaKoda();
            }
            catch (Exception ex)
            {
                PrikaziNapako(ex.Message);
            }
        }

        private void PrikaziNapako(string besedilo)
        {
            tmrPreveri.Stop();
            picQr.Visible = false;
            lblOdstevanje.Text = Jezik.T("Prijava s telefonom ni na voljo");
            lblOdstevanje.ForeColor = Tema.Napaka;
            lblNaslovStreznika.Text = besedilo;
        }

        private void TelefonPrijavaObrazec_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrPreveri.Stop();

            Image slika = picQr.Image;
            picQr.Image = null;
            if (slika != null)
                slika.Dispose();
        }
    }
}
