using System.Windows.Forms;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Majhno okno za vpis gesla (npr. za izhod iz kiosk načina)
    public partial class GesloObrazec : Form
    {
        public string Geslo
        {
            get { return txtGeslo.Text; }
        }

        public GesloObrazec()
        {
            InitializeComponent();
            Jezik.PrevediKontrole(this);
            Tema.Uporabi(this);
        }
    }
}
