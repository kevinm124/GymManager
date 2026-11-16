namespace GymManager.Obrazci
{
    partial class MojProfilUC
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlGlava = new GymManager.Kontrole.ZaobljenPanel();
            this.picProfil = new System.Windows.Forms.PictureBox();
            this.lblIme = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblClanOd = new System.Windows.Forms.Label();
            this.btnSlika = new GymManager.Kontrole.ZeleniGumb();
            this.btnOdstraniSliko = new GymManager.Kontrole.ZeleniGumb();
            this.pnlPodatki = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPodatkiNaslov = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblRojstvo = new System.Windows.Forms.Label();
            this.dtpRojstvo = new System.Windows.Forms.DateTimePicker();
            this.lblVisina = new System.Windows.Forms.Label();
            this.nudVisina = new System.Windows.Forms.NumericUpDown();
            this.lblVisinaNamig = new System.Windows.Forms.Label();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnGeslo = new GymManager.Kontrole.ZeleniGumb();
            this.pnlClanarina = new GymManager.Kontrole.ZaobljenPanel();
            this.lblClanarinaNaslov = new System.Windows.Forms.Label();
            this.lblVrsta = new System.Windows.Forms.Label();
            this.lblVeljaDo = new System.Windows.Forms.Label();
            this.pnlNapredekOzadje = new System.Windows.Forms.Panel();
            this.pnlNapredek = new System.Windows.Forms.Panel();
            this.pnlTeza = new GymManager.Kontrole.ZaobljenPanel();
            this.lblTezaNaslov = new System.Windows.Forms.Label();
            this.lblTeza = new System.Windows.Forms.Label();
            this.lblItm = new System.Windows.Forms.Label();
            this.lblTezaNamig = new System.Windows.Forms.Label();
            this.ofdSlika = new System.Windows.Forms.OpenFileDialog();
            this.pnlGlava.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfil)).BeginInit();
            this.pnlPodatki.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).BeginInit();
            this.pnlClanarina.SuspendLayout();
            this.pnlNapredekOzadje.SuspendLayout();
            this.pnlTeza.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlGlava
            //
            this.pnlGlava.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlGlava.Controls.Add(this.picProfil);
            this.pnlGlava.Controls.Add(this.lblIme);
            this.pnlGlava.Controls.Add(this.lblEmail);
            this.pnlGlava.Controls.Add(this.lblClanOd);
            this.pnlGlava.Controls.Add(this.btnSlika);
            this.pnlGlava.Controls.Add(this.btnOdstraniSliko);
            this.pnlGlava.Location = new System.Drawing.Point(0, 0);
            this.pnlGlava.Name = "pnlGlava";
            this.pnlGlava.Polmer = 14;
            this.pnlGlava.Size = new System.Drawing.Size(960, 150);
            this.pnlGlava.TabIndex = 0;
            //
            // picProfil
            //
            this.picProfil.BackColor = System.Drawing.Color.Transparent;
            this.picProfil.Location = new System.Drawing.Point(24, 20);
            this.picProfil.Name = "picProfil";
            this.picProfil.Size = new System.Drawing.Size(110, 110);
            this.picProfil.TabIndex = 0;
            this.picProfil.TabStop = false;
            //
            // lblIme
            //
            this.lblIme.AutoSize = true;
            this.lblIme.Location = new System.Drawing.Point(156, 30);
            this.lblIme.Name = "lblIme";
            this.lblIme.Size = new System.Drawing.Size(48, 19);
            this.lblIme.TabIndex = 1;
            this.lblIme.Tag = "naslov";
            this.lblIme.Text = "(ime)";
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(158, 76);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(60, 19);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Tag = "sekundarno";
            this.lblEmail.Text = "(e-mail)";
            //
            // lblClanOd
            //
            this.lblClanOd.AutoSize = true;
            this.lblClanOd.Location = new System.Drawing.Point(158, 100);
            this.lblClanOd.Name = "lblClanOd";
            this.lblClanOd.Size = new System.Drawing.Size(70, 19);
            this.lblClanOd.TabIndex = 3;
            this.lblClanOd.Tag = "sekundarno";
            this.lblClanOd.Text = "(član od)";
            //
            // btnSlika
            //
            this.btnSlika.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSlika.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlika.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSlika.Location = new System.Drawing.Point(764, 28);
            this.btnSlika.Name = "btnSlika";
            this.btnSlika.Sekundarni = true;
            this.btnSlika.Size = new System.Drawing.Size(172, 42);
            this.btnSlika.TabIndex = 4;
            this.btnSlika.Text = "Spremeni sliko";
            this.btnSlika.Click += new System.EventHandler(this.btnSlika_Click);
            //
            // btnOdstraniSliko
            //
            this.btnOdstraniSliko.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdstraniSliko.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdstraniSliko.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdstraniSliko.Location = new System.Drawing.Point(764, 80);
            this.btnOdstraniSliko.Name = "btnOdstraniSliko";
            this.btnOdstraniSliko.Sekundarni = true;
            this.btnOdstraniSliko.Size = new System.Drawing.Size(172, 42);
            this.btnOdstraniSliko.TabIndex = 5;
            this.btnOdstraniSliko.Text = "Odstrani sliko";
            this.btnOdstraniSliko.Click += new System.EventHandler(this.btnOdstraniSliko_Click);
            //
            // pnlPodatki
            //
            this.pnlPodatki.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlPodatki.Controls.Add(this.lblPodatkiNaslov);
            this.pnlPodatki.Controls.Add(this.lblTelefon);
            this.pnlPodatki.Controls.Add(this.txtTelefon);
            this.pnlPodatki.Controls.Add(this.lblRojstvo);
            this.pnlPodatki.Controls.Add(this.dtpRojstvo);
            this.pnlPodatki.Controls.Add(this.lblVisina);
            this.pnlPodatki.Controls.Add(this.nudVisina);
            this.pnlPodatki.Controls.Add(this.lblVisinaNamig);
            this.pnlPodatki.Controls.Add(this.btnShrani);
            this.pnlPodatki.Controls.Add(this.btnGeslo);
            this.pnlPodatki.Location = new System.Drawing.Point(0, 166);
            this.pnlPodatki.Name = "pnlPodatki";
            this.pnlPodatki.Polmer = 14;
            this.pnlPodatki.Size = new System.Drawing.Size(540, 330);
            this.pnlPodatki.TabIndex = 1;
            //
            // lblPodatkiNaslov
            //
            this.lblPodatkiNaslov.AutoSize = true;
            this.lblPodatkiNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblPodatkiNaslov.Name = "lblPodatkiNaslov";
            this.lblPodatkiNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblPodatkiNaslov.TabIndex = 0;
            this.lblPodatkiNaslov.Tag = "podnaslov";
            this.lblPodatkiNaslov.Text = "Osebni podatki";
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(22, 62);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(55, 19);
            this.lblTelefon.TabIndex = 1;
            this.lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(24, 86);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(492, 25);
            this.txtTelefon.TabIndex = 2;
            //
            // lblRojstvo
            //
            this.lblRojstvo.AutoSize = true;
            this.lblRojstvo.Location = new System.Drawing.Point(22, 124);
            this.lblRojstvo.Name = "lblRojstvo";
            this.lblRojstvo.Size = new System.Drawing.Size(100, 19);
            this.lblRojstvo.TabIndex = 3;
            this.lblRojstvo.Text = "Datum rojstva";
            //
            // dtpRojstvo
            //
            this.dtpRojstvo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRojstvo.Location = new System.Drawing.Point(24, 148);
            this.dtpRojstvo.Name = "dtpRojstvo";
            this.dtpRojstvo.ShowCheckBox = true;
            this.dtpRojstvo.Size = new System.Drawing.Size(240, 25);
            this.dtpRojstvo.TabIndex = 4;
            //
            // lblVisina
            //
            this.lblVisina.AutoSize = true;
            this.lblVisina.Location = new System.Drawing.Point(22, 186);
            this.lblVisina.Name = "lblVisina";
            this.lblVisina.Size = new System.Drawing.Size(80, 19);
            this.lblVisina.TabIndex = 5;
            this.lblVisina.Text = "Višina (cm)";
            //
            // nudVisina
            //
            this.nudVisina.Location = new System.Drawing.Point(24, 210);
            this.nudVisina.Maximum = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.nudVisina.Name = "nudVisina";
            this.nudVisina.Size = new System.Drawing.Size(120, 25);
            this.nudVisina.TabIndex = 6;
            //
            // lblVisinaNamig
            //
            this.lblVisinaNamig.AutoSize = true;
            this.lblVisinaNamig.Location = new System.Drawing.Point(152, 212);
            this.lblVisinaNamig.Name = "lblVisinaNamig";
            this.lblVisinaNamig.Size = new System.Drawing.Size(250, 19);
            this.lblVisinaNamig.TabIndex = 7;
            this.lblVisinaNamig.Tag = "sekundarno";
            this.lblVisinaNamig.Text = "0 = ni vpisano. Rabi se za izračun ITM.";
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnShrani.Location = new System.Drawing.Point(24, 262);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(200, 42);
            this.btnShrani.TabIndex = 8;
            this.btnShrani.Text = "Shrani podatke";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnGeslo
            //
            this.btnGeslo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeslo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeslo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnGeslo.Location = new System.Drawing.Point(236, 262);
            this.btnGeslo.Name = "btnGeslo";
            this.btnGeslo.Sekundarni = true;
            this.btnGeslo.Size = new System.Drawing.Size(200, 42);
            this.btnGeslo.TabIndex = 9;
            this.btnGeslo.Text = "Spremeni geslo";
            this.btnGeslo.Click += new System.EventHandler(this.btnGeslo_Click);
            //
            // pnlClanarina
            //
            this.pnlClanarina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlClanarina.Controls.Add(this.lblClanarinaNaslov);
            this.pnlClanarina.Controls.Add(this.lblVrsta);
            this.pnlClanarina.Controls.Add(this.lblVeljaDo);
            this.pnlClanarina.Controls.Add(this.pnlNapredekOzadje);
            this.pnlClanarina.Location = new System.Drawing.Point(556, 166);
            this.pnlClanarina.Name = "pnlClanarina";
            this.pnlClanarina.Polmer = 14;
            this.pnlClanarina.Size = new System.Drawing.Size(404, 150);
            this.pnlClanarina.TabIndex = 2;
            //
            // lblClanarinaNaslov
            //
            this.lblClanarinaNaslov.AutoSize = true;
            this.lblClanarinaNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblClanarinaNaslov.Name = "lblClanarinaNaslov";
            this.lblClanarinaNaslov.Size = new System.Drawing.Size(70, 19);
            this.lblClanarinaNaslov.TabIndex = 0;
            this.lblClanarinaNaslov.Tag = "sekundarno";
            this.lblClanarinaNaslov.Text = "Članarina";
            //
            // lblVrsta
            //
            this.lblVrsta.AutoSize = true;
            this.lblVrsta.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblVrsta.Location = new System.Drawing.Point(16, 42);
            this.lblVrsta.Name = "lblVrsta";
            this.lblVrsta.Size = new System.Drawing.Size(80, 32);
            this.lblVrsta.TabIndex = 1;
            this.lblVrsta.Text = "(vrsta)";
            //
            // lblVeljaDo
            //
            this.lblVeljaDo.AutoSize = true;
            this.lblVeljaDo.Location = new System.Drawing.Point(20, 84);
            this.lblVeljaDo.Name = "lblVeljaDo";
            this.lblVeljaDo.Size = new System.Drawing.Size(80, 19);
            this.lblVeljaDo.TabIndex = 2;
            this.lblVeljaDo.Tag = "sekundarno";
            this.lblVeljaDo.Text = "(velja do)";
            //
            // pnlNapredekOzadje
            //
            this.pnlNapredekOzadje.Controls.Add(this.pnlNapredek);
            this.pnlNapredekOzadje.Location = new System.Drawing.Point(22, 118);
            this.pnlNapredekOzadje.Name = "pnlNapredekOzadje";
            this.pnlNapredekOzadje.Size = new System.Drawing.Size(360, 8);
            this.pnlNapredekOzadje.TabIndex = 3;
            //
            // pnlNapredek
            //
            this.pnlNapredek.Location = new System.Drawing.Point(0, 0);
            this.pnlNapredek.Name = "pnlNapredek";
            this.pnlNapredek.Size = new System.Drawing.Size(180, 8);
            this.pnlNapredek.TabIndex = 0;
            //
            // pnlTeza
            //
            this.pnlTeza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTeza.Controls.Add(this.lblTezaNaslov);
            this.pnlTeza.Controls.Add(this.lblTeza);
            this.pnlTeza.Controls.Add(this.lblItm);
            this.pnlTeza.Controls.Add(this.lblTezaNamig);
            this.pnlTeza.Location = new System.Drawing.Point(556, 332);
            this.pnlTeza.Name = "pnlTeza";
            this.pnlTeza.Polmer = 14;
            this.pnlTeza.Size = new System.Drawing.Size(404, 164);
            this.pnlTeza.TabIndex = 3;
            //
            // lblTezaNaslov
            //
            this.lblTezaNaslov.AutoSize = true;
            this.lblTezaNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblTezaNaslov.Name = "lblTezaNaslov";
            this.lblTezaNaslov.Size = new System.Drawing.Size(90, 19);
            this.lblTezaNaslov.TabIndex = 0;
            this.lblTezaNaslov.Tag = "sekundarno";
            this.lblTezaNaslov.Text = "Trenutna teža";
            //
            // lblTeza
            //
            this.lblTeza.AutoSize = true;
            this.lblTeza.Font = new System.Drawing.Font("Segoe UI Semibold", 28F);
            this.lblTeza.Location = new System.Drawing.Point(14, 42);
            this.lblTeza.Name = "lblTeza";
            this.lblTeza.Size = new System.Drawing.Size(42, 51);
            this.lblTeza.TabIndex = 1;
            this.lblTeza.Tag = "poudarek";
            this.lblTeza.Text = "–";
            //
            // lblItm
            //
            this.lblItm.AutoSize = true;
            this.lblItm.Location = new System.Drawing.Point(20, 102);
            this.lblItm.Name = "lblItm";
            this.lblItm.Size = new System.Drawing.Size(50, 19);
            this.lblItm.TabIndex = 2;
            this.lblItm.Text = "(ITM)";
            //
            // lblTezaNamig
            //
            this.lblTezaNamig.AutoSize = true;
            this.lblTezaNamig.Location = new System.Drawing.Point(20, 128);
            this.lblTezaNamig.Name = "lblTezaNamig";
            this.lblTezaNamig.Size = new System.Drawing.Size(250, 19);
            this.lblTezaNamig.TabIndex = 3;
            this.lblTezaNamig.Tag = "sekundarno";
            this.lblTezaNamig.Text = "Nove vnose dodaš v razdelku Moja teža.";
            //
            // ofdSlika
            //
            this.ofdSlika.Filter = "Slike|*.jpg;*.jpeg;*.png;*.bmp;*.jfif";
            //
            // MojProfilUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlGlava);
            this.Controls.Add(this.pnlPodatki);
            this.Controls.Add(this.pnlClanarina);
            this.Controls.Add(this.pnlTeza);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "MojProfilUC";
            this.Size = new System.Drawing.Size(960, 640);
            this.pnlGlava.ResumeLayout(false);
            this.pnlGlava.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfil)).EndInit();
            this.pnlPodatki.ResumeLayout(false);
            this.pnlPodatki.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).EndInit();
            this.pnlClanarina.ResumeLayout(false);
            this.pnlClanarina.PerformLayout();
            this.pnlNapredekOzadje.ResumeLayout(false);
            this.pnlTeza.ResumeLayout(false);
            this.pnlTeza.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlGlava;
        private System.Windows.Forms.PictureBox picProfil;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblClanOd;
        private GymManager.Kontrole.ZeleniGumb btnSlika;
        private GymManager.Kontrole.ZeleniGumb btnOdstraniSliko;
        private GymManager.Kontrole.ZaobljenPanel pnlPodatki;
        private System.Windows.Forms.Label lblPodatkiNaslov;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblRojstvo;
        private System.Windows.Forms.DateTimePicker dtpRojstvo;
        private System.Windows.Forms.Label lblVisina;
        private System.Windows.Forms.NumericUpDown nudVisina;
        private System.Windows.Forms.Label lblVisinaNamig;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnGeslo;
        private GymManager.Kontrole.ZaobljenPanel pnlClanarina;
        private System.Windows.Forms.Label lblClanarinaNaslov;
        private System.Windows.Forms.Label lblVrsta;
        private System.Windows.Forms.Label lblVeljaDo;
        private System.Windows.Forms.Panel pnlNapredekOzadje;
        private System.Windows.Forms.Panel pnlNapredek;
        private GymManager.Kontrole.ZaobljenPanel pnlTeza;
        private System.Windows.Forms.Label lblTezaNaslov;
        private System.Windows.Forms.Label lblTeza;
        private System.Windows.Forms.Label lblItm;
        private System.Windows.Forms.Label lblTezaNamig;
        private System.Windows.Forms.OpenFileDialog ofdSlika;
    }
}
