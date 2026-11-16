namespace GymManager.Obrazci
{
    partial class EvidencaObiskovUC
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
            this.pnlLevo = new GymManager.Kontrole.ZaobljenPanel();
            this.lblIskanje = new System.Windows.Forms.Label();
            this.txtIskanje = new System.Windows.Forms.TextBox();
            this.lblNamig = new System.Windows.Forms.Label();
            this.dgvZadetki = new System.Windows.Forms.DataGridView();
            this.colZId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPrazno = new System.Windows.Forms.Label();
            this.pnlRezultat = new System.Windows.Forms.Panel();
            this.picClan = new System.Windows.Forms.PictureBox();
            this.lblClanIme = new System.Windows.Forms.Label();
            this.lblClanPodatki = new System.Windows.Forms.Label();
            this.lblClanarina = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnPrihod = new GymManager.Kontrole.ZeleniGumb();
            this.btnOdhod = new GymManager.Kontrole.ZeleniGumb();
            this.pnlDesno = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPrisotni = new System.Windows.Forms.Label();
            this.lblStPrisotnih = new System.Windows.Forms.Label();
            this.dgvPrisotni = new System.Windows.Forms.DataGridView();
            this.colPSlika = new System.Windows.Forms.DataGridViewImageColumn();
            this.colPIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPPrihod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPCas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOdhodIzbranega = new GymManager.Kontrole.ZeleniGumb();
            this.btnZgodovina = new GymManager.Kontrole.ZeleniGumb();
            this.btnKiosk = new GymManager.Kontrole.ZeleniGumb();
            this.pnlLevo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZadetki)).BeginInit();
            this.pnlRezultat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClan)).BeginInit();
            this.pnlStatus.SuspendLayout();
            this.pnlDesno.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisotni)).BeginInit();
            this.SuspendLayout();
            //
            // pnlLevo
            //
            this.pnlLevo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlLevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlLevo.Controls.Add(this.lblIskanje);
            this.pnlLevo.Controls.Add(this.txtIskanje);
            this.pnlLevo.Controls.Add(this.lblNamig);
            this.pnlLevo.Controls.Add(this.dgvZadetki);
            this.pnlLevo.Controls.Add(this.lblPrazno);
            this.pnlLevo.Controls.Add(this.pnlRezultat);
            this.pnlLevo.Location = new System.Drawing.Point(0, 0);
            this.pnlLevo.Name = "pnlLevo";
            this.pnlLevo.Padding = new System.Windows.Forms.Padding(16);
            this.pnlLevo.Polmer = 14;
            this.pnlLevo.Size = new System.Drawing.Size(640, 640);
            this.pnlLevo.TabIndex = 0;
            //
            // lblIskanje
            //
            this.lblIskanje.AutoSize = true;
            this.lblIskanje.Location = new System.Drawing.Point(22, 18);
            this.lblIskanje.Name = "lblIskanje";
            this.lblIskanje.Size = new System.Drawing.Size(100, 19);
            this.lblIskanje.TabIndex = 0;
            this.lblIskanje.Tag = "podnaslov";
            this.lblIskanje.Text = "Poišči člana";
            //
            // txtIskanje
            //
            this.txtIskanje.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIskanje.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.txtIskanje.Location = new System.Drawing.Point(24, 56);
            this.txtIskanje.Name = "txtIskanje";
            this.txtIskanje.Size = new System.Drawing.Size(592, 34);
            this.txtIskanje.TabIndex = 1;
            this.txtIskanje.TextChanged += new System.EventHandler(this.txtIskanje_TextChanged);
            this.txtIskanje.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtIskanje_KeyDown);
            //
            // lblNamig
            //
            this.lblNamig.AutoSize = true;
            this.lblNamig.Location = new System.Drawing.Point(24, 98);
            this.lblNamig.Name = "lblNamig";
            this.lblNamig.Size = new System.Drawing.Size(360, 19);
            this.lblNamig.TabIndex = 2;
            this.lblNamig.Tag = "sekundarno";
            this.lblNamig.Text = "Vpiši ime, e-mail ali ID člana ali skeniraj QR kodo. Enter izbere prvega zadetka.";
            //
            // dgvZadetki
            //
            this.dgvZadetki.AllowUserToAddRows = false;
            this.dgvZadetki.AllowUserToDeleteRows = false;
            this.dgvZadetki.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvZadetki.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colZId,
            this.colZIme,
            this.colZEmail});
            this.dgvZadetki.Location = new System.Drawing.Point(24, 126);
            this.dgvZadetki.MultiSelect = false;
            this.dgvZadetki.Name = "dgvZadetki";
            this.dgvZadetki.ReadOnly = true;
            this.dgvZadetki.RowHeadersVisible = false;
            this.dgvZadetki.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZadetki.Size = new System.Drawing.Size(592, 150);
            this.dgvZadetki.TabIndex = 3;
            this.dgvZadetki.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvZadetki_CellClick);
            //
            // colZId
            //
            this.colZId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colZId.HeaderText = "ID";
            this.colZId.Name = "colZId";
            this.colZId.ReadOnly = true;
            this.colZId.Width = 60;
            //
            // colZIme
            //
            this.colZIme.HeaderText = "Ime in priimek";
            this.colZIme.Name = "colZIme";
            this.colZIme.ReadOnly = true;
            //
            // colZEmail
            //
            this.colZEmail.HeaderText = "E-mail";
            this.colZEmail.Name = "colZEmail";
            this.colZEmail.ReadOnly = true;
            //
            // lblPrazno
            //
            this.lblPrazno.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrazno.Location = new System.Drawing.Point(24, 300);
            this.lblPrazno.Name = "lblPrazno";
            this.lblPrazno.Size = new System.Drawing.Size(592, 120);
            this.lblPrazno.TabIndex = 4;
            this.lblPrazno.Tag = "sekundarno";
            this.lblPrazno.Text = "Poišči člana, da vidiš, ali lahko vstopi.";
            this.lblPrazno.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlRezultat
            //
            this.pnlRezultat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRezultat.Controls.Add(this.picClan);
            this.pnlRezultat.Controls.Add(this.lblClanIme);
            this.pnlRezultat.Controls.Add(this.lblClanPodatki);
            this.pnlRezultat.Controls.Add(this.lblClanarina);
            this.pnlRezultat.Controls.Add(this.pnlStatus);
            this.pnlRezultat.Controls.Add(this.btnPrihod);
            this.pnlRezultat.Controls.Add(this.btnOdhod);
            this.pnlRezultat.Location = new System.Drawing.Point(24, 292);
            this.pnlRezultat.Name = "pnlRezultat";
            this.pnlRezultat.Size = new System.Drawing.Size(592, 330);
            this.pnlRezultat.TabIndex = 5;
            this.pnlRezultat.Visible = false;
            this.pnlRezultat.Resize += new System.EventHandler(this.pnlRezultat_Resize);
            //
            // picClan
            //
            this.picClan.Location = new System.Drawing.Point(0, 0);
            this.picClan.Name = "picClan";
            this.picClan.Size = new System.Drawing.Size(96, 96);
            this.picClan.TabIndex = 0;
            this.picClan.TabStop = false;
            //
            // lblClanIme
            //
            this.lblClanIme.AutoSize = true;
            this.lblClanIme.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblClanIme.Location = new System.Drawing.Point(110, 6);
            this.lblClanIme.Name = "lblClanIme";
            this.lblClanIme.Size = new System.Drawing.Size(150, 32);
            this.lblClanIme.TabIndex = 1;
            this.lblClanIme.Text = "(ime)";
            //
            // lblClanPodatki
            //
            this.lblClanPodatki.AutoSize = true;
            this.lblClanPodatki.Location = new System.Drawing.Point(114, 44);
            this.lblClanPodatki.Name = "lblClanPodatki";
            this.lblClanPodatki.Size = new System.Drawing.Size(100, 19);
            this.lblClanPodatki.TabIndex = 2;
            this.lblClanPodatki.Tag = "sekundarno";
            this.lblClanPodatki.Text = "(podatki)";
            //
            // lblClanarina
            //
            this.lblClanarina.AutoSize = true;
            this.lblClanarina.Location = new System.Drawing.Point(114, 68);
            this.lblClanarina.Name = "lblClanarina";
            this.lblClanarina.Size = new System.Drawing.Size(100, 19);
            this.lblClanarina.TabIndex = 3;
            this.lblClanarina.Text = "(članarina)";
            //
            // pnlStatus
            //
            this.pnlStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(33)))));
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(0, 116);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(592, 100);
            this.pnlStatus.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblStatus.Size = new System.Drawing.Size(592, 100);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "(status)";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnPrihod
            //
            this.btnPrihod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrihod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrihod.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.btnPrihod.Location = new System.Drawing.Point(0, 236);
            this.btnPrihod.Name = "btnPrihod";
            this.btnPrihod.Sekundarni = false;
            this.btnPrihod.Size = new System.Drawing.Size(288, 60);
            this.btnPrihod.TabIndex = 5;
            this.btnPrihod.Text = "Prihod";
            this.btnPrihod.Click += new System.EventHandler(this.btnPrihod_Click);
            //
            // btnOdhod
            //
            this.btnOdhod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdhod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdhod.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.btnOdhod.Location = new System.Drawing.Point(304, 236);
            this.btnOdhod.Name = "btnOdhod";
            this.btnOdhod.Sekundarni = true;
            this.btnOdhod.Size = new System.Drawing.Size(288, 60);
            this.btnOdhod.TabIndex = 6;
            this.btnOdhod.Text = "Odhod";
            this.btnOdhod.Click += new System.EventHandler(this.btnOdhod_Click);
            //
            // pnlDesno
            //
            this.pnlDesno.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDesno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlDesno.Controls.Add(this.lblPrisotni);
            this.pnlDesno.Controls.Add(this.lblStPrisotnih);
            this.pnlDesno.Controls.Add(this.dgvPrisotni);
            this.pnlDesno.Controls.Add(this.btnOdhodIzbranega);
            this.pnlDesno.Controls.Add(this.btnZgodovina);
            this.pnlDesno.Controls.Add(this.btnKiosk);
            this.pnlDesno.Location = new System.Drawing.Point(656, 0);
            this.pnlDesno.Name = "pnlDesno";
            this.pnlDesno.Padding = new System.Windows.Forms.Padding(16);
            this.pnlDesno.Polmer = 14;
            this.pnlDesno.Size = new System.Drawing.Size(444, 640);
            this.pnlDesno.TabIndex = 1;
            //
            // lblPrisotni
            //
            this.lblPrisotni.AutoSize = true;
            this.lblPrisotni.Location = new System.Drawing.Point(20, 18);
            this.lblPrisotni.Name = "lblPrisotni";
            this.lblPrisotni.Size = new System.Drawing.Size(140, 19);
            this.lblPrisotni.TabIndex = 0;
            this.lblPrisotni.Tag = "podnaslov";
            this.lblPrisotni.Text = "Trenutno v fitnesu";
            //
            // lblStPrisotnih
            //
            this.lblStPrisotnih.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStPrisotnih.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblStPrisotnih.Location = new System.Drawing.Point(324, 10);
            this.lblStPrisotnih.Name = "lblStPrisotnih";
            this.lblStPrisotnih.Size = new System.Drawing.Size(100, 36);
            this.lblStPrisotnih.TabIndex = 1;
            this.lblStPrisotnih.Tag = "poudarek";
            this.lblStPrisotnih.Text = "0";
            this.lblStPrisotnih.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // dgvPrisotni
            //
            this.dgvPrisotni.AllowUserToAddRows = false;
            this.dgvPrisotni.AllowUserToDeleteRows = false;
            this.dgvPrisotni.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrisotni.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPSlika,
            this.colPIme,
            this.colPPrihod,
            this.colPCas});
            this.dgvPrisotni.Location = new System.Drawing.Point(20, 60);
            this.dgvPrisotni.MultiSelect = false;
            this.dgvPrisotni.Name = "dgvPrisotni";
            this.dgvPrisotni.ReadOnly = true;
            this.dgvPrisotni.RowHeadersVisible = false;
            this.dgvPrisotni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrisotni.Size = new System.Drawing.Size(404, 388);
            this.dgvPrisotni.TabIndex = 2;
            this.dgvPrisotni.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrisotni_CellDoubleClick);
            //
            // colPSlika
            //
            this.colPSlika.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colPSlika.HeaderText = "";
            this.colPSlika.Name = "colPSlika";
            this.colPSlika.ReadOnly = true;
            this.colPSlika.Width = 48;
            //
            // colPIme
            //
            this.colPIme.FillWeight = 150F;
            this.colPIme.HeaderText = "Član";
            this.colPIme.Name = "colPIme";
            this.colPIme.ReadOnly = true;
            //
            // colPPrihod
            //
            this.colPPrihod.FillWeight = 70F;
            this.colPPrihod.HeaderText = "Prihod";
            this.colPPrihod.Name = "colPPrihod";
            this.colPPrihod.ReadOnly = true;
            //
            // colPCas
            //
            this.colPCas.FillWeight = 80F;
            this.colPCas.HeaderText = "V fitnesu";
            this.colPCas.Name = "colPCas";
            this.colPCas.ReadOnly = true;
            //
            // btnOdhodIzbranega
            //
            this.btnOdhodIzbranega.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOdhodIzbranega.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdhodIzbranega.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdhodIzbranega.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdhodIzbranega.Location = new System.Drawing.Point(20, 464);
            this.btnOdhodIzbranega.Name = "btnOdhodIzbranega";
            this.btnOdhodIzbranega.Sekundarni = true;
            this.btnOdhodIzbranega.Size = new System.Drawing.Size(404, 44);
            this.btnOdhodIzbranega.TabIndex = 3;
            this.btnOdhodIzbranega.Text = "Odhod izbranega";
            this.btnOdhodIzbranega.Click += new System.EventHandler(this.btnOdhodIzbranega_Click);
            //
            // btnZgodovina
            //
            this.btnZgodovina.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnZgodovina.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZgodovina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZgodovina.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnZgodovina.Location = new System.Drawing.Point(20, 520);
            this.btnZgodovina.Name = "btnZgodovina";
            this.btnZgodovina.Sekundarni = true;
            this.btnZgodovina.Size = new System.Drawing.Size(404, 44);
            this.btnZgodovina.TabIndex = 4;
            this.btnZgodovina.Text = "Zgodovina obiskov";
            this.btnZgodovina.Click += new System.EventHandler(this.btnZgodovina_Click);
            //
            // btnKiosk
            //
            this.btnKiosk.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKiosk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKiosk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiosk.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKiosk.Location = new System.Drawing.Point(20, 576);
            this.btnKiosk.Name = "btnKiosk";
            this.btnKiosk.Sekundarni = false;
            this.btnKiosk.Size = new System.Drawing.Size(404, 44);
            this.btnKiosk.TabIndex = 5;
            this.btnKiosk.Text = "Kiosk način (QR vhod)";
            this.btnKiosk.Click += new System.EventHandler(this.btnKiosk_Click);
            //
            // EvidencaObiskovUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlLevo);
            this.Controls.Add(this.pnlDesno);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "EvidencaObiskovUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.Resize += new System.EventHandler(this.EvidencaObiskovUC_Resize);
            this.pnlLevo.ResumeLayout(false);
            this.pnlLevo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZadetki)).EndInit();
            this.pnlRezultat.ResumeLayout(false);
            this.pnlRezultat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClan)).EndInit();
            this.pnlStatus.ResumeLayout(false);
            this.pnlDesno.ResumeLayout(false);
            this.pnlDesno.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrisotni)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlLevo;
        private System.Windows.Forms.Label lblIskanje;
        private System.Windows.Forms.TextBox txtIskanje;
        private System.Windows.Forms.Label lblNamig;
        private System.Windows.Forms.DataGridView dgvZadetki;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZEmail;
        private System.Windows.Forms.Label lblPrazno;
        private System.Windows.Forms.Panel pnlRezultat;
        private System.Windows.Forms.PictureBox picClan;
        private System.Windows.Forms.Label lblClanIme;
        private System.Windows.Forms.Label lblClanPodatki;
        private System.Windows.Forms.Label lblClanarina;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private GymManager.Kontrole.ZeleniGumb btnPrihod;
        private GymManager.Kontrole.ZeleniGumb btnOdhod;
        private GymManager.Kontrole.ZaobljenPanel pnlDesno;
        private System.Windows.Forms.Label lblPrisotni;
        private System.Windows.Forms.Label lblStPrisotnih;
        private System.Windows.Forms.DataGridView dgvPrisotni;
        private System.Windows.Forms.DataGridViewImageColumn colPSlika;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPPrihod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPCas;
        private GymManager.Kontrole.ZeleniGumb btnOdhodIzbranega;
        private GymManager.Kontrole.ZeleniGumb btnZgodovina;
        private GymManager.Kontrole.ZeleniGumb btnKiosk;
    }
}
