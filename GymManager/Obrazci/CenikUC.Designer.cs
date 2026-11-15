namespace GymManager.Obrazci
{
    partial class CenikUC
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
            this.pnlOrodja = new System.Windows.Forms.Panel();
            this.flpGumbi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDodaj = new GymManager.Kontrole.ZeleniGumb();
            this.btnUredi = new GymManager.Kontrole.ZeleniGumb();
            this.lblOpis = new System.Windows.Forms.Label();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvVrste = new System.Windows.Forms.DataGridView();
            this.colNaziv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrajanje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriporocena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAktivna = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOpis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVrste)).BeginInit();
            this.SuspendLayout();
            //
            // pnlOrodja
            //
            this.pnlOrodja.Controls.Add(this.flpGumbi);
            this.pnlOrodja.Controls.Add(this.lblOpis);
            this.pnlOrodja.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrodja.Location = new System.Drawing.Point(0, 0);
            this.pnlOrodja.Name = "pnlOrodja";
            this.pnlOrodja.Size = new System.Drawing.Size(1100, 76);
            this.pnlOrodja.TabIndex = 0;
            //
            // flpGumbi
            //
            this.flpGumbi.Controls.Add(this.btnDodaj);
            this.flpGumbi.Controls.Add(this.btnUredi);
            this.flpGumbi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpGumbi.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpGumbi.Location = new System.Drawing.Point(740, 0);
            this.flpGumbi.Name = "flpGumbi";
            this.flpGumbi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpGumbi.Size = new System.Drawing.Size(360, 76);
            this.flpGumbi.TabIndex = 1;
            this.flpGumbi.WrapContents = false;
            //
            // btnDodaj
            //
            this.btnDodaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDodaj.Location = new System.Drawing.Point(197, 19);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Sekundarni = false;
            this.btnDodaj.Size = new System.Drawing.Size(160, 40);
            this.btnDodaj.TabIndex = 0;
            this.btnDodaj.Text = "+ Nova vrsta";
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            //
            // btnUredi
            //
            this.btnUredi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUredi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUredi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUredi.Location = new System.Drawing.Point(91, 19);
            this.btnUredi.Name = "btnUredi";
            this.btnUredi.Sekundarni = true;
            this.btnUredi.Size = new System.Drawing.Size(100, 40);
            this.btnUredi.TabIndex = 1;
            this.btnUredi.Text = "Uredi";
            this.btnUredi.Click += new System.EventHandler(this.btnUredi_Click);
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(-2, 14);
            this.lblOpis.MaximumSize = new System.Drawing.Size(560, 0);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(540, 38);
            this.lblOpis.TabIndex = 0;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Vrste članarin, ki jih gostje vidijo na začetni strani in jih receptor prodaja. Neaktivne vrste se ne prikazujejo.";
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.dgvVrste);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 564);
            this.pnlKartica.TabIndex = 1;
            //
            // dgvVrste
            //
            this.dgvVrste.AllowUserToAddRows = false;
            this.dgvVrste.AllowUserToDeleteRows = false;
            this.dgvVrste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNaziv,
            this.colTrajanje,
            this.colCena,
            this.colPriporocena,
            this.colAktivna,
            this.colOpis});
            this.dgvVrste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVrste.Location = new System.Drawing.Point(12, 12);
            this.dgvVrste.MultiSelect = false;
            this.dgvVrste.Name = "dgvVrste";
            this.dgvVrste.ReadOnly = true;
            this.dgvVrste.RowHeadersVisible = false;
            this.dgvVrste.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVrste.Size = new System.Drawing.Size(1076, 540);
            this.dgvVrste.TabIndex = 0;
            this.dgvVrste.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVrste_CellDoubleClick);
            //
            // colNaziv
            //
            this.colNaziv.HeaderText = "Naziv";
            this.colNaziv.Name = "colNaziv";
            this.colNaziv.ReadOnly = true;
            //
            // colTrajanje
            //
            this.colTrajanje.FillWeight = 80F;
            this.colTrajanje.HeaderText = "Trajanje (dni)";
            this.colTrajanje.Name = "colTrajanje";
            this.colTrajanje.ReadOnly = true;
            //
            // colCena
            //
            this.colCena.FillWeight = 80F;
            this.colCena.HeaderText = "Cena";
            this.colCena.Name = "colCena";
            this.colCena.ReadOnly = true;
            //
            // colPriporocena
            //
            this.colPriporocena.FillWeight = 80F;
            this.colPriporocena.HeaderText = "Priporočena";
            this.colPriporocena.Name = "colPriporocena";
            this.colPriporocena.ReadOnly = true;
            //
            // colAktivna
            //
            this.colAktivna.FillWeight = 70F;
            this.colAktivna.HeaderText = "Aktivna";
            this.colAktivna.Name = "colAktivna";
            this.colAktivna.ReadOnly = true;
            //
            // colOpis
            //
            this.colOpis.FillWeight = 200F;
            this.colOpis.HeaderText = "Opis";
            this.colOpis.Name = "colOpis";
            this.colOpis.ReadOnly = true;
            //
            // CenikUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "CenikUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.pnlKartica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVrste)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnDodaj;
        private GymManager.Kontrole.ZeleniGumb btnUredi;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.DataGridView dgvVrste;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNaziv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrajanje;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriporocena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAktivna;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOpis;
    }
}
