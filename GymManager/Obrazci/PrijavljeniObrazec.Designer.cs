namespace GymManager.Obrazci
{
    partial class PrijavljeniObrazec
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
            this.pnlTermin = new GymManager.Kontrole.ZaobljenPanel();
            this.lblZasedenost = new System.Windows.Forms.Label();
            this.lblPodrobnosti = new System.Windows.Forms.Label();
            this.lblVadba = new System.Windows.Forms.Label();
            this.lblPrijavljeni = new System.Windows.Forms.Label();
            this.pnlTabela = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvPrijavljeni = new System.Windows.Forms.DataGridView();
            this.colIme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrijavljen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblClan = new System.Windows.Forms.Label();
            this.cmbClan = new System.Windows.Forms.ComboBox();
            this.btnPrijaviClana = new GymManager.Kontrole.ZeleniGumb();
            this.btnOdjaviClana = new GymManager.Kontrole.ZeleniGumb();
            this.btnZapri = new GymManager.Kontrole.ZeleniGumb();
            this.pnlTermin.SuspendLayout();
            this.pnlTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrijavljeni)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTermin
            //
            this.pnlTermin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTermin.Controls.Add(this.lblZasedenost);
            this.pnlTermin.Controls.Add(this.lblPodrobnosti);
            this.pnlTermin.Controls.Add(this.lblVadba);
            this.pnlTermin.Location = new System.Drawing.Point(32, 24);
            this.pnlTermin.Name = "pnlTermin";
            this.pnlTermin.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTermin.Polmer = 14;
            this.pnlTermin.Size = new System.Drawing.Size(616, 92);
            this.pnlTermin.TabIndex = 0;
            //
            // lblZasedenost
            //
            this.lblZasedenost.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblZasedenost.Location = new System.Drawing.Point(456, 24);
            this.lblZasedenost.Name = "lblZasedenost";
            this.lblZasedenost.Size = new System.Drawing.Size(140, 40);
            this.lblZasedenost.TabIndex = 2;
            this.lblZasedenost.Tag = "poudarek";
            this.lblZasedenost.Text = "0/12";
            this.lblZasedenost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblPodrobnosti
            //
            this.lblPodrobnosti.AutoSize = true;
            this.lblPodrobnosti.Location = new System.Drawing.Point(20, 52);
            this.lblPodrobnosti.Name = "lblPodrobnosti";
            this.lblPodrobnosti.Size = new System.Drawing.Size(100, 19);
            this.lblPodrobnosti.TabIndex = 1;
            this.lblPodrobnosti.Tag = "sekundarno";
            this.lblPodrobnosti.Text = "(podrobnosti)";
            //
            // lblVadba
            //
            this.lblVadba.AutoSize = true;
            this.lblVadba.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblVadba.Location = new System.Drawing.Point(18, 18);
            this.lblVadba.Name = "lblVadba";
            this.lblVadba.Size = new System.Drawing.Size(70, 25);
            this.lblVadba.TabIndex = 0;
            this.lblVadba.Text = "(vadba)";
            //
            // lblPrijavljeni
            //
            this.lblPrijavljeni.AutoSize = true;
            this.lblPrijavljeni.Location = new System.Drawing.Point(30, 132);
            this.lblPrijavljeni.Name = "lblPrijavljeni";
            this.lblPrijavljeni.Size = new System.Drawing.Size(120, 19);
            this.lblPrijavljeni.TabIndex = 1;
            this.lblPrijavljeni.Tag = "podnaslov";
            this.lblPrijavljeni.Text = "Prijavljeni člani";
            //
            // pnlTabela
            //
            this.pnlTabela.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTabela.Controls.Add(this.dgvPrijavljeni);
            this.pnlTabela.Location = new System.Drawing.Point(32, 166);
            this.pnlTabela.Name = "pnlTabela";
            this.pnlTabela.Padding = new System.Windows.Forms.Padding(12);
            this.pnlTabela.Polmer = 14;
            this.pnlTabela.Size = new System.Drawing.Size(616, 260);
            this.pnlTabela.TabIndex = 2;
            //
            // dgvPrijavljeni
            //
            this.dgvPrijavljeni.AllowUserToAddRows = false;
            this.dgvPrijavljeni.AllowUserToDeleteRows = false;
            this.dgvPrijavljeni.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIme,
            this.colEmail,
            this.colPrijavljen});
            this.dgvPrijavljeni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrijavljeni.Location = new System.Drawing.Point(12, 12);
            this.dgvPrijavljeni.MultiSelect = false;
            this.dgvPrijavljeni.Name = "dgvPrijavljeni";
            this.dgvPrijavljeni.ReadOnly = true;
            this.dgvPrijavljeni.RowHeadersVisible = false;
            this.dgvPrijavljeni.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrijavljeni.Size = new System.Drawing.Size(592, 236);
            this.dgvPrijavljeni.TabIndex = 0;
            //
            // colIme
            //
            this.colIme.HeaderText = "Član";
            this.colIme.Name = "colIme";
            this.colIme.ReadOnly = true;
            //
            // colEmail
            //
            this.colEmail.FillWeight = 130F;
            this.colEmail.HeaderText = "E-mail";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            //
            // colPrijavljen
            //
            this.colPrijavljen.FillWeight = 80F;
            this.colPrijavljen.HeaderText = "Prijavljen";
            this.colPrijavljen.Name = "colPrijavljen";
            this.colPrijavljen.ReadOnly = true;
            //
            // lblClan
            //
            this.lblClan.AutoSize = true;
            this.lblClan.Location = new System.Drawing.Point(30, 444);
            this.lblClan.Name = "lblClan";
            this.lblClan.Size = new System.Drawing.Size(260, 19);
            this.lblClan.TabIndex = 3;
            this.lblClan.Text = "Prijavi člana (vpiši ime ali e-mail)";
            //
            // cmbClan
            //
            this.cmbClan.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbClan.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbClan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbClan.Location = new System.Drawing.Point(32, 468);
            this.cmbClan.Name = "cmbClan";
            this.cmbClan.Size = new System.Drawing.Size(410, 25);
            this.cmbClan.TabIndex = 4;
            //
            // btnPrijaviClana
            //
            this.btnPrijaviClana.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrijaviClana.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrijaviClana.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrijaviClana.Location = new System.Drawing.Point(456, 460);
            this.btnPrijaviClana.Name = "btnPrijaviClana";
            this.btnPrijaviClana.Sekundarni = false;
            this.btnPrijaviClana.Size = new System.Drawing.Size(192, 40);
            this.btnPrijaviClana.TabIndex = 5;
            this.btnPrijaviClana.Text = "+ Prijavi";
            this.btnPrijaviClana.Click += new System.EventHandler(this.btnPrijaviClana_Click);
            //
            // btnOdjaviClana
            //
            this.btnOdjaviClana.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdjaviClana.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjaviClana.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdjaviClana.Location = new System.Drawing.Point(32, 524);
            this.btnOdjaviClana.Name = "btnOdjaviClana";
            this.btnOdjaviClana.Sekundarni = true;
            this.btnOdjaviClana.Size = new System.Drawing.Size(296, 44);
            this.btnOdjaviClana.TabIndex = 6;
            this.btnOdjaviClana.Text = "Odjavi izbranega člana";
            this.btnOdjaviClana.Click += new System.EventHandler(this.btnOdjaviClana_Click);
            //
            // btnZapri
            //
            this.btnZapri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZapri.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnZapri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZapri.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnZapri.Location = new System.Drawing.Point(352, 524);
            this.btnZapri.Name = "btnZapri";
            this.btnZapri.Sekundarni = true;
            this.btnZapri.Size = new System.Drawing.Size(296, 44);
            this.btnZapri.TabIndex = 7;
            this.btnZapri.Text = "Zapri";
            //
            // PrijavljeniObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnZapri;
            this.ClientSize = new System.Drawing.Size(680, 596);
            this.Controls.Add(this.pnlTermin);
            this.Controls.Add(this.lblPrijavljeni);
            this.Controls.Add(this.pnlTabela);
            this.Controls.Add(this.lblClan);
            this.Controls.Add(this.cmbClan);
            this.Controls.Add(this.btnPrijaviClana);
            this.Controls.Add(this.btnOdjaviClana);
            this.Controls.Add(this.btnZapri);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PrijavljeniObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – prijavljeni na vadbo";
            this.pnlTermin.ResumeLayout(false);
            this.pnlTermin.PerformLayout();
            this.pnlTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrijavljeni)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlTermin;
        private System.Windows.Forms.Label lblVadba;
        private System.Windows.Forms.Label lblPodrobnosti;
        private System.Windows.Forms.Label lblZasedenost;
        private System.Windows.Forms.Label lblPrijavljeni;
        private GymManager.Kontrole.ZaobljenPanel pnlTabela;
        private System.Windows.Forms.DataGridView dgvPrijavljeni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIme;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrijavljen;
        private System.Windows.Forms.Label lblClan;
        private System.Windows.Forms.ComboBox cmbClan;
        private GymManager.Kontrole.ZeleniGumb btnPrijaviClana;
        private GymManager.Kontrole.ZeleniGumb btnOdjaviClana;
        private GymManager.Kontrole.ZeleniGumb btnZapri;
    }
}
