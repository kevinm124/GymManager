namespace GymManager.Obrazci
{
    partial class PreizkusObrazec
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
            this.pnlGlava = new System.Windows.Forms.Panel();
            this.pnlDesno = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTema = new GymManager.Kontrole.ZeleniGumb();
            this.btnJezik = new GymManager.Kontrole.ZeleniGumb();
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();
            this.pnlVsebina = new System.Windows.Forms.Panel();
            this.lblCenik = new System.Windows.Forms.Label();
            this.flpKartice = new System.Windows.Forms.FlowLayoutPanel();
            this.lblVnosi = new System.Windows.Forms.Label();
            this.kartaVnosi = new GymManager.Kontrole.ZaobljenPanel();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnPrimarni = new GymManager.Kontrole.ZeleniGumb();
            this.btnSekundarni = new GymManager.Kontrole.ZeleniGumb();
            this.btnOnemogocen = new GymManager.Kontrole.ZeleniGumb();
            this.lblTabela = new System.Windows.Forms.Label();
            this.dgvPreizkus = new System.Windows.Forms.DataGridView();
            this.colClan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClanarina = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVeljaDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlGlava.SuspendLayout();
            this.pnlDesno.SuspendLayout();
            this.pnlVsebina.SuspendLayout();
            this.kartaVnosi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreizkus)).BeginInit();
            this.SuspendLayout();
            //
            // pnlGlava
            //
            this.pnlGlava.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlGlava.Controls.Add(this.pnlDesno);
            this.pnlGlava.Controls.Add(this.lblNaslov);
            this.pnlGlava.Controls.Add(this.lblOpis);
            this.pnlGlava.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGlava.Location = new System.Drawing.Point(0, 0);
            this.pnlGlava.Name = "pnlGlava";
            this.pnlGlava.Size = new System.Drawing.Size(1104, 100);
            this.pnlGlava.TabIndex = 1;
            this.pnlGlava.Tag = "povrsina";
            //
            // pnlDesno
            //
            this.pnlDesno.Controls.Add(this.btnTema);
            this.pnlDesno.Controls.Add(this.btnJezik);
            this.pnlDesno.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDesno.Location = new System.Drawing.Point(844, 0);
            this.pnlDesno.Name = "pnlDesno";
            this.pnlDesno.Padding = new System.Windows.Forms.Padding(0, 30, 20, 0);
            this.pnlDesno.Size = new System.Drawing.Size(260, 100);
            this.pnlDesno.TabIndex = 0;
            //
            // btnTema
            //
            this.btnTema.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTema.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTema.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTema.Location = new System.Drawing.Point(3, 33);
            this.btnTema.Name = "btnTema";
            this.btnTema.Sekundarni = true;
            this.btnTema.Size = new System.Drawing.Size(150, 40);
            this.btnTema.TabIndex = 0;
            this.btnTema.Text = "Svetla tema";
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);
            //
            // btnJezik
            //
            this.btnJezik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJezik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJezik.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnJezik.Location = new System.Drawing.Point(159, 33);
            this.btnJezik.Name = "btnJezik";
            this.btnJezik.Sekundarni = true;
            this.btnJezik.Size = new System.Drawing.Size(60, 40);
            this.btnJezik.TabIndex = 1;
            this.btnJezik.Text = "EN";
            this.btnJezik.Click += new System.EventHandler(this.btnJezik_Click);
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.lblNaslov.Location = new System.Drawing.Point(28, 18);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(330, 41);
            this.lblNaslov.TabIndex = 1;
            this.lblNaslov.Tag = "naslov";
            this.lblNaslov.Text = "Preizkus teme in kontrol";
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(154)))), ((int)(((byte)(148)))));
            this.lblOpis.Location = new System.Drawing.Point(32, 64);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(412, 19);
            this.lblOpis.TabIndex = 2;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Faza 1: barve, pisave, kartice, gumbi, tabela in preklop jezika.";
            //
            // pnlVsebina
            //
            this.pnlVsebina.AutoScroll = true;
            this.pnlVsebina.Controls.Add(this.lblCenik);
            this.pnlVsebina.Controls.Add(this.flpKartice);
            this.pnlVsebina.Controls.Add(this.lblVnosi);
            this.pnlVsebina.Controls.Add(this.kartaVnosi);
            this.pnlVsebina.Controls.Add(this.lblTabela);
            this.pnlVsebina.Controls.Add(this.dgvPreizkus);
            this.pnlVsebina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVsebina.Location = new System.Drawing.Point(0, 100);
            this.pnlVsebina.Name = "pnlVsebina";
            this.pnlVsebina.Padding = new System.Windows.Forms.Padding(28);
            this.pnlVsebina.Size = new System.Drawing.Size(1104, 661);
            this.pnlVsebina.TabIndex = 0;
            //
            // lblCenik
            //
            this.lblCenik.AutoSize = true;
            this.lblCenik.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblCenik.Location = new System.Drawing.Point(28, 20);
            this.lblCenik.Name = "lblCenik";
            this.lblCenik.Size = new System.Drawing.Size(222, 25);
            this.lblCenik.TabIndex = 0;
            this.lblCenik.Tag = "podnaslov";
            this.lblCenik.Text = "Cenik članarin (iz baze)";
            //
            // flpKartice
            //
            this.flpKartice.Location = new System.Drawing.Point(28, 60);
            this.flpKartice.Name = "flpKartice";
            this.flpKartice.Size = new System.Drawing.Size(1040, 240);
            this.flpKartice.TabIndex = 1;
            this.flpKartice.WrapContents = false;
            //
            // lblVnosi
            //
            this.lblVnosi.AutoSize = true;
            this.lblVnosi.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblVnosi.Location = new System.Drawing.Point(28, 320);
            this.lblVnosi.Name = "lblVnosi";
            this.lblVnosi.Size = new System.Drawing.Size(203, 25);
            this.lblVnosi.TabIndex = 2;
            this.lblVnosi.Tag = "podnaslov";
            this.lblVnosi.Text = "Vnosna polja in gumbi";
            //
            // kartaVnosi
            //
            this.kartaVnosi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.kartaVnosi.Controls.Add(this.txtIme);
            this.kartaVnosi.Controls.Add(this.cmbStatus);
            this.kartaVnosi.Controls.Add(this.btnPrimarni);
            this.kartaVnosi.Controls.Add(this.btnSekundarni);
            this.kartaVnosi.Controls.Add(this.btnOnemogocen);
            this.kartaVnosi.Location = new System.Drawing.Point(28, 360);
            this.kartaVnosi.Name = "kartaVnosi";
            this.kartaVnosi.Padding = new System.Windows.Forms.Padding(16);
            this.kartaVnosi.Polmer = 14;
            this.kartaVnosi.Size = new System.Drawing.Size(1020, 84);
            this.kartaVnosi.TabIndex = 3;
            //
            // txtIme
            //
            this.txtIme.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(33)))));
            this.txtIme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.txtIme.Location = new System.Drawing.Point(20, 26);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(240, 25);
            this.txtIme.TabIndex = 0;
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Aktivna",
            "Čaka na plačilo",
            "Potekla"});
            this.cmbStatus.Location = new System.Drawing.Point(280, 26);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(200, 25);
            this.cmbStatus.TabIndex = 1;
            this.cmbStatus.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbStatus_Format);
            //
            // btnPrimarni
            //
            this.btnPrimarni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrimarni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrimarni.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrimarni.Location = new System.Drawing.Point(510, 22);
            this.btnPrimarni.Name = "btnPrimarni";
            this.btnPrimarni.Sekundarni = false;
            this.btnPrimarni.Size = new System.Drawing.Size(150, 40);
            this.btnPrimarni.TabIndex = 2;
            this.btnPrimarni.Text = "Primarni gumb";
            this.btnPrimarni.Click += new System.EventHandler(this.btnPrimarni_Click);
            //
            // btnSekundarni
            //
            this.btnSekundarni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSekundarni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSekundarni.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSekundarni.Location = new System.Drawing.Point(675, 22);
            this.btnSekundarni.Name = "btnSekundarni";
            this.btnSekundarni.Sekundarni = true;
            this.btnSekundarni.Size = new System.Drawing.Size(160, 40);
            this.btnSekundarni.TabIndex = 3;
            this.btnSekundarni.Text = "Sekundarni gumb";
            //
            // btnOnemogocen
            //
            this.btnOnemogocen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOnemogocen.Enabled = false;
            this.btnOnemogocen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnemogocen.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOnemogocen.Location = new System.Drawing.Point(850, 22);
            this.btnOnemogocen.Name = "btnOnemogocen";
            this.btnOnemogocen.Sekundarni = false;
            this.btnOnemogocen.Size = new System.Drawing.Size(140, 40);
            this.btnOnemogocen.TabIndex = 4;
            this.btnOnemogocen.Text = "Onemogočen";
            //
            // lblTabela
            //
            this.lblTabela.AutoSize = true;
            this.lblTabela.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblTabela.Location = new System.Drawing.Point(28, 464);
            this.lblTabela.Name = "lblTabela";
            this.lblTabela.Size = new System.Drawing.Size(65, 25);
            this.lblTabela.TabIndex = 4;
            this.lblTabela.Tag = "podnaslov";
            this.lblTabela.Text = "Tabela";
            //
            // dgvPreizkus
            //
            this.dgvPreizkus.AllowUserToAddRows = false;
            this.dgvPreizkus.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.dgvPreizkus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPreizkus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colClan,
            this.colClanarina,
            this.colVeljaDo,
            this.colStatus});
            this.dgvPreizkus.Location = new System.Drawing.Point(28, 504);
            this.dgvPreizkus.Name = "dgvPreizkus";
            this.dgvPreizkus.ReadOnly = true;
            this.dgvPreizkus.RowHeadersVisible = false;
            this.dgvPreizkus.Size = new System.Drawing.Size(1020, 200);
            this.dgvPreizkus.TabIndex = 5;
            this.dgvPreizkus.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPreizkus_CellFormatting);
            //
            // colClan
            //
            this.colClan.HeaderText = "Član";
            this.colClan.Name = "colClan";
            this.colClan.ReadOnly = true;
            //
            // colClanarina
            //
            this.colClanarina.HeaderText = "Članarina";
            this.colClanarina.Name = "colClanarina";
            this.colClanarina.ReadOnly = true;
            //
            // colVeljaDo
            //
            this.colVeljaDo.HeaderText = "Velja do";
            this.colVeljaDo.Name = "colVeljaDo";
            this.colVeljaDo.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // PreizkusObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(1104, 761);
            this.Controls.Add(this.pnlVsebina);
            this.Controls.Add(this.pnlGlava);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "PreizkusObrazec";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymManager – preizkus teme";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PreizkusObrazec_FormClosed);
            this.pnlGlava.ResumeLayout(false);
            this.pnlGlava.PerformLayout();
            this.pnlDesno.ResumeLayout(false);
            this.pnlVsebina.ResumeLayout(false);
            this.pnlVsebina.PerformLayout();
            this.kartaVnosi.ResumeLayout(false);
            this.kartaVnosi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreizkus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlGlava;
        private System.Windows.Forms.FlowLayoutPanel pnlDesno;
        private GymManager.Kontrole.ZeleniGumb btnTema;
        private GymManager.Kontrole.ZeleniGumb btnJezik;
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.Panel pnlVsebina;
        private System.Windows.Forms.Label lblCenik;
        private System.Windows.Forms.FlowLayoutPanel flpKartice;
        private System.Windows.Forms.Label lblVnosi;
        private GymManager.Kontrole.ZaobljenPanel kartaVnosi;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.ComboBox cmbStatus;
        private GymManager.Kontrole.ZeleniGumb btnPrimarni;
        private GymManager.Kontrole.ZeleniGumb btnSekundarni;
        private GymManager.Kontrole.ZeleniGumb btnOnemogocen;
        private System.Windows.Forms.Label lblTabela;
        private System.Windows.Forms.DataGridView dgvPreizkus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClanarina;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVeljaDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
