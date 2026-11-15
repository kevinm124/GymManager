namespace GymManager.Obrazci
{
    partial class RegistracijaObrazec
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlIzbrana = new GymManager.Kontrole.ZaobljenPanel();
            this.lblIzbranaCena = new System.Windows.Forms.Label();
            this.lblIzbranaVrsta = new System.Windows.Forms.Label();
            this.lblIzbranaNaslov = new System.Windows.Forms.Label();
            this.btnZavihekNov = new GymManager.Kontrole.ZeleniGumb();
            this.btnZavihekRacun = new GymManager.Kontrole.ZeleniGumb();
            this.pnlNovClan = new System.Windows.Forms.Panel();
            this.pnlKakoPoteka = new GymManager.Kontrole.ZaobljenPanel();
            this.lblKakoNaslov = new System.Windows.Forms.Label();
            this.lblOpomba = new System.Windows.Forms.Label();
            this.btnRegistracija = new GymManager.Kontrole.ZeleniGumb();
            this.lblSlikaOpis = new System.Windows.Forms.Label();
            this.btnIzberiSliko = new GymManager.Kontrole.ZeleniGumb();
            this.picProfilna = new System.Windows.Forms.PictureBox();
            this.cmbClanarina = new System.Windows.Forms.ComboBox();
            this.lblClanarina = new System.Windows.Forms.Label();
            this.txtGeslo2 = new System.Windows.Forms.TextBox();
            this.lblGeslo2 = new System.Windows.Forms.Label();
            this.txtGeslo = new System.Windows.Forms.TextBox();
            this.lblGeslo = new System.Windows.Forms.Label();
            this.nudVisina = new System.Windows.Forms.NumericUpDown();
            this.lblVisina = new System.Windows.Forms.Label();
            this.dtpDatumRojstva = new System.Windows.Forms.DateTimePicker();
            this.lblDatumRojstva = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPriimek = new System.Windows.Forms.TextBox();
            this.lblPriimek = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.lblIme = new System.Windows.Forms.Label();
            this.pnlZeImamRacun = new System.Windows.Forms.Panel();
            this.btnNaPrijavo = new GymManager.Kontrole.ZeleniGumb();
            this.lblRacunOpis = new System.Windows.Forms.Label();
            this.lblRacunNaslov = new System.Windows.Forms.Label();
            this.ofdSlika = new System.Windows.Forms.OpenFileDialog();
            this.pnlIzbrana.SuspendLayout();
            this.pnlNovClan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfilna)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).BeginInit();
            this.pnlZeImamRacun.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlIzbrana
            //
            this.pnlIzbrana.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlIzbrana.Controls.Add(this.lblIzbranaCena);
            this.pnlIzbrana.Controls.Add(this.lblIzbranaVrsta);
            this.pnlIzbrana.Controls.Add(this.lblIzbranaNaslov);
            this.pnlIzbrana.Location = new System.Drawing.Point(32, 24);
            this.pnlIzbrana.Name = "pnlIzbrana";
            this.pnlIzbrana.Padding = new System.Windows.Forms.Padding(16);
            this.pnlIzbrana.Polmer = 14;
            this.pnlIzbrana.Size = new System.Drawing.Size(536, 84);
            this.pnlIzbrana.TabIndex = 0;
            //
            // lblIzbranaCena
            //
            this.lblIzbranaCena.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIzbranaCena.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblIzbranaCena.Location = new System.Drawing.Point(316, 22);
            this.lblIzbranaCena.Name = "lblIzbranaCena";
            this.lblIzbranaCena.Size = new System.Drawing.Size(200, 40);
            this.lblIzbranaCena.TabIndex = 2;
            this.lblIzbranaCena.Tag = "poudarek";
            this.lblIzbranaCena.Text = "0,00 €";
            this.lblIzbranaCena.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblIzbranaVrsta
            //
            this.lblIzbranaVrsta.AutoSize = true;
            this.lblIzbranaVrsta.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblIzbranaVrsta.Location = new System.Drawing.Point(18, 38);
            this.lblIzbranaVrsta.Name = "lblIzbranaVrsta";
            this.lblIzbranaVrsta.Size = new System.Drawing.Size(80, 25);
            this.lblIzbranaVrsta.TabIndex = 1;
            this.lblIzbranaVrsta.Text = "(vrsta)";
            //
            // lblIzbranaNaslov
            //
            this.lblIzbranaNaslov.AutoSize = true;
            this.lblIzbranaNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblIzbranaNaslov.Name = "lblIzbranaNaslov";
            this.lblIzbranaNaslov.Size = new System.Drawing.Size(122, 19);
            this.lblIzbranaNaslov.TabIndex = 0;
            this.lblIzbranaNaslov.Tag = "sekundarno";
            this.lblIzbranaNaslov.Text = "Izbrana članarina";
            //
            // btnZavihekNov
            //
            this.btnZavihekNov.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZavihekNov.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZavihekNov.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnZavihekNov.Location = new System.Drawing.Point(32, 126);
            this.btnZavihekNov.Name = "btnZavihekNov";
            this.btnZavihekNov.Sekundarni = false;
            this.btnZavihekNov.Size = new System.Drawing.Size(264, 42);
            this.btnZavihekNov.TabIndex = 1;
            this.btnZavihekNov.Text = "Nov član";
            this.btnZavihekNov.Click += new System.EventHandler(this.btnZavihekNov_Click);
            //
            // btnZavihekRacun
            //
            this.btnZavihekRacun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZavihekRacun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZavihekRacun.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnZavihekRacun.Location = new System.Drawing.Point(304, 126);
            this.btnZavihekRacun.Name = "btnZavihekRacun";
            this.btnZavihekRacun.Sekundarni = true;
            this.btnZavihekRacun.Size = new System.Drawing.Size(264, 42);
            this.btnZavihekRacun.TabIndex = 2;
            this.btnZavihekRacun.Text = "Že imam račun";
            this.btnZavihekRacun.Click += new System.EventHandler(this.btnZavihekRacun_Click);
            //
            // pnlNovClan
            //
            this.pnlNovClan.Controls.Add(this.pnlKakoPoteka);
            this.pnlNovClan.Controls.Add(this.btnRegistracija);
            this.pnlNovClan.Controls.Add(this.lblSlikaOpis);
            this.pnlNovClan.Controls.Add(this.btnIzberiSliko);
            this.pnlNovClan.Controls.Add(this.picProfilna);
            this.pnlNovClan.Controls.Add(this.cmbClanarina);
            this.pnlNovClan.Controls.Add(this.lblClanarina);
            this.pnlNovClan.Controls.Add(this.txtGeslo2);
            this.pnlNovClan.Controls.Add(this.lblGeslo2);
            this.pnlNovClan.Controls.Add(this.txtGeslo);
            this.pnlNovClan.Controls.Add(this.lblGeslo);
            this.pnlNovClan.Controls.Add(this.nudVisina);
            this.pnlNovClan.Controls.Add(this.lblVisina);
            this.pnlNovClan.Controls.Add(this.dtpDatumRojstva);
            this.pnlNovClan.Controls.Add(this.lblDatumRojstva);
            this.pnlNovClan.Controls.Add(this.txtTelefon);
            this.pnlNovClan.Controls.Add(this.lblTelefon);
            this.pnlNovClan.Controls.Add(this.txtEmail);
            this.pnlNovClan.Controls.Add(this.lblEmail);
            this.pnlNovClan.Controls.Add(this.txtPriimek);
            this.pnlNovClan.Controls.Add(this.lblPriimek);
            this.pnlNovClan.Controls.Add(this.txtIme);
            this.pnlNovClan.Controls.Add(this.lblIme);
            this.pnlNovClan.Location = new System.Drawing.Point(32, 190);
            this.pnlNovClan.Name = "pnlNovClan";
            this.pnlNovClan.Size = new System.Drawing.Size(536, 610);
            this.pnlNovClan.TabIndex = 3;
            //
            // pnlKakoPoteka
            //
            this.pnlKakoPoteka.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKakoPoteka.Controls.Add(this.lblOpomba);
            this.pnlKakoPoteka.Controls.Add(this.lblKakoNaslov);
            this.pnlKakoPoteka.Location = new System.Drawing.Point(0, 492);
            this.pnlKakoPoteka.Name = "pnlKakoPoteka";
            this.pnlKakoPoteka.Padding = new System.Windows.Forms.Padding(16);
            this.pnlKakoPoteka.Polmer = 14;
            this.pnlKakoPoteka.Size = new System.Drawing.Size(536, 112);
            this.pnlKakoPoteka.TabIndex = 22;
            //
            // lblKakoNaslov
            //
            this.lblKakoNaslov.AutoSize = true;
            this.lblKakoNaslov.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblKakoNaslov.Location = new System.Drawing.Point(16, 12);
            this.lblKakoNaslov.Name = "lblKakoNaslov";
            this.lblKakoNaslov.Size = new System.Drawing.Size(96, 19);
            this.lblKakoNaslov.TabIndex = 0;
            this.lblKakoNaslov.Tag = "poudarek";
            this.lblKakoNaslov.Text = "Kako poteka?";
            //
            // lblOpomba
            //
            this.lblOpomba.AutoSize = true;
            this.lblOpomba.Location = new System.Drawing.Point(16, 36);
            this.lblOpomba.MaximumSize = new System.Drawing.Size(500, 0);
            this.lblOpomba.Name = "lblOpomba";
            this.lblOpomba.Size = new System.Drawing.Size(480, 57);
            this.lblOpomba.TabIndex = 1;
            this.lblOpomba.Tag = "sekundarno";
            this.lblOpomba.Text = "1. Ustvariš račun in izbereš članarino.\r\n2. Plačaš jo ob prvem obisku na recepciji (gotovina ali kartica).\r\n3. Članarina začne veljati na dan plačila.";
            //
            // btnRegistracija
            //
            this.btnRegistracija.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistracija.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistracija.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnRegistracija.Location = new System.Drawing.Point(0, 428);
            this.btnRegistracija.Name = "btnRegistracija";
            this.btnRegistracija.Sekundarni = false;
            this.btnRegistracija.Size = new System.Drawing.Size(536, 48);
            this.btnRegistracija.TabIndex = 21;
            this.btnRegistracija.Text = "Registriraj se";
            this.btnRegistracija.Click += new System.EventHandler(this.btnRegistracija_Click);
            //
            // lblSlikaOpis
            //
            this.lblSlikaOpis.AutoSize = true;
            this.lblSlikaOpis.Location = new System.Drawing.Point(272, 356);
            this.lblSlikaOpis.Name = "lblSlikaOpis";
            this.lblSlikaOpis.Size = new System.Drawing.Size(150, 19);
            this.lblSlikaOpis.TabIndex = 20;
            this.lblSlikaOpis.Tag = "sekundarno";
            this.lblSlikaOpis.Text = "Profilna slika (neobvezno)";
            //
            // btnIzberiSliko
            //
            this.btnIzberiSliko.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzberiSliko.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzberiSliko.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIzberiSliko.Location = new System.Drawing.Point(90, 346);
            this.btnIzberiSliko.Name = "btnIzberiSliko";
            this.btnIzberiSliko.Sekundarni = true;
            this.btnIzberiSliko.Size = new System.Drawing.Size(170, 40);
            this.btnIzberiSliko.TabIndex = 19;
            this.btnIzberiSliko.Text = "Izberi sliko";
            this.btnIzberiSliko.Click += new System.EventHandler(this.btnIzberiSliko_Click);
            //
            // picProfilna
            //
            this.picProfilna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(33)))));
            this.picProfilna.Location = new System.Drawing.Point(0, 330);
            this.picProfilna.Name = "picProfilna";
            this.picProfilna.Size = new System.Drawing.Size(72, 72);
            this.picProfilna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfilna.TabIndex = 18;
            this.picProfilna.TabStop = false;
            //
            // cmbClanarina
            //
            this.cmbClanarina.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClanarina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbClanarina.FormattingEnabled = true;
            this.cmbClanarina.Location = new System.Drawing.Point(0, 286);
            this.cmbClanarina.Name = "cmbClanarina";
            this.cmbClanarina.Size = new System.Drawing.Size(536, 25);
            this.cmbClanarina.TabIndex = 17;
            this.cmbClanarina.SelectedIndexChanged += new System.EventHandler(this.cmbClanarina_SelectedIndexChanged);
            //
            // lblClanarina
            //
            this.lblClanarina.AutoSize = true;
            this.lblClanarina.Location = new System.Drawing.Point(0, 264);
            this.lblClanarina.Name = "lblClanarina";
            this.lblClanarina.Size = new System.Drawing.Size(70, 19);
            this.lblClanarina.TabIndex = 16;
            this.lblClanarina.Text = "Članarina";
            //
            // txtGeslo2
            //
            this.txtGeslo2.Location = new System.Drawing.Point(278, 220);
            this.txtGeslo2.Name = "txtGeslo2";
            this.txtGeslo2.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo2.TabIndex = 15;
            this.txtGeslo2.UseSystemPasswordChar = true;
            //
            // lblGeslo2
            //
            this.lblGeslo2.AutoSize = true;
            this.lblGeslo2.Location = new System.Drawing.Point(278, 198);
            this.lblGeslo2.Name = "lblGeslo2";
            this.lblGeslo2.Size = new System.Drawing.Size(92, 19);
            this.lblGeslo2.TabIndex = 14;
            this.lblGeslo2.Text = "Ponovi geslo";
            //
            // txtGeslo
            //
            this.txtGeslo.Location = new System.Drawing.Point(0, 220);
            this.txtGeslo.Name = "txtGeslo";
            this.txtGeslo.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo.TabIndex = 13;
            this.txtGeslo.UseSystemPasswordChar = true;
            //
            // lblGeslo
            //
            this.lblGeslo.AutoSize = true;
            this.lblGeslo.Location = new System.Drawing.Point(0, 198);
            this.lblGeslo.Name = "lblGeslo";
            this.lblGeslo.Size = new System.Drawing.Size(166, 19);
            this.lblGeslo.TabIndex = 12;
            this.lblGeslo.Text = "Geslo (vsaj 6 znakov)";
            //
            // nudVisina
            //
            this.nudVisina.Location = new System.Drawing.Point(278, 154);
            this.nudVisina.Maximum = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.nudVisina.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudVisina.Name = "nudVisina";
            this.nudVisina.Size = new System.Drawing.Size(258, 25);
            this.nudVisina.TabIndex = 11;
            this.nudVisina.Value = new decimal(new int[] {
            175,
            0,
            0,
            0});
            //
            // lblVisina
            //
            this.lblVisina.AutoSize = true;
            this.lblVisina.Location = new System.Drawing.Point(278, 132);
            this.lblVisina.Name = "lblVisina";
            this.lblVisina.Size = new System.Drawing.Size(81, 19);
            this.lblVisina.TabIndex = 10;
            this.lblVisina.Text = "Višina (cm)";
            //
            // dtpDatumRojstva
            //
            this.dtpDatumRojstva.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatumRojstva.Location = new System.Drawing.Point(0, 154);
            this.dtpDatumRojstva.Name = "dtpDatumRojstva";
            this.dtpDatumRojstva.Size = new System.Drawing.Size(258, 25);
            this.dtpDatumRojstva.TabIndex = 9;
            //
            // lblDatumRojstva
            //
            this.lblDatumRojstva.AutoSize = true;
            this.lblDatumRojstva.Location = new System.Drawing.Point(0, 132);
            this.lblDatumRojstva.Name = "lblDatumRojstva";
            this.lblDatumRojstva.Size = new System.Drawing.Size(103, 19);
            this.lblDatumRojstva.TabIndex = 8;
            this.lblDatumRojstva.Text = "Datum rojstva";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(278, 88);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(258, 25);
            this.txtTelefon.TabIndex = 7;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(278, 66);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(57, 19);
            this.lblTelefon.TabIndex = 6;
            this.lblTelefon.Text = "Telefon";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(0, 88);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(258, 25);
            this.txtEmail.TabIndex = 5;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(0, 66);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(47, 19);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "E-mail";
            //
            // txtPriimek
            //
            this.txtPriimek.Location = new System.Drawing.Point(278, 22);
            this.txtPriimek.Name = "txtPriimek";
            this.txtPriimek.Size = new System.Drawing.Size(258, 25);
            this.txtPriimek.TabIndex = 3;
            //
            // lblPriimek
            //
            this.lblPriimek.AutoSize = true;
            this.lblPriimek.Location = new System.Drawing.Point(278, 0);
            this.lblPriimek.Name = "lblPriimek";
            this.lblPriimek.Size = new System.Drawing.Size(58, 19);
            this.lblPriimek.TabIndex = 2;
            this.lblPriimek.Text = "Priimek";
            //
            // txtIme
            //
            this.txtIme.Location = new System.Drawing.Point(0, 22);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(258, 25);
            this.txtIme.TabIndex = 1;
            //
            // lblIme
            //
            this.lblIme.AutoSize = true;
            this.lblIme.Location = new System.Drawing.Point(0, 0);
            this.lblIme.Name = "lblIme";
            this.lblIme.Size = new System.Drawing.Size(33, 19);
            this.lblIme.TabIndex = 0;
            this.lblIme.Text = "Ime";
            //
            // pnlZeImamRacun
            //
            this.pnlZeImamRacun.Controls.Add(this.btnNaPrijavo);
            this.pnlZeImamRacun.Controls.Add(this.lblRacunOpis);
            this.pnlZeImamRacun.Controls.Add(this.lblRacunNaslov);
            this.pnlZeImamRacun.Location = new System.Drawing.Point(32, 190);
            this.pnlZeImamRacun.Name = "pnlZeImamRacun";
            this.pnlZeImamRacun.Size = new System.Drawing.Size(536, 610);
            this.pnlZeImamRacun.TabIndex = 4;
            this.pnlZeImamRacun.Visible = false;
            //
            // btnNaPrijavo
            //
            this.btnNaPrijavo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNaPrijavo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNaPrijavo.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnNaPrijavo.Location = new System.Drawing.Point(0, 130);
            this.btnNaPrijavo.Name = "btnNaPrijavo";
            this.btnNaPrijavo.Sekundarni = false;
            this.btnNaPrijavo.Size = new System.Drawing.Size(536, 48);
            this.btnNaPrijavo.TabIndex = 2;
            this.btnNaPrijavo.Text = "Prijava";
            this.btnNaPrijavo.Click += new System.EventHandler(this.btnNaPrijavo_Click);
            //
            // lblRacunOpis
            //
            this.lblRacunOpis.AutoSize = true;
            this.lblRacunOpis.Location = new System.Drawing.Point(0, 56);
            this.lblRacunOpis.MaximumSize = new System.Drawing.Size(536, 0);
            this.lblRacunOpis.Name = "lblRacunOpis";
            this.lblRacunOpis.Size = new System.Drawing.Size(520, 38);
            this.lblRacunOpis.TabIndex = 1;
            this.lblRacunOpis.Tag = "sekundarno";
            this.lblRacunOpis.Text = "Prijavi se v svoj račun. Novo članarino ali podaljšanje uredi v profilu ali na recepciji.";
            //
            // lblRacunNaslov
            //
            this.lblRacunNaslov.AutoSize = true;
            this.lblRacunNaslov.Location = new System.Drawing.Point(0, 12);
            this.lblRacunNaslov.Name = "lblRacunNaslov";
            this.lblRacunNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblRacunNaslov.TabIndex = 0;
            this.lblRacunNaslov.Tag = "podnaslov";
            this.lblRacunNaslov.Text = "Že imaš račun?";
            //
            // ofdSlika
            //
            this.ofdSlika.Filter = "Slike|*.jpg;*.jpeg;*.png;*.bmp;*.jfif";
            //
            // RegistracijaObrazec
            //
            this.AcceptButton = this.btnRegistracija;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(600, 818);
            this.Controls.Add(this.pnlZeImamRacun);
            this.Controls.Add(this.pnlNovClan);
            this.Controls.Add(this.btnZavihekRacun);
            this.Controls.Add(this.btnZavihekNov);
            this.Controls.Add(this.pnlIzbrana);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegistracijaObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – nov član";
            this.pnlIzbrana.ResumeLayout(false);
            this.pnlIzbrana.PerformLayout();
            this.pnlNovClan.ResumeLayout(false);
            this.pnlNovClan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfilna)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).EndInit();
            this.pnlZeImamRacun.ResumeLayout(false);
            this.pnlZeImamRacun.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlIzbrana;
        private System.Windows.Forms.Label lblIzbranaNaslov;
        private System.Windows.Forms.Label lblIzbranaVrsta;
        private System.Windows.Forms.Label lblIzbranaCena;
        private GymManager.Kontrole.ZeleniGumb btnZavihekNov;
        private GymManager.Kontrole.ZeleniGumb btnZavihekRacun;
        private System.Windows.Forms.Panel pnlNovClan;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label lblPriimek;
        private System.Windows.Forms.TextBox txtPriimek;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblDatumRojstva;
        private System.Windows.Forms.DateTimePicker dtpDatumRojstva;
        private System.Windows.Forms.Label lblVisina;
        private System.Windows.Forms.NumericUpDown nudVisina;
        private System.Windows.Forms.Label lblGeslo;
        private System.Windows.Forms.TextBox txtGeslo;
        private System.Windows.Forms.Label lblGeslo2;
        private System.Windows.Forms.TextBox txtGeslo2;
        private System.Windows.Forms.Label lblClanarina;
        private System.Windows.Forms.ComboBox cmbClanarina;
        private System.Windows.Forms.PictureBox picProfilna;
        private GymManager.Kontrole.ZeleniGumb btnIzberiSliko;
        private System.Windows.Forms.Label lblSlikaOpis;
        private GymManager.Kontrole.ZeleniGumb btnRegistracija;
        private GymManager.Kontrole.ZaobljenPanel pnlKakoPoteka;
        private System.Windows.Forms.Label lblKakoNaslov;
        private System.Windows.Forms.Label lblOpomba;
        private System.Windows.Forms.Panel pnlZeImamRacun;
        private System.Windows.Forms.Label lblRacunNaslov;
        private System.Windows.Forms.Label lblRacunOpis;
        private GymManager.Kontrole.ZeleniGumb btnNaPrijavo;
        private System.Windows.Forms.OpenFileDialog ofdSlika;
    }
}
