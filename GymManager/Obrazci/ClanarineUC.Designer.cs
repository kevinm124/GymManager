namespace GymManager.Obrazci
{
    partial class ClanarineUC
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
            this.btnPodaljsaj = new GymManager.Kontrole.ZeleniGumb();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtIskanje = new System.Windows.Forms.TextBox();
            this.lblIskanje = new System.Windows.Forms.Label();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvClanarine = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVrsta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStevilo = new System.Windows.Forms.Label();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClanarine)).BeginInit();
            this.SuspendLayout();
            //
            // pnlOrodja
            //
            this.pnlOrodja.Controls.Add(this.flpGumbi);
            this.pnlOrodja.Controls.Add(this.cmbStatus);
            this.pnlOrodja.Controls.Add(this.lblStatus);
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
            this.flpGumbi.Controls.Add(this.btnPodaljsaj);
            this.flpGumbi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpGumbi.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpGumbi.Location = new System.Drawing.Point(800, 0);
            this.flpGumbi.Name = "flpGumbi";
            this.flpGumbi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpGumbi.Size = new System.Drawing.Size(300, 76);
            this.flpGumbi.TabIndex = 4;
            this.flpGumbi.WrapContents = false;
            //
            // btnPodaljsaj
            //
            this.btnPodaljsaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPodaljsaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPodaljsaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPodaljsaj.Location = new System.Drawing.Point(97, 19);
            this.btnPodaljsaj.Name = "btnPodaljsaj";
            this.btnPodaljsaj.Sekundarni = false;
            this.btnPodaljsaj.Size = new System.Drawing.Size(200, 40);
            this.btnPodaljsaj.TabIndex = 0;
            this.btnPodaljsaj.Text = "Podaljšaj članarino";
            this.btnPodaljsaj.Click += new System.EventHandler(this.btnPodaljsaj_Click);
            //
            // cmbStatus
            //
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Location = new System.Drawing.Point(316, 26);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(210, 25);
            this.cmbStatus.TabIndex = 3;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(314, 2);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(48, 19);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Tag = "sekundarno";
            this.lblStatus.Text = "Status";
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
            this.lblIskanje.Size = new System.Drawing.Size(151, 19);
            this.lblIskanje.TabIndex = 0;
            this.lblIskanje.Tag = "sekundarno";
            this.lblIskanje.Text = "Išči (ime ali e-mail)";
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.dgvClanarine);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 532);
            this.pnlKartica.TabIndex = 1;
            //
            // dgvClanarine
            //
            this.dgvClanarine.AllowUserToAddRows = false;
            this.dgvClanarine.AllowUserToDeleteRows = false;
            this.dgvClanarine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colClan,
            this.colVrsta,
            this.colOd,
            this.colDo,
            this.colCena,
            this.colStatus});
            this.dgvClanarine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClanarine.Location = new System.Drawing.Point(12, 12);
            this.dgvClanarine.MultiSelect = false;
            this.dgvClanarine.Name = "dgvClanarine";
            this.dgvClanarine.ReadOnly = true;
            this.dgvClanarine.RowHeadersVisible = false;
            this.dgvClanarine.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClanarine.Size = new System.Drawing.Size(1076, 508);
            this.dgvClanarine.TabIndex = 0;
            this.dgvClanarine.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvClanarine_CellFormatting);
            //
            // colId
            //
            this.colId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 60;
            //
            // colClan
            //
            this.colClan.FillWeight = 150F;
            this.colClan.HeaderText = "Član";
            this.colClan.Name = "colClan";
            this.colClan.ReadOnly = true;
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
            // lblStevilo
            //
            this.lblStevilo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStevilo.Location = new System.Drawing.Point(0, 608);
            this.lblStevilo.Name = "lblStevilo";
            this.lblStevilo.Size = new System.Drawing.Size(1100, 32);
            this.lblStevilo.TabIndex = 2;
            this.lblStevilo.Tag = "sekundarno";
            this.lblStevilo.Text = "Prikazanih članarin: 0";
            this.lblStevilo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // ClanarineUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.lblStevilo);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "ClanarineUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.pnlKartica.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClanarine)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private System.Windows.Forms.Label lblIskanje;
        private System.Windows.Forms.TextBox txtIskanje;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnPodaljsaj;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.DataGridView dgvClanarine;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVrsta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblStevilo;
    }
}
