namespace GymManager.Obrazci
{
    partial class CakajocaPlacilaUC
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
            this.btnPotrdi = new GymManager.Kontrole.ZeleniGumb();
            this.cmbNacin = new System.Windows.Forms.ComboBox();
            this.lblNacin = new System.Windows.Forms.Label();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.lblOpis = new System.Windows.Forms.Label();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvCakajoce = new System.Windows.Forms.DataGridView();
            this.colClan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVrsta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegistriran = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStevilo = new System.Windows.Forms.Label();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCakajoce)).BeginInit();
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
            this.flpGumbi.Controls.Add(this.btnPotrdi);
            this.flpGumbi.Controls.Add(this.cmbNacin);
            this.flpGumbi.Controls.Add(this.lblNacin);
            this.flpGumbi.Controls.Add(this.btnPreklici);
            this.flpGumbi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpGumbi.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpGumbi.Location = new System.Drawing.Point(530, 0);
            this.flpGumbi.Name = "flpGumbi";
            this.flpGumbi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpGumbi.Size = new System.Drawing.Size(570, 76);
            this.flpGumbi.TabIndex = 1;
            this.flpGumbi.WrapContents = false;
            //
            // btnPotrdi
            //
            this.btnPotrdi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPotrdi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPotrdi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPotrdi.Location = new System.Drawing.Point(397, 19);
            this.btnPotrdi.Name = "btnPotrdi";
            this.btnPotrdi.Sekundarni = false;
            this.btnPotrdi.Size = new System.Drawing.Size(170, 40);
            this.btnPotrdi.TabIndex = 0;
            this.btnPotrdi.Text = "Potrdi plačilo";
            this.btnPotrdi.Click += new System.EventHandler(this.btnPotrdi_Click);
            //
            // cmbNacin
            //
            this.cmbNacin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNacin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbNacin.Items.AddRange(new object[] {
            "Gotovina",
            "Kartica"});
            this.cmbNacin.Location = new System.Drawing.Point(255, 26);
            this.cmbNacin.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.cmbNacin.Name = "cmbNacin";
            this.cmbNacin.Size = new System.Drawing.Size(136, 25);
            this.cmbNacin.TabIndex = 1;
            //
            // lblNacin
            //
            this.lblNacin.AutoSize = true;
            this.lblNacin.Location = new System.Drawing.Point(198, 29);
            this.lblNacin.Margin = new System.Windows.Forms.Padding(3, 13, 0, 0);
            this.lblNacin.Name = "lblNacin";
            this.lblNacin.Size = new System.Drawing.Size(54, 19);
            this.lblNacin.TabIndex = 2;
            this.lblNacin.Tag = "sekundarno";
            this.lblNacin.Text = "Način:";
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPreklici.Location = new System.Drawing.Point(22, 19);
            this.btnPreklici.Margin = new System.Windows.Forms.Padding(3, 3, 24, 3);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(150, 40);
            this.btnPreklici.TabIndex = 3;
            this.btnPreklici.Text = "Prekliči članarino";
            this.btnPreklici.Click += new System.EventHandler(this.btnPreklici_Click);
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(-2, 14);
            this.lblOpis.MaximumSize = new System.Drawing.Size(500, 0);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(480, 38);
            this.lblOpis.TabIndex = 0;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Gostje, ki so se registrirali na začetni strani in izbrali članarino. Ko član pride in plača, izberi način plačila in klikni Potrdi plačilo.";
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.dgvCakajoce);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 532);
            this.pnlKartica.TabIndex = 1;
            //
            // dgvCakajoce
            //
            this.dgvCakajoce.AllowUserToAddRows = false;
            this.dgvCakajoce.AllowUserToDeleteRows = false;
            this.dgvCakajoce.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colClan,
            this.colEmail,
            this.colVrsta,
            this.colCena,
            this.colRegistriran});
            this.dgvCakajoce.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCakajoce.Location = new System.Drawing.Point(12, 12);
            this.dgvCakajoce.MultiSelect = false;
            this.dgvCakajoce.Name = "dgvCakajoce";
            this.dgvCakajoce.ReadOnly = true;
            this.dgvCakajoce.RowHeadersVisible = false;
            this.dgvCakajoce.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCakajoce.Size = new System.Drawing.Size(1076, 508);
            this.dgvCakajoce.TabIndex = 0;
            //
            // colClan
            //
            this.colClan.FillWeight = 140F;
            this.colClan.HeaderText = "Član";
            this.colClan.Name = "colClan";
            this.colClan.ReadOnly = true;
            //
            // colEmail
            //
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "E-mail";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            //
            // colVrsta
            //
            this.colVrsta.HeaderText = "Članarina";
            this.colVrsta.Name = "colVrsta";
            this.colVrsta.ReadOnly = true;
            //
            // colCena
            //
            this.colCena.FillWeight = 80F;
            this.colCena.HeaderText = "Za plačilo";
            this.colCena.Name = "colCena";
            this.colCena.ReadOnly = true;
            //
            // colRegistriran
            //
            this.colRegistriran.HeaderText = "Registriran";
            this.colRegistriran.Name = "colRegistriran";
            this.colRegistriran.ReadOnly = true;
            //
            // lblStevilo
            //
            this.lblStevilo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStevilo.Location = new System.Drawing.Point(0, 608);
            this.lblStevilo.Name = "lblStevilo";
            this.lblStevilo.Size = new System.Drawing.Size(1100, 32);
            this.lblStevilo.TabIndex = 2;
            this.lblStevilo.Tag = "sekundarno";
            this.lblStevilo.Text = "Čakajočih plačil: 0";
            this.lblStevilo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // CakajocaPlacilaUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.lblStevilo);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "CakajocaPlacilaUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.flpGumbi.PerformLayout();
            this.pnlKartica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCakajoce)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnPotrdi;
        private System.Windows.Forms.ComboBox cmbNacin;
        private System.Windows.Forms.Label lblNacin;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.DataGridView dgvCakajoce;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVrsta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegistriran;
        private System.Windows.Forms.Label lblStevilo;
    }
}
