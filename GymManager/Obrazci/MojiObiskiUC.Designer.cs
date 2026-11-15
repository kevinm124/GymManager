namespace GymManager.Obrazci
{
    partial class MojiObiskiUC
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
            this.pnlTaMesec = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPrimerjava = new System.Windows.Forms.Label();
            this.lblTaMesec = new System.Windows.Forms.Label();
            this.lblTaMesecNaslov = new System.Windows.Forms.Label();
            this.pnlSkupaj = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPovprecno = new System.Windows.Forms.Label();
            this.lblSkupaj = new System.Windows.Forms.Label();
            this.lblSkupajNaslov = new System.Windows.Forms.Label();
            this.pnlZadnji = new GymManager.Kontrole.ZaobljenPanel();
            this.lblZadnjiUra = new System.Windows.Forms.Label();
            this.lblZadnji = new System.Windows.Forms.Label();
            this.lblZadnjiNaslov = new System.Windows.Forms.Label();
            this.lblSeznam = new System.Windows.Forms.Label();
            this.pnlTabela = new GymManager.Kontrole.ZaobljenPanel();
            this.dgvObiski = new System.Windows.Forms.DataGridView();
            this.colDatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrihod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOdhod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrajanje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTaMesec.SuspendLayout();
            this.pnlSkupaj.SuspendLayout();
            this.pnlZadnji.SuspendLayout();
            this.pnlTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObiski)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTaMesec
            //
            this.pnlTaMesec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTaMesec.Controls.Add(this.lblPrimerjava);
            this.pnlTaMesec.Controls.Add(this.lblTaMesec);
            this.pnlTaMesec.Controls.Add(this.lblTaMesecNaslov);
            this.pnlTaMesec.Location = new System.Drawing.Point(0, 0);
            this.pnlTaMesec.Name = "pnlTaMesec";
            this.pnlTaMesec.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTaMesec.Polmer = 14;
            this.pnlTaMesec.Size = new System.Drawing.Size(224, 136);
            this.pnlTaMesec.TabIndex = 0;
            //
            // lblPrimerjava
            //
            this.lblPrimerjava.AutoSize = true;
            this.lblPrimerjava.Location = new System.Drawing.Point(20, 100);
            this.lblPrimerjava.Name = "lblPrimerjava";
            this.lblPrimerjava.Size = new System.Drawing.Size(120, 19);
            this.lblPrimerjava.TabIndex = 2;
            this.lblPrimerjava.Tag = "sekundarno";
            this.lblPrimerjava.Text = "(prejšnji mesec)";
            //
            // lblTaMesec
            //
            this.lblTaMesec.AutoSize = true;
            this.lblTaMesec.Font = new System.Drawing.Font("Segoe UI Semibold", 28F);
            this.lblTaMesec.Location = new System.Drawing.Point(14, 42);
            this.lblTaMesec.Name = "lblTaMesec";
            this.lblTaMesec.Size = new System.Drawing.Size(42, 51);
            this.lblTaMesec.TabIndex = 1;
            this.lblTaMesec.Tag = "poudarek";
            this.lblTaMesec.Text = "0";
            //
            // lblTaMesecNaslov
            //
            this.lblTaMesecNaslov.AutoSize = true;
            this.lblTaMesecNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblTaMesecNaslov.Name = "lblTaMesecNaslov";
            this.lblTaMesecNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblTaMesecNaslov.TabIndex = 0;
            this.lblTaMesecNaslov.Tag = "sekundarno";
            this.lblTaMesecNaslov.Text = "Obiski ta mesec";
            //
            // pnlSkupaj
            //
            this.pnlSkupaj.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlSkupaj.Controls.Add(this.lblPovprecno);
            this.pnlSkupaj.Controls.Add(this.lblSkupaj);
            this.pnlSkupaj.Controls.Add(this.lblSkupajNaslov);
            this.pnlSkupaj.Location = new System.Drawing.Point(240, 0);
            this.pnlSkupaj.Name = "pnlSkupaj";
            this.pnlSkupaj.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSkupaj.Polmer = 14;
            this.pnlSkupaj.Size = new System.Drawing.Size(224, 136);
            this.pnlSkupaj.TabIndex = 1;
            //
            // lblPovprecno
            //
            this.lblPovprecno.AutoSize = true;
            this.lblPovprecno.Location = new System.Drawing.Point(20, 100);
            this.lblPovprecno.Name = "lblPovprecno";
            this.lblPovprecno.Size = new System.Drawing.Size(120, 19);
            this.lblPovprecno.TabIndex = 2;
            this.lblPovprecno.Tag = "sekundarno";
            this.lblPovprecno.Text = "(povprečno)";
            //
            // lblSkupaj
            //
            this.lblSkupaj.AutoSize = true;
            this.lblSkupaj.Font = new System.Drawing.Font("Segoe UI Semibold", 28F);
            this.lblSkupaj.Location = new System.Drawing.Point(14, 42);
            this.lblSkupaj.Name = "lblSkupaj";
            this.lblSkupaj.Size = new System.Drawing.Size(42, 51);
            this.lblSkupaj.TabIndex = 1;
            this.lblSkupaj.Text = "0";
            //
            // lblSkupajNaslov
            //
            this.lblSkupajNaslov.AutoSize = true;
            this.lblSkupajNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblSkupajNaslov.Name = "lblSkupajNaslov";
            this.lblSkupajNaslov.Size = new System.Drawing.Size(100, 19);
            this.lblSkupajNaslov.TabIndex = 0;
            this.lblSkupajNaslov.Tag = "sekundarno";
            this.lblSkupajNaslov.Text = "Vseh obiskov";
            //
            // pnlZadnji
            //
            this.pnlZadnji.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlZadnji.Controls.Add(this.lblZadnjiUra);
            this.pnlZadnji.Controls.Add(this.lblZadnji);
            this.pnlZadnji.Controls.Add(this.lblZadnjiNaslov);
            this.pnlZadnji.Location = new System.Drawing.Point(480, 0);
            this.pnlZadnji.Name = "pnlZadnji";
            this.pnlZadnji.Padding = new System.Windows.Forms.Padding(16);
            this.pnlZadnji.Polmer = 14;
            this.pnlZadnji.Size = new System.Drawing.Size(240, 136);
            this.pnlZadnji.TabIndex = 2;
            //
            // lblZadnjiUra
            //
            this.lblZadnjiUra.AutoSize = true;
            this.lblZadnjiUra.Location = new System.Drawing.Point(20, 100);
            this.lblZadnjiUra.Name = "lblZadnjiUra";
            this.lblZadnjiUra.Size = new System.Drawing.Size(80, 19);
            this.lblZadnjiUra.TabIndex = 2;
            this.lblZadnjiUra.Tag = "sekundarno";
            this.lblZadnjiUra.Text = "(ura)";
            //
            // lblZadnji
            //
            this.lblZadnji.AutoSize = true;
            this.lblZadnji.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblZadnji.Location = new System.Drawing.Point(16, 50);
            this.lblZadnji.Name = "lblZadnji";
            this.lblZadnji.Size = new System.Drawing.Size(80, 32);
            this.lblZadnji.TabIndex = 1;
            this.lblZadnji.Text = "–";
            //
            // lblZadnjiNaslov
            //
            this.lblZadnjiNaslov.AutoSize = true;
            this.lblZadnjiNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblZadnjiNaslov.Name = "lblZadnjiNaslov";
            this.lblZadnjiNaslov.Size = new System.Drawing.Size(90, 19);
            this.lblZadnjiNaslov.TabIndex = 0;
            this.lblZadnjiNaslov.Tag = "sekundarno";
            this.lblZadnjiNaslov.Text = "Zadnji obisk";
            //
            // lblSeznam
            //
            this.lblSeznam.AutoSize = true;
            this.lblSeznam.Location = new System.Drawing.Point(0, 156);
            this.lblSeznam.Name = "lblSeznam";
            this.lblSeznam.Size = new System.Drawing.Size(100, 19);
            this.lblSeznam.TabIndex = 3;
            this.lblSeznam.Tag = "podnaslov";
            this.lblSeznam.Text = "Moji obiski";
            //
            // pnlTabela
            //
            this.pnlTabela.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlTabela.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTabela.Controls.Add(this.dgvObiski);
            this.pnlTabela.Location = new System.Drawing.Point(0, 192);
            this.pnlTabela.Name = "pnlTabela";
            this.pnlTabela.Padding = new System.Windows.Forms.Padding(12);
            this.pnlTabela.Polmer = 14;
            this.pnlTabela.Size = new System.Drawing.Size(720, 448);
            this.pnlTabela.TabIndex = 4;
            //
            // dgvObiski
            //
            this.dgvObiski.AllowUserToAddRows = false;
            this.dgvObiski.AllowUserToDeleteRows = false;
            this.dgvObiski.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDatum,
            this.colPrihod,
            this.colOdhod,
            this.colTrajanje});
            this.dgvObiski.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvObiski.Location = new System.Drawing.Point(12, 12);
            this.dgvObiski.MultiSelect = false;
            this.dgvObiski.Name = "dgvObiski";
            this.dgvObiski.ReadOnly = true;
            this.dgvObiski.RowHeadersVisible = false;
            this.dgvObiski.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvObiski.Size = new System.Drawing.Size(696, 424);
            this.dgvObiski.TabIndex = 0;
            //
            // colDatum
            //
            this.colDatum.HeaderText = "Datum";
            this.colDatum.Name = "colDatum";
            this.colDatum.ReadOnly = true;
            //
            // colPrihod
            //
            this.colPrihod.HeaderText = "Prihod";
            this.colPrihod.Name = "colPrihod";
            this.colPrihod.ReadOnly = true;
            //
            // colOdhod
            //
            this.colOdhod.HeaderText = "Odhod";
            this.colOdhod.Name = "colOdhod";
            this.colOdhod.ReadOnly = true;
            //
            // colTrajanje
            //
            this.colTrajanje.HeaderText = "Trajanje";
            this.colTrajanje.Name = "colTrajanje";
            this.colTrajanje.ReadOnly = true;
            //
            // MojiObiskiUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlTaMesec);
            this.Controls.Add(this.pnlSkupaj);
            this.Controls.Add(this.pnlZadnji);
            this.Controls.Add(this.lblSeznam);
            this.Controls.Add(this.pnlTabela);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "MojiObiskiUC";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlTaMesec.ResumeLayout(false);
            this.pnlTaMesec.PerformLayout();
            this.pnlSkupaj.ResumeLayout(false);
            this.pnlSkupaj.PerformLayout();
            this.pnlZadnji.ResumeLayout(false);
            this.pnlZadnji.PerformLayout();
            this.pnlTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvObiski)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlTaMesec;
        private System.Windows.Forms.Label lblTaMesecNaslov;
        private System.Windows.Forms.Label lblTaMesec;
        private System.Windows.Forms.Label lblPrimerjava;
        private GymManager.Kontrole.ZaobljenPanel pnlSkupaj;
        private System.Windows.Forms.Label lblSkupajNaslov;
        private System.Windows.Forms.Label lblSkupaj;
        private System.Windows.Forms.Label lblPovprecno;
        private GymManager.Kontrole.ZaobljenPanel pnlZadnji;
        private System.Windows.Forms.Label lblZadnjiNaslov;
        private System.Windows.Forms.Label lblZadnji;
        private System.Windows.Forms.Label lblZadnjiUra;
        private System.Windows.Forms.Label lblSeznam;
        private GymManager.Kontrole.ZaobljenPanel pnlTabela;
        private System.Windows.Forms.DataGridView dgvObiski;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrihod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOdhod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrajanje;
    }
}
