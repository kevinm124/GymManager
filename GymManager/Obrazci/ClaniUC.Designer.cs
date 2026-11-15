namespace GymManager.Obrazci
{
    partial class ClaniUC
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
            this.btnProdaj = new GymManager.Kontrole.ZeleniGumb();
            this.btnUredi = new GymManager.Kontrole.ZeleniGumb();
            this.btnIzbrisi = new GymManager.Kontrole.ZeleniGumb();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtIskanje = new System.Windows.Forms.TextBox();
            this.lblIskanje = new System.Windows.Forms.Label();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvClani = new System.Windows.Forms.DataGridView();
            this.colSlika = new System.Windows.Forms.DataGridViewImageColumn();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClanarina = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVeljaDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStevilo = new System.Windows.Forms.Label();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClani)).BeginInit();
            this.SuspendLayout();
            //
            // pnlOrodja
            //
            this.pnlOrodja.Controls.Add(this.flpGumbi);
            this.pnlOrodja.Controls.Add(this.cmbFilter);
            this.pnlOrodja.Controls.Add(this.lblFilter);
            this.pnlOrodja.Controls.Add(this.txtIskanje);
            this.pnlOrodja.Controls.Add(this.lblIskanje);
            this.pnlOrodja.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrodja.Location = new System.Drawing.Point(0, 0);
            this.pnlOrodja.Name = "pnlOrodja";
            this.pnlOrodja.Size = new System.Drawing.Size(1100, 76);
            this.pnlOrodja.TabIndex = 0;
            //
            // flpGumbi
            //
            this.flpGumbi.Controls.Add(this.btnDodaj);
            this.flpGumbi.Controls.Add(this.btnProdaj);
            this.flpGumbi.Controls.Add(this.btnUredi);
            this.flpGumbi.Controls.Add(this.btnIzbrisi);
            this.flpGumbi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpGumbi.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpGumbi.Location = new System.Drawing.Point(540, 0);
            this.flpGumbi.Name = "flpGumbi";
            this.flpGumbi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpGumbi.Size = new System.Drawing.Size(560, 76);
            this.flpGumbi.TabIndex = 4;
            this.flpGumbi.WrapContents = false;
            //
            // btnDodaj
            //
            this.btnDodaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDodaj.Location = new System.Drawing.Point(427, 19);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Sekundarni = false;
            this.btnDodaj.Size = new System.Drawing.Size(130, 40);
            this.btnDodaj.TabIndex = 0;
            this.btnDodaj.Text = "+ Nov član";
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            //
            // btnProdaj
            //
            this.btnProdaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProdaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProdaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnProdaj.Location = new System.Drawing.Point(251, 19);
            this.btnProdaj.Name = "btnProdaj";
            this.btnProdaj.Sekundarni = true;
            this.btnProdaj.Size = new System.Drawing.Size(170, 40);
            this.btnProdaj.TabIndex = 1;
            this.btnProdaj.Text = "Prodaj članarino";
            this.btnProdaj.Click += new System.EventHandler(this.btnProdaj_Click);
            //
            // btnUredi
            //
            this.btnUredi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUredi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUredi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUredi.Location = new System.Drawing.Point(145, 19);
            this.btnUredi.Name = "btnUredi";
            this.btnUredi.Sekundarni = true;
            this.btnUredi.Size = new System.Drawing.Size(100, 40);
            this.btnUredi.TabIndex = 2;
            this.btnUredi.Text = "Uredi";
            this.btnUredi.Click += new System.EventHandler(this.btnUredi_Click);
            //
            // btnIzbrisi
            //
            this.btnIzbrisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzbrisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzbrisi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIzbrisi.Location = new System.Drawing.Point(29, 19);
            this.btnIzbrisi.Name = "btnIzbrisi";
            this.btnIzbrisi.Sekundarni = true;
            this.btnIzbrisi.Size = new System.Drawing.Size(110, 40);
            this.btnIzbrisi.TabIndex = 3;
            this.btnIzbrisi.Text = "Izbriši";
            this.btnIzbrisi.Click += new System.EventHandler(this.btnIzbrisi_Click);
            //
            // cmbFilter
            //
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilter.Location = new System.Drawing.Point(316, 26);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(210, 25);
            this.cmbFilter.TabIndex = 3;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            //
            // lblFilter
            //
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(314, 2);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(55, 19);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Tag = "sekundarno";
            this.lblFilter.Text = "Prikaži";
            //
            // txtIskanje
            //
            this.txtIskanje.Location = new System.Drawing.Point(0, 26);
            this.txtIskanje.Name = "txtIskanje";
            this.txtIskanje.Size = new System.Drawing.Size(300, 25);
            this.txtIskanje.TabIndex = 1;
            this.txtIskanje.TextChanged += new System.EventHandler(this.txtIskanje_TextChanged);
            //
            // lblIskanje
            //
            this.lblIskanje.AutoSize = true;
            this.lblIskanje.Location = new System.Drawing.Point(-2, 2);
            this.lblIskanje.Name = "lblIskanje";
            this.lblIskanje.Size = new System.Drawing.Size(179, 19);
            this.lblIskanje.TabIndex = 0;
            this.lblIskanje.Tag = "sekundarno";
            this.lblIskanje.Text = "Išči (ime, e-mail ali ID)";
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.dgvClani);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 532);
            this.pnlKartica.TabIndex = 1;
            //
            // dgvClani
            //
            this.dgvClani.AllowUserToAddRows = false;
            this.dgvClani.AllowUserToDeleteRows = false;
            this.dgvClani.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSlika,
            this.colId,
            this.colIme,
            this.colEmail,
            this.colTelefon,
            this.colClanarina,
            this.colVeljaDo,
            this.colStatus});
            this.dgvClani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClani.Location = new System.Drawing.Point(12, 12);
            this.dgvClani.MultiSelect = false;
            this.dgvClani.Name = "dgvClani";
            this.dgvClani.ReadOnly = true;
            this.dgvClani.RowHeadersVisible = false;
            this.dgvClani.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClani.Size = new System.Drawing.Size(1076, 508);
            this.dgvClani.TabIndex = 0;
            this.dgvClani.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClani_CellDoubleClick);
            this.dgvClani.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvClani_CellFormatting);
            //
            // colSlika
            //
            this.colSlika.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSlika.HeaderText = "";
            this.colSlika.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Normal;
            this.colSlika.Name = "colSlika";
            this.colSlika.ReadOnly = true;
            this.colSlika.Width = 52;
            //
            // colId
            //
            this.colId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 60;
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
            this.colStatus.FillWeight = 110F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            //
            // lblStevilo
            //
            this.lblStevilo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStevilo.Location = new System.Drawing.Point(0, 608);
            this.lblStevilo.Name = "lblStevilo";
            this.lblStevilo.Size = new System.Drawing.Size(1100, 32);
            this.lblStevilo.TabIndex = 2;
            this.lblStevilo.Tag = "sekundarno";
            this.lblStevilo.Text = "Prikazanih članov: 0";
            this.lblStevilo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // ClaniUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.lblStevilo);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "ClaniUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.pnlKartica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClani)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private System.Windows.Forms.Label lblIskanje;
        private System.Windows.Forms.TextBox txtIskanje;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnDodaj;
        private GymManager.Kontrole.ZeleniGumb btnProdaj;
        private GymManager.Kontrole.ZeleniGumb btnUredi;
        private GymManager.Kontrole.ZeleniGumb btnIzbrisi;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.DataGridView dgvClani;
        private System.Windows.Forms.DataGridViewImageColumn colSlika;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClanarina;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVeljaDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblStevilo;
    }
}
