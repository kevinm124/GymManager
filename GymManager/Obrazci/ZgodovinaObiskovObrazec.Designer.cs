namespace GymManager.Obrazci
{
    partial class ZgodovinaObiskovObrazec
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
            this.lblOd = new System.Windows.Forms.Label();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.lblDo = new System.Windows.Forms.Label();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.lblIskanje = new System.Windows.Forms.Label();
            this.txtIskanje = new System.Windows.Forms.TextBox();
            this.pnlTabela = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvObiski = new System.Windows.Forms.DataGridView();
            this.colDatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrihod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOdhod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrajanje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVpisal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSkupaj = new System.Windows.Forms.Label();
            this.btnZapri = new GymManager.Kontrole.ZeleniGumb();
            this.pnlTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObiski)).BeginInit();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(140, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Zgodovina obiskov";
            //
            // lblOd
            //
            this.lblOd.AutoSize = true;
            this.lblOd.Location = new System.Drawing.Point(30, 68);
            this.lblOd.Name = "lblOd";
            this.lblOd.Size = new System.Drawing.Size(27, 19);
            this.lblOd.TabIndex = 1;
            this.lblOd.Text = "Od";
            //
            // dtpOd
            //
            this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOd.Location = new System.Drawing.Point(32, 90);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(180, 25);
            this.dtpOd.TabIndex = 2;
            this.dtpOd.ValueChanged += new System.EventHandler(this.Filter_Spremenjen);
            //
            // lblDo
            //
            this.lblDo.AutoSize = true;
            this.lblDo.Location = new System.Drawing.Point(228, 68);
            this.lblDo.Name = "lblDo";
            this.lblDo.Size = new System.Drawing.Size(27, 19);
            this.lblDo.TabIndex = 3;
            this.lblDo.Text = "Do";
            //
            // dtpDo
            //
            this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDo.Location = new System.Drawing.Point(230, 90);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(180, 25);
            this.dtpDo.TabIndex = 4;
            this.dtpDo.ValueChanged += new System.EventHandler(this.Filter_Spremenjen);
            //
            // lblIskanje
            //
            this.lblIskanje.AutoSize = true;
            this.lblIskanje.Location = new System.Drawing.Point(426, 68);
            this.lblIskanje.Name = "lblIskanje";
            this.lblIskanje.Size = new System.Drawing.Size(151, 19);
            this.lblIskanje.TabIndex = 5;
            this.lblIskanje.Text = "Išči (ime ali e-mail)";
            //
            // txtIskanje
            //
            this.txtIskanje.Location = new System.Drawing.Point(428, 90);
            this.txtIskanje.Name = "txtIskanje";
            this.txtIskanje.Size = new System.Drawing.Size(440, 25);
            this.txtIskanje.TabIndex = 6;
            this.txtIskanje.TextChanged += new System.EventHandler(this.Filter_Spremenjen);
            //
            // pnlTabela
            //
            this.pnlTabela.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTabela.Controls.Add(this.dgvObiski);
            this.pnlTabela.Location = new System.Drawing.Point(32, 136);
            this.pnlTabela.Name = "pnlTabela";
            this.pnlTabela.Padding = new System.Windows.Forms.Padding(12);
            this.pnlTabela.Polmer = 14;
            this.pnlTabela.Size = new System.Drawing.Size(836, 420);
            this.pnlTabela.TabIndex = 7;
            //
            // dgvObiski
            //
            this.dgvObiski.AllowUserToAddRows = false;
            this.dgvObiski.AllowUserToDeleteRows = false;
            this.dgvObiski.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDatum,
            this.colClan,
            this.colPrihod,
            this.colOdhod,
            this.colTrajanje,
            this.colVpisal});
            this.dgvObiski.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvObiski.Location = new System.Drawing.Point(12, 12);
            this.dgvObiski.MultiSelect = false;
            this.dgvObiski.Name = "dgvObiski";
            this.dgvObiski.ReadOnly = true;
            this.dgvObiski.RowHeadersVisible = false;
            this.dgvObiski.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvObiski.Size = new System.Drawing.Size(812, 396);
            this.dgvObiski.TabIndex = 0;
            //
            // colDatum
            //
            this.colDatum.FillWeight = 80F;
            this.colDatum.HeaderText = "Datum";
            this.colDatum.Name = "colDatum";
            this.colDatum.ReadOnly = true;
            //
            // colClan
            //
            this.colClan.FillWeight = 130F;
            this.colClan.HeaderText = "Član";
            this.colClan.Name = "colClan";
            this.colClan.ReadOnly = true;
            //
            // colPrihod
            //
            this.colPrihod.FillWeight = 60F;
            this.colPrihod.HeaderText = "Prihod";
            this.colPrihod.Name = "colPrihod";
            this.colPrihod.ReadOnly = true;
            //
            // colOdhod
            //
            this.colOdhod.FillWeight = 60F;
            this.colOdhod.HeaderText = "Odhod";
            this.colOdhod.Name = "colOdhod";
            this.colOdhod.ReadOnly = true;
            //
            // colTrajanje
            //
            this.colTrajanje.FillWeight = 70F;
            this.colTrajanje.HeaderText = "Trajanje";
            this.colTrajanje.Name = "colTrajanje";
            this.colTrajanje.ReadOnly = true;
            //
            // colVpisal
            //
            this.colVpisal.HeaderText = "Vpisal";
            this.colVpisal.Name = "colVpisal";
            this.colVpisal.ReadOnly = true;
            //
            // lblSkupaj
            //
            this.lblSkupaj.AutoSize = true;
            this.lblSkupaj.Location = new System.Drawing.Point(30, 580);
            this.lblSkupaj.Name = "lblSkupaj";
            this.lblSkupaj.Size = new System.Drawing.Size(120, 19);
            this.lblSkupaj.TabIndex = 8;
            this.lblSkupaj.Tag = "sekundarno";
            this.lblSkupaj.Text = "Obiskov: 0";
            //
            // btnZapri
            //
            this.btnZapri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZapri.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnZapri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZapri.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnZapri.Location = new System.Drawing.Point(708, 570);
            this.btnZapri.Name = "btnZapri";
            this.btnZapri.Sekundarni = true;
            this.btnZapri.Size = new System.Drawing.Size(160, 42);
            this.btnZapri.TabIndex = 9;
            this.btnZapri.Text = "Zapri";
            //
            // ZgodovinaObiskovObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnZapri;
            this.ClientSize = new System.Drawing.Size(900, 636);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblOd);
            this.Controls.Add(this.dtpOd);
            this.Controls.Add(this.lblDo);
            this.Controls.Add(this.dtpDo);
            this.Controls.Add(this.lblIskanje);
            this.Controls.Add(this.txtIskanje);
            this.Controls.Add(this.pnlTabela);
            this.Controls.Add(this.lblSkupaj);
            this.Controls.Add(this.btnZapri);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ZgodovinaObiskovObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – zgodovina obiskov";
            this.pnlTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvObiski)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.Label lblIskanje;
        private System.Windows.Forms.TextBox txtIskanje;
        private GymManager.Kontrole.ZaobljenPanel pnlTabela;
        private System.Windows.Forms.DataGridView dgvObiski;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrihod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOdhod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrajanje;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVpisal;
        private System.Windows.Forms.Label lblSkupaj;
        private GymManager.Kontrole.ZeleniGumb btnZapri;
    }
}
