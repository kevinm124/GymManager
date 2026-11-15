namespace GymManager.Obrazci
{
    partial class ZaposleniUC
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
            this.dgvZaposleni = new System.Windows.Forms.DataGridView();
            this.colIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVloga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAktiven = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZaposleni)).BeginInit();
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
            this.btnDodaj.Location = new System.Drawing.Point(177, 19);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Sekundarni = false;
            this.btnDodaj.Size = new System.Drawing.Size(180, 40);
            this.btnDodaj.TabIndex = 0;
            this.btnDodaj.Text = "+ Nov zaposleni";
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            //
            // btnUredi
            //
            this.btnUredi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUredi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUredi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUredi.Location = new System.Drawing.Point(71, 19);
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
            this.lblOpis.Location = new System.Drawing.Point(-2, 26);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(420, 19);
            this.lblOpis.TabIndex = 0;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Administratorji in receptorji, ki se lahko prijavijo v program.";
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.dgvZaposleni);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 564);
            this.pnlKartica.TabIndex = 1;
            //
            // dgvZaposleni
            //
            this.dgvZaposleni.AllowUserToAddRows = false;
            this.dgvZaposleni.AllowUserToDeleteRows = false;
            this.dgvZaposleni.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIme,
            this.colEmail,
            this.colTelefon,
            this.colVloga,
            this.colAktiven});
            this.dgvZaposleni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvZaposleni.Location = new System.Drawing.Point(12, 12);
            this.dgvZaposleni.MultiSelect = false;
            this.dgvZaposleni.Name = "dgvZaposleni";
            this.dgvZaposleni.ReadOnly = true;
            this.dgvZaposleni.RowHeadersVisible = false;
            this.dgvZaposleni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZaposleni.Size = new System.Drawing.Size(1076, 540);
            this.dgvZaposleni.TabIndex = 0;
            this.dgvZaposleni.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvZaposleni_CellDoubleClick);
            //
            // colIme
            //
            this.colIme.FillWeight = 140F;
            this.colIme.HeaderText = "Ime in priimek";
            this.colIme.Name = "colIme";
            this.colIme.ReadOnly = true;
            //
            // colEmail
            //
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "E-mail";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            //
            // colTelefon
            //
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.ReadOnly = true;
            //
            // colVloga
            //
            this.colVloga.HeaderText = "Vloga";
            this.colVloga.Name = "colVloga";
            this.colVloga.ReadOnly = true;
            //
            // colAktiven
            //
            this.colAktiven.FillWeight = 70F;
            this.colAktiven.HeaderText = "Aktiven";
            this.colAktiven.Name = "colAktiven";
            this.colAktiven.ReadOnly = true;
            //
            // ZaposleniUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "ZaposleniUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.pnlKartica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvZaposleni)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnDodaj;
        private GymManager.Kontrole.ZeleniGumb btnUredi;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.DataGridView dgvZaposleni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVloga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAktiven;
    }
}
