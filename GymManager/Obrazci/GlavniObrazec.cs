using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GymManager.Baza;
using GymManager.Kontrole;
using GymManager.Pomocniki;

namespace GymManager.Obrazci
{
    // Glavno okno po prijavi: stranski meni levo, zgornja vrstica in osrednji panel.
    // Razdelki (Člani, Vadbe ...) so UserControli, ki se zamenjujejo v pnlVsebina,
    // zato se ne odpira kup oken.
    // Meni se sestavi glede na vlogo prijavljenega uporabnika (Pravice.LahkoOdpre).
    public partial class GlavniObrazec : Form
    {
        // true, če je uporabnik kliknil "Odjava" (PrijavaObrazec se takrat spet prikaže)
        public bool Odjava { get; private set; }

        private string trenutniRazdelek;

        // Naslovi razdelkov (prikažejo se v meniju in v zgornji vrstici)
        private static readonly Dictionary<string, string> nasloviRazdelkov = new Dictionary<string, string>
        {
            { "nadzorna_plosca", "Nadzorna plošča" },
            { "clani", "Člani" },
            { "clanarine", "Članarine" },
            { "cakajoca_placila", "Spletne registracije" },
            { "obiski", "Evidenca obiskov" },
            { "urnik", "Urnik vadb" },
            { "zaposleni", "Zaposleni" },
            { "cenik", "Cenik" },
            { "vrste_vadb", "Vrste vadb" },
            { "statistika", "Statistika" },
            { "nastavitve", "Nastavitve" },
            { "moj_profil", "Moj profil" },
            { "moja_clanarina", "Moja članarina" },
            { "moje_vadbe", "Vadbe" },
            { "moja_teza", "Moja teža" },
            { "moji_obiski", "Obiski" }
        };

        // V kateri fazi naredimo posamezen razdelek (dokler ga ni, se prikaže "v pripravi")
        private static readonly Dictionary<string, int> fazeRazdelkov = new Dictionary<string, int>
        {
            { "nadzorna_plosca", 8 }, { "clani", 4 }, { "clanarine", 4 }, { "cakajoca_placila", 4 },
            { "obiski", 6 }, { "urnik", 5 }, { "zaposleni", 4 }, { "cenik", 4 }, { "vrste_vadb", 5 },
            { "statistika", 8 }, { "nastavitve", 9 },
            { "moj_profil", 7 }, { "moja_clanarina", 7 }, { "moje_vadbe", 5 }, { "moja_teza", 7 },
            { "moji_obiski", 6 }
        };

        public GlavniObrazec()
        {
            InitializeComponent();

            Jezik.PrevediKontrole(this);
            NastaviDinamicnaBesedila();
            Tema.Uporabi(this);

            Jezik.JezikSpremenjen += Jezik_JezikSpremenjen;

            // Zaposleni začnejo na nadzorni plošči, član na svojem profilu
            if (Pravice.JeClan(Seja.Vloga))
                OdpriRazdelek("moj_profil");
            else
                OdpriRazdelek("nadzorna_plosca");

            // Opomnik se pokaže, ko je okno že na zaslonu (dogodek Shown)
            Shown += GlavniObrazec_Shown;
        }

        // Član dobi opomnik, če mu članarina poteče v naslednjih 3 dneh.
        // Če ima že kupljeno podaljšanje, je "konec" datum konca podaljšanja, zato opomnika ni.
        private void GlavniObrazec_Shown(object sender, EventArgs e)
        {
            if (!Pravice.JeClan(Seja.Vloga))
                return;

            try
            {
                DateTime? konec = ClanarineBaza.KonecVeljavneClanarine(Seja.Uporabnik.Id);
                if (konec.HasValue && ClanarinePravila.KmaluPotece(konec.Value))
                {
                    Sporocilo.Opozorilo(Jezik.T("{0}: tvoja članarina velja do {1}. Podaljšaš jo lahko na recepciji.",
                        ClanarinePravila.BesediloIzteka(konec.Value), Oblika.Datum(konec.Value)));
                }
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri branju iz baze:") + "\n" + ex.Message);
            }
        }

        // Slovensko ime vloge za prikaz (prevede ga Jezik.T)
        public static string ImeVloge(string vloga)
        {
            if (vloga == Pravice.Admin) return "Administrator";
            if (vloga == Pravice.Receptor) return "Receptor";
            if (vloga == Pravice.Clan) return "Član";
            return vloga;
        }

        private void NastaviDinamicnaBesedila()
        {
            lblLogoSimbol.Text = ""; // simbol srca s pulzom
            lblUporabnik.Text = Seja.Uporabnik.PolnoIme + "  ·  " + Jezik.T(ImeVloge(Seja.Vloga));
            btnJezik.Text = Jezik.JeAnglescina ? "SL" : "EN";
            Text = "GymManager – " + Jezik.T(ImeVloge(Seja.Vloga));
            ZgradiMeni();

            if (trenutniRazdelek != null)
                lblNaslovStrani.Text = Jezik.T(nasloviRazdelkov[trenutniRazdelek]);
        }

