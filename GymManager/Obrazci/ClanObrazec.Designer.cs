namespace GymManager.Obrazci
{
    partial class ClanObrazec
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
            this.lblNaslov = new System.Windows.Forms.Label();
            this.picProfilna = new System.Windows.Forms.PictureBox();
            this.btnIzberiSliko = new GymManager.Kontrole.ZeleniGumb();
            this.btnOdstraniSliko = new GymManager.Kontrole.ZeleniGumb();
            this.lblSlikaOpis = new System.Windows.Forms.Label();
            this.lblIme = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.lblPriimek = new System.Windows.Forms.Label();
            this.txtPriimek = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblDatumRojstva = new System.Windows.Forms.Label();
            this.dtpDatumRojstva = new System.Windows.Forms.DateTimePicker();
            this.lblVisina = new System.Windows.Forms.Label();
            this.nudVisina = new System.Windows.Forms.NumericUpDown();
            this.lblGeslo = new System.Windows.Forms.Label();
            this.txtGeslo = new System.Windows.Forms.TextBox();
            this.lblGeslo2 = new System.Windows.Forms.Label();
            this.txtGeslo2 = new System.Windows.Forms.TextBox();
            this.chkAktiven = new System.Windows.Forms.CheckBox();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.ofdSlika = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.picProfilna)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).BeginInit();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(70, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Nov član";
            //
            // picProfilna
            //
            this.picProfilna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(33)))));
            this.picProfilna.Location = new System.Drawing.Point(32, 66);
            this.picProfilna.Name = "picProfilna";
            this.picProfilna.Size = new System.Drawing.Size(88, 88);
            this.picProfilna.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfilna.TabIndex = 1;
            this.picProfilna.TabStop = false;
            //
            // btnIzberiSliko
            //
            this.btnIzberiSliko.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzberiSliko.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzberiSliko.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIzberiSliko.Location = new System.Drawing.Point(138, 76);
            this.btnIzberiSliko.Name = "btnIzberiSliko";
            this.btnIzberiSliko.Sekundarni = true;
            this.btnIzberiSliko.Size = new System.Drawing.Size(150, 38);
            this.btnIzberiSliko.TabIndex = 2;
            this.btnIzberiSliko.Text = "Izberi sliko";
            this.btnIzberiSliko.Click += new System.EventHandler(this.btnIzberiSliko_Click);
            //
            // btnOdstraniSliko
            //
            this.btnOdstraniSliko.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdstraniSliko.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdstraniSliko.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdstraniSliko.Location = new System.Drawing.Point(296, 76);
            this.btnOdstraniSliko.Name = "btnOdstraniSliko";
            this.btnOdstraniSliko.Sekundarni = true;
            this.btnOdstraniSliko.Size = new System.Drawing.Size(150, 38);
            this.btnOdstraniSliko.TabIndex = 3;
            this.btnOdstraniSliko.Text = "Odstrani sliko";
            this.btnOdstraniSliko.Click += new System.EventHandler(this.btnOdstraniSliko_Click);
            //
            // lblSlikaOpis
            //
            this.lblSlikaOpis.AutoSize = true;
            this.lblSlikaOpis.Location = new System.Drawing.Point(138, 124);
            this.lblSlikaOpis.Name = "lblSlikaOpis";
            this.lblSlikaOpis.Size = new System.Drawing.Size(174, 19);
            this.lblSlikaOpis.TabIndex = 4;
            this.lblSlikaOpis.Tag = "sekundarno";
            this.lblSlikaOpis.Text = "Profilna slika (neobvezno)";
            //
            // lblIme
            //
            this.lblIme.AutoSize = true;
            this.lblIme.Location = new System.Drawing.Point(30, 176);
            this.lblIme.Name = "lblIme";
            this.lblIme.Size = new System.Drawing.Size(33, 19);
            this.lblIme.TabIndex = 5;
            this.lblIme.Text = "Ime";
            //
            // txtIme
            //
            this.txtIme.Location = new System.Drawing.Point(32, 198);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(258, 25);
            this.txtIme.TabIndex = 6;
            //
            // lblPriimek
            //
            this.lblPriimek.AutoSize = true;
            this.lblPriimek.Location = new System.Drawing.Point(308, 176);
            this.lblPriimek.Name = "lblPriimek";
            this.lblPriimek.Size = new System.Drawing.Size(58, 19);
            this.lblPriimek.TabIndex = 7;
            this.lblPriimek.Text = "Priimek";
            //
            // txtPriimek
            //
            this.txtPriimek.Location = new System.Drawing.Point(310, 198);
            this.txtPriimek.Name = "txtPriimek";
            this.txtPriimek.Size = new System.Drawing.Size(258, 25);
            this.txtPriimek.TabIndex = 8;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 242);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(47, 19);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "E-mail";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(32, 264);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(258, 25);
            this.txtEmail.TabIndex = 10;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(308, 242);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(57, 19);
            this.lblTelefon.TabIndex = 11;
            this.lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(310, 264);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(258, 25);
            this.txtTelefon.TabIndex = 12;
            //
            // lblDatumRojstva
            //
            this.lblDatumRojstva.AutoSize = true;
            this.lblDatumRojstva.Location = new System.Drawing.Point(30, 308);
            this.lblDatumRojstva.Name = "lblDatumRojstva";
            this.lblDatumRojstva.Size = new System.Drawing.Size(103, 19);
            this.lblDatumRojstva.TabIndex = 13;
            this.lblDatumRojstva.Text = "Datum rojstva";
            //
            // dtpDatumRojstva
            //
            this.dtpDatumRojstva.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatumRojstva.Location = new System.Drawing.Point(32, 330);
            this.dtpDatumRojstva.Name = "dtpDatumRojstva";
            this.dtpDatumRojstva.Size = new System.Drawing.Size(258, 25);
            this.dtpDatumRojstva.TabIndex = 14;
            //
            // lblVisina
            //
            this.lblVisina.AutoSize = true;
            this.lblVisina.Location = new System.Drawing.Point(308, 308);
            this.lblVisina.Name = "lblVisina";
            this.lblVisina.Size = new System.Drawing.Size(81, 19);
            this.lblVisina.TabIndex = 15;
            this.lblVisina.Text = "Višina (cm)";
            //
            // nudVisina
            //
            this.nudVisina.Location = new System.Drawing.Point(310, 330);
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
            this.nudVisina.TabIndex = 16;
            this.nudVisina.Value = new decimal(new int[] {
            175,
            0,
            0,
            0});
            //
            // lblGeslo
            //
            this.lblGeslo.AutoSize = true;
            this.lblGeslo.Location = new System.Drawing.Point(30, 374);
            this.lblGeslo.Name = "lblGeslo";
            this.lblGeslo.Size = new System.Drawing.Size(150, 19);
            this.lblGeslo.TabIndex = 17;
            this.lblGeslo.Text = "Geslo (vsaj 6 znakov)";
            //
            // txtGeslo
            //
            this.txtGeslo.Location = new System.Drawing.Point(32, 396);
            this.txtGeslo.Name = "txtGeslo";
            this.txtGeslo.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo.TabIndex = 18;
            this.txtGeslo.UseSystemPasswordChar = true;
            //
            // lblGeslo2
            //
            this.lblGeslo2.AutoSize = true;
            this.lblGeslo2.Location = new System.Drawing.Point(308, 374);
            this.lblGeslo2.Name = "lblGeslo2";
            this.lblGeslo2.Size = new System.Drawing.Size(92, 19);
            this.lblGeslo2.TabIndex = 19;
            this.lblGeslo2.Text = "Ponovi geslo";
            //
            // txtGeslo2
            //
            this.txtGeslo2.Location = new System.Drawing.Point(310, 396);
            this.txtGeslo2.Name = "txtGeslo2";
            this.txtGeslo2.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo2.TabIndex = 20;
            this.txtGeslo2.UseSystemPasswordChar = true;
            //
            // chkAktiven
            //
            this.chkAktiven.AutoSize = true;
            this.chkAktiven.Checked = true;
            this.chkAktiven.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktiven.Location = new System.Drawing.Point(32, 442);
            this.chkAktiven.Name = "chkAktiven";
            this.chkAktiven.Size = new System.Drawing.Size(266, 23);
            this.chkAktiven.TabIndex = 21;
            this.chkAktiven.Text = "Račun je aktiven (član se lahko prijavi)";
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnShrani.Location = new System.Drawing.Point(32, 492);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(258, 46);
            this.btnShrani.TabIndex = 22;
            this.btnShrani.Text = "Shrani";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnPreklici.Location = new System.Drawing.Point(310, 492);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(258, 46);
            this.btnPreklici.TabIndex = 23;
            this.btnPreklici.Text = "Prekliči";
            //
            // ofdSlika
            //
            this.ofdSlika.Filter = "Slike|*.jpg;*.jpeg;*.png;*.bmp;*.jfif";
            //
            // ClanObrazec
            //
            this.AcceptButton = this.btnShrani;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(600, 566);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.picProfilna);
            this.Controls.Add(this.btnIzberiSliko);
            this.Controls.Add(this.btnOdstraniSliko);
            this.Controls.Add(this.lblSlikaOpis);
            this.Controls.Add(this.lblIme);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.lblPriimek);
            this.Controls.Add(this.txtPriimek);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblDatumRojstva);
            this.Controls.Add(this.dtpDatumRojstva);
            this.Controls.Add(this.lblVisina);
            this.Controls.Add(this.nudVisina);
            this.Controls.Add(this.lblGeslo);
            this.Controls.Add(this.txtGeslo);
            this.Controls.Add(this.lblGeslo2);
            this.Controls.Add(this.txtGeslo2);
            this.Controls.Add(this.chkAktiven);
            this.Controls.Add(this.btnShrani);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClanObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – član";
            ((System.ComponentModel.ISupportInitialize)(this.picProfilna)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVisina)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.PictureBox picProfilna;
        private GymManager.Kontrole.ZeleniGumb btnIzberiSliko;
        private GymManager.Kontrole.ZeleniGumb btnOdstraniSliko;
        private System.Windows.Forms.Label lblSlikaOpis;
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
        private System.Windows.Forms.CheckBox chkAktiven;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
        private System.Windows.Forms.OpenFileDialog ofdSlika;
    }
}
