using System.Drawing;
using System.Windows.Forms;
using GymManager.Kontrole;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // ZAČASEN razdelek: prikaže se namesto razdelkov, ki jih še nismo naredili.
    // Ko naredimo pravi razdelek (npr. ClaniUC v fazi 4), ga v GlavniObrazec.UstvariRazdelek() zamenjamo.
    public class RazdelekVPripravi : UserControl
    {
        public RazdelekVPripravi(string naslov, int faza)
        {
            ZaobljenPanel kartica = new ZaobljenPanel
            {
                Location = new Point(0, 0),
                Size = new Size(560, 150)
            };

            Label lblNaslov = new Label
            {
                Text = Jezik.T(naslov),
                Tag = "podnaslov",
                AutoSize = true,
                Location = new Point(24, 24)
            };

            Label lblOpis = new Label
            {
                Text = Jezik.T("Ta razdelek bomo naredili v fazi {0}.", faza),
                Tag = "sekundarno",
                AutoSize = true,
                Location = new Point(26, 64)
            };

            Label lblVloga = new Label
            {
                Text = Jezik.T("Prijavljeni ste kot: {0}", Jezik.T(GlavniObrazec.ImeVloge(Seja.Vloga))),
                Tag = "poudarek",
                AutoSize = true,
                Location = new Point(26, 94)
            };

            kartica.Controls.Add(lblNaslov);
            kartica.Controls.Add(lblOpis);
            kartica.Controls.Add(lblVloga);
            Controls.Add(kartica);
        }
    }
}