        // Sestavi stranski meni. Gumb se doda samo, če ga vloga sme odpreti.
        private void ZgradiMeni()
        {
            while (flpMeni.Controls.Count > 0)
                flpMeni.Controls[0].Dispose();

            // Zaposleni (admin in receptor)
            DodajMeni("nadzorna_plosca", "");
            DodajMeni("clani", "");
            DodajMeni("clanarine", "");
            DodajMeni("cakajoca_placila", "");
            DodajMeni("obiski", "");
            DodajMeni("urnik", "");

            // Samo admin
            DodajMeni("zaposleni", "");
            DodajMeni("cenik", "");
            DodajMeni("vrste_vadb", "");
            DodajMeni("statistika", "");
            DodajMeni("nastavitve", "");

            // Član
            DodajMeni("moj_profil", "");
            DodajMeni("moja_clanarina", "");
            DodajMeni("moje_vadbe", "");
            DodajMeni("moja_teza", "");
            DodajMeni("moji_obiski", "");
        }

        private void DodajMeni(string razdelek, string simbol)
        {
            // Gumba, do katerega vloga nima pravic, sploh ne prikažemo
            if (!Pravice.LahkoOdpre(Seja.Vloga, razdelek))
                return;

            MeniGumb gumb = new MeniGumb();
            gumb.Razdelek = razdelek;
            gumb.Simbol = simbol;
            gumb.Text = Jezik.T(nasloviRazdelkov[razdelek]);
            gumb.Aktiven = razdelek == trenutniRazdelek;
            gumb.Click += MeniGumb_Click;
            flpMeni.Controls.Add(gumb);
        }

        private void MeniGumb_Click(object sender, EventArgs e)
        {
            MeniGumb gumb = (MeniGumb)sender;
            OdpriRazdelek(gumb.Razdelek);
        }

        // Zamenja vsebino osrednjega panela
        private void OdpriRazdelek(string razdelek)
        {
            // Pravice preverimo še enkrat (ne zanašamo se samo na skrite gumbe)
            if (!Pravice.LahkoOdpre(Seja.Vloga, razdelek))
            {
                Sporocilo.Opozorilo(Jezik.T("Nimate pravic za ta razdelek."));
                return;
            }

            trenutniRazdelek = razdelek;
            lblNaslovStrani.Text = Jezik.T(nasloviRazdelkov[razdelek]);

            // Označi aktiven gumb v meniju
            foreach (Control c in flpMeni.Controls)
            {
                MeniGumb gumb = c as MeniGumb;
                if (gumb != null)
                    gumb.Aktiven = gumb.Razdelek == razdelek;
            }

            // Odstrani prejšnji razdelek in prikaži novega
            while (pnlVsebina.Controls.Count > 0)
                pnlVsebina.Controls[0].Dispose();

            UserControl vsebina = UstvariRazdelek(razdelek);
            vsebina.Dock = DockStyle.Fill;
            pnlVsebina.Controls.Add(vsebina);
            Tema.Uporabi(vsebina);
        }

        // Za vsak razdelek ustvari ustrezen UserControl.
        // Razdelki, ki jih še nismo naredili, pokažejo "Ta razdelek bomo naredili v fazi X".
        private UserControl UstvariRazdelek(string razdelek)
        {
            switch (razdelek)
            {
                case "clani": return new ClaniUC();
                case "clanarine": return new ClanarineUC();
                case "cakajoca_placila": return new CakajocaPlacilaUC();
                case "zaposleni": return new ZaposleniUC();
                case "cenik": return new CenikUC();
                case "moja_clanarina": return new MojaClanarinaUC();
                case "urnik": return new UrnikUC();
                case "vrste_vadb": return new VrsteVadbUC();
                case "moje_vadbe": return new MojeVadbeUC();
                case "obiski": return new EvidencaObiskovUC();
                case "moji_obiski": return new MojiObiskiUC();
                case "moj_profil": return new MojProfilUC();
                case "moja_teza": return new MojaTezaUC();
                case "nadzorna_plosca": return new NadzornaPloscaUC();
                case "statistika": return new StatistikaUC();
                case "nastavitve": return new NastavitveUC();
                default: return new RazdelekVPripravi(nasloviRazdelkov[razdelek], fazeRazdelkov[razdelek]);
            }
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            if (!Sporocilo.Vprasaj(Jezik.T("Ali se res želite odjaviti?")))
                return;

            Seja.Odjavi();
            Odjava = true;
            Close();
        }

        private void btnJezik_Click(object sender, EventArgs e)
        {
            string novJezik = Jezik.JeAnglescina ? Jezik.Slovenscina : Jezik.Anglescina;

            try
            {
                // Jezik si zapomnimo pri uporabniku, da ga ima ob naslednji prijavi
                UporabnikiBaza.ShraniJezik(Seja.Uporabnik.Id, novJezik);
                Seja.Uporabnik.Jezik = novJezik;
            }
            catch (Exception ex)
            {
                Sporocilo.Napaka(Jezik.T("Napaka pri shranjevanju nastavitve:") + "\n" + ex.Message);
            }

            Jezik.Nastavi(novJezik);
        }

        private void Jezik_JezikSpremenjen(object sender, EventArgs e)
        {
            Jezik.PrevediKontrole(this);
            NastaviDinamicnaBesedila();
            Tema.Uporabi(flpMeni);
            OdpriRazdelek(trenutniRazdelek); // razdelek se nariše znova v novem jeziku
        }

        private void GlavniObrazec_FormClosed(object sender, FormClosedEventArgs e)
        {
            Jezik.JezikSpremenjen -= Jezik_JezikSpremenjen;
        }
    }
}
