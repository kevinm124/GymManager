namespace GymManager.Obrazci
{
    partial class MojaClanarinaUC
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
            this.pnlQr = new GymManager.Kontrole.ZaobljenPanel();
            this.lblQrNaslov = new System.Windows.Forms.Label();
            this.lblQrOpis = new System.Windows.Forms.Label();
            this.picQr = new System.Windows.Forms.PictureBox();
            this.btnShraniQr = new GymManager.Kontrole.ZeleniGumb();
            this.btnNatisniKartico = new GymManager.Kontrole.ZeleniGumb();
            this.sfdQr = new System.Windows.Forms.SaveFileDialog();
            this.pnlTrenutna = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPodaljsanje = new System.Windows.Forms.Label();
            this.pnlNapredekOzadje = new System.Windows.Forms.Panel();
            this.pnlNapredek = new System.Windows.Forms.Panel();
            this.lblPreostalo = new System.Windows.Forms.Label();
            this.lblObdobje = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblVrsta = new System.Windows.Forms.Label();
            this.lblTrenutnaNaslov = new System.Windows.Forms.Label();
            this.pnlCakajoca = new GymManager.Kontrole.ZaobljenPanel();
            this.lblCakaOpis = new System.Windows.Forms.Label();
            this.lblCakaNaslov = new System.Windows.Forms.Label();
            this.lblZgodovina = new System.Windows.Forms.Label();
            this.pnlZgodovina = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvZgodovina = new System.Windows.Forms.DataGridView();
            this.colVrsta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrenutna.SuspendLayout();
            this.pnlNapredekOzadje.SuspendLayout();
            this.pnlCakajoca.SuspendLayout();
            this.pnlZgodovina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZgodovina)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTrenutna
            //
            this.pnlTrenutna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTrenutna.Controls.Add(this.lblPodaljsanje);
            this.pnlTrenutna.Controls.Add(this.pnlNapredekOzadje);
            this.pnlTrenutna.Controls.Add(this.lblPreostalo);
            this.pnlTrenutna.Controls.Add(this.lblObdobje);
            this.pnlTrenutna.Controls.Add(this.lblStatus);
            this.pnlTrenutna.Controls.Add(this.lblVrsta);
            this.pnlTrenutna.Controls.Add(this.lblTrenutnaNaslov);
            this.pnlTrenutna.Location = new System.Drawing.Point(0, 0);
            this.pnlTrenutna.Name = "pnlTrenutna";
            this.pnlTrenutna.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTrenutna.Polmer = 14;
            this.pnlTrenutna.Size = new System.Drawing.Size(700, 212);
            this.pnlTrenutna.TabIndex = 0;
            //
            // lblPodaljsanje
            //
            this.lblPodaljsanje.AutoSize = true;
            this.lblPodaljsanje.Location = new System.Drawing.Point(22, 178);
            this.lblPodaljsanje.Name = "lblPodaljsanje";
            this.lblPodaljsanje.Size = new System.Drawing.Size(100, 19);
            this.lblPodaljsanje.TabIndex = 6;
            this.lblPodaljsanje.Tag = "sekundarno";
            this.lblPodaljsanje.Text = "(podaljšanje)";
            //
            // pnlNapredekOzadje
            //
            this.pnlNapredekOzadje.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(36)))), ((int)(((byte)(33)))));
            this.pnlNapredekOzadje.Controls.Add(this.pnlNapredek);
            this.pnlNapredekOzadje.Location = new System.Drawing.Point(22, 158);
            this.pnlNapredekOzadje.Name = "pnlNapredekOzadje";
            this.pnlNapredekOzadje.Size = new System.Drawing.Size(656, 8);
            this.pnlNapredekOzadje.TabIndex = 5;
            //
            // pnlNapredek
            //
            this.pnlNapredek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlNapredek.Location = new System.Drawing.Point(0, 0);
            this.pnlNapredek.Name = "pnlNapredek";
            this.pnlNapredek.Size = new System.Drawing.Size(300, 8);
            this.pnlNapredek.TabIndex = 0;
            //
            // lblPreostalo
            //
            this.lblPreostalo.AutoSize = true;
            this.lblPreostalo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblPreostalo.Location = new System.Drawing.Point(22, 128);
            this.lblPreostalo.Name = "lblPreostalo";
            this.lblPreostalo.Size = new System.Drawing.Size(80, 19);
            this.lblPreostalo.TabIndex = 4;
            this.lblPreostalo.Text = "(preostalo)";
            //
            // lblObdobje
            //
            this.lblObdobje.AutoSize = true;
            this.lblObdobje.Location = new System.Drawing.Point(22, 98);
            this.lblObdobje.MaximumSize = new System.Drawing.Size(650, 0);
            this.lblObdobje.Name = "lblObdobje";
            this.lblObdobje.Size = new System.Drawing.Size(80, 19);
            this.lblObdobje.TabIndex = 3;
            this.lblObdobje.Tag = "sekundarno";
            this.lblObdobje.Text = "(obdobje)";
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblStatus.Location = new System.Drawing.Point(440, 20);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(240, 22);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "(status)";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblVrsta
            //
            this.lblVrsta.AutoSize = true;
            this.lblVrsta.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblVrsta.Location = new System.Drawing.Point(16, 42);
            this.lblVrsta.Name = "lblVrsta";
            this.lblVrsta.Size = new System.Drawing.Size(100, 37);
            this.lblVrsta.TabIndex = 1;
            this.lblVrsta.Text = "(vrsta)";
            //
            // lblTrenutnaNaslov
            //
            this.lblTrenutnaNaslov.AutoSize = true;
            this.lblTrenutnaNaslov.Location = new System.Drawing.Point(22, 20);
            this.lblTrenutnaNaslov.Name = "lblTrenutnaNaslov";
            this.lblTrenutnaNaslov.Size = new System.Drawing.Size(130, 19);
            this.lblTrenutnaNaslov.TabIndex = 0;
            this.lblTrenutnaNaslov.Tag = "sekundarno";
            this.lblTrenutnaNaslov.Text = "Trenutna članarina";
            //
            // pnlCakajoca
            //
            this.pnlCakajoca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlCakajoca.Controls.Add(this.lblCakaOpis);
            this.pnlCakajoca.Controls.Add(this.lblCakaNaslov);
            this.pnlCakajoca.Location = new System.Drawing.Point(0, 228);
            this.pnlCakajoca.Name = "pnlCakajoca";
            this.pnlCakajoca.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCakajoca.Polmer = 14;
            this.pnlCakajoca.Size = new System.Drawing.Size(700, 112);
            this.pnlCakajoca.TabIndex = 1;
            //
            // lblCakaOpis
            //
            this.lblCakaOpis.AutoSize = true;
            this.lblCakaOpis.Location = new System.Drawing.Point(22, 50);
            this.lblCakaOpis.MaximumSize = new System.Drawing.Size(650, 0);
            this.lblCakaOpis.Name = "lblCakaOpis";
            this.lblCakaOpis.Size = new System.Drawing.Size(80, 19);
            this.lblCakaOpis.TabIndex = 1;
            this.lblCakaOpis.Tag = "sekundarno";
            this.lblCakaOpis.Text = "(opis)";
            //
            // lblCakaNaslov
            //
            this.lblCakaNaslov.AutoSize = true;
            this.lblCakaNaslov.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblCakaNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblCakaNaslov.Name = "lblCakaNaslov";
            this.lblCakaNaslov.Size = new System.Drawing.Size(210, 21);
            this.lblCakaNaslov.TabIndex = 0;
            this.lblCakaNaslov.Tag = "opozorilo";
            this.lblCakaNaslov.Text = "Članarina čaka na plačilo";
            //
            // lblZgodovina
            //
            this.lblZgodovina.AutoSize = true;
            this.lblZgodovina.Location = new System.Drawing.Point(0, 360);
            this.lblZgodovina.Name = "lblZgodovina";
            this.lblZgodovina.Size = new System.Drawing.Size(150, 19);
            this.lblZgodovina.TabIndex = 2;
            this.lblZgodovina.Tag = "podnaslov";
            this.lblZgodovina.Text = "Zgodovina članarin";
            //
            // pnlZgodovina
            //
            this.pnlZgodovina.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlZgodovina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlZgodovina.Controls.Add(this.dgvZgodovina);
            this.pnlZgodovina.Location = new System.Drawing.Point(0, 396);
            this.pnlZgodovina.Name = "pnlZgodovina";
            this.pnlZgodovina.Padding = new System.Windows.Forms.Padding(12);
            this.pnlZgodovina.Polmer = 14;
            this.pnlZgodovina.Size = new System.Drawing.Size(700, 240);
            this.pnlZgodovina.TabIndex = 3;
            //
            // dgvZgodovina
            //
            this.dgvZgodovina.AllowUserToAddRows = false;
            this.dgvZgodovina.AllowUserToDeleteRows = false;
            this.dgvZgodovina.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVrsta,
            this.colOd,
            this.colDo,
            this.colCena,
            this.colStatus});
            this.dgvZgodovina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvZgodovina.Location = new System.Drawing.Point(12, 12);
            this.dgvZgodovina.MultiSelect = false;
            this.dgvZgodovina.Name = "dgvZgodovina";
            this.dgvZgodovina.ReadOnly = true;
            this.dgvZgodovina.RowHeadersVisible = false;
            this.dgvZgodovina.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZgodovina.Size = new System.Drawing.Size(676, 216);
            this.dgvZgodovina.TabIndex = 0;
            this.dgvZgodovina.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvZgodovina_CellFormatting);
            //
            // colVrsta
            //
            this.colVrsta.HeaderText = "Članarina";
            this.colVrsta.Name = "colVrsta";
            this.colVrsta.ReadOnly = true;
            //
            // colOd
            //
            this.colOd.HeaderText = "Velja od";
            this.colOd.Name = "colOd";
            this.colOd.ReadOnly = true;
            //
            // colDo
            //
            this.colDo.HeaderText = "Velja do";
            this.colDo.Name = "colDo";
            this.colDo.ReadOnly = true;
            //
            // colCena
            //
            this.colCena.FillWeight = 80F;
            this.colCena.HeaderText = "Cena";
            this.colCena.Name = "colCena";
            this.colCena.ReadOnly = true;
            //
            // colStatus
            //
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // pnlQr
            //
            this.pnlQr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlQr.Controls.Add(this.lblQrNaslov);
            this.pnlQr.Controls.Add(this.lblQrOpis);
            this.pnlQr.Controls.Add(this.picQr);
            this.pnlQr.Controls.Add(this.btnShraniQr);
            this.pnlQr.Controls.Add(this.btnNatisniKartico);
            this.pnlQr.Location = new System.Drawing.Point(716, 0);
            this.pnlQr.Name = "pnlQr";
            this.pnlQr.Padding = new System.Windows.Forms.Padding(16);
            this.pnlQr.Polmer = 14;
            this.pnlQr.Size = new System.Drawing.Size(284, 448);
            this.pnlQr.TabIndex = 4;
            //
            // lblQrNaslov
            //
            this.lblQrNaslov.AutoSize = true;
            this.lblQrNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblQrNaslov.Name = "lblQrNaslov";
            this.lblQrNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblQrNaslov.TabIndex = 0;
            this.lblQrNaslov.Tag = "podnaslov";
            this.lblQrNaslov.Text = "Moja QR koda";
            //
            // lblQrOpis
            //
            this.lblQrOpis.AutoSize = true;
            this.lblQrOpis.Location = new System.Drawing.Point(20, 50);
            this.lblQrOpis.MaximumSize = new System.Drawing.Size(244, 0);
            this.lblQrOpis.Name = "lblQrOpis";
            this.lblQrOpis.Size = new System.Drawing.Size(240, 38);
            this.lblQrOpis.TabIndex = 1;
            this.lblQrOpis.Tag = "sekundarno";
            this.lblQrOpis.Text = "Pokaži jo ob vhodu. Kamera jo prebere in te vpiše.";
            //
            // picQr
            //
            this.picQr.BackColor = System.Drawing.Color.White;
            this.picQr.Location = new System.Drawing.Point(32, 100);
            this.picQr.Name = "picQr";
            this.picQr.Size = new System.Drawing.Size(220, 220);
            this.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 2;
            this.picQr.TabStop = false;
            //
            // btnShraniQr
            //
            this.btnShraniQr.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShraniQr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShraniQr.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnShraniQr.Location = new System.Drawing.Point(20, 338);
            this.btnShraniQr.Name = "btnShraniQr";
            this.btnShraniQr.Sekundarni = true;
            this.btnShraniQr.Size = new System.Drawing.Size(244, 40);
            this.btnShraniQr.TabIndex = 3;
            this.btnShraniQr.Text = "Shrani kot sliko";
            this.btnShraniQr.Click += new System.EventHandler(this.btnShraniQr_Click);
            //
            // btnNatisniKartico
            //
            this.btnNatisniKartico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNatisniKartico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNatisniKartico.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNatisniKartico.Location = new System.Drawing.Point(20, 388);
            this.btnNatisniKartico.Name = "btnNatisniKartico";
            this.btnNatisniKartico.Sekundarni = true;
            this.btnNatisniKartico.Size = new System.Drawing.Size(244, 40);
            this.btnNatisniKartico.TabIndex = 4;
            this.btnNatisniKartico.Text = "Natisni člansko kartico";
            this.btnNatisniKartico.Click += new System.EventHandler(this.btnNatisniKartico_Click);
            //
            // sfdQr
            //
            this.sfdQr.DefaultExt = "png";
            this.sfdQr.Filter = "PNG|*.png";
            //
            // MojaClanarinaUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlZgodovina);
            this.Controls.Add(this.lblZgodovina);
            this.Controls.Add(this.pnlCakajoca);
            this.Controls.Add(this.pnlTrenutna);
            this.Controls.Add(this.pnlQr);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "MojaClanarinaUC";
            this.Resize += new System.EventHandler(this.MojaClanarinaUC_Resize);
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlTrenutna.ResumeLayout(false);
            this.pnlTrenutna.PerformLayout();
            this.pnlNapredekOzadje.ResumeLayout(false);
            this.pnlCakajoca.ResumeLayout(false);
            this.pnlCakajoca.PerformLayout();
            this.pnlZgodovina.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvZgodovina)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlTrenutna;
        private GymManager.Kontrole.ZaobljenPanel pnlQr;
        private System.Windows.Forms.Label lblQrNaslov;
        private System.Windows.Forms.Label lblQrOpis;
        private System.Windows.Forms.PictureBox picQr;
        private GymManager.Kontrole.ZeleniGumb btnShraniQr;
        private GymManager.Kontrole.ZeleniGumb btnNatisniKartico;
        private System.Windows.Forms.SaveFileDialog sfdQr;
        private System.Windows.Forms.Label lblTrenutnaNaslov;
        private System.Windows.Forms.Label lblVrsta;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblObdobje;
        private System.Windows.Forms.Label lblPreostalo;
        private System.Windows.Forms.Panel pnlNapredekOzadje;
        private System.Windows.Forms.Panel pnlNapredek;
        private System.Windows.Forms.Label lblPodaljsanje;
        private GymManager.Kontrole.ZaobljenPanel pnlCakajoca;
        private System.Windows.Forms.Label lblCakaNaslov;
        private System.Windows.Forms.Label lblCakaOpis;
        private System.Windows.Forms.Label lblZgodovina;
        private GymManager.Kontrole.ZaobljenPanel pnlZgodovina;
        private System.Windows.Forms.DataGridView dgvZgodovina;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVrsta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
