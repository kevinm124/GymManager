namespace GymManager.Obrazci
{
    partial class NadzornaPloscaUC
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlClani = new GymManager.Kontrole.ZaobljenPanel();
            this.lblClaniNaslov = new System.Windows.Forms.Label();
            this.lblClani = new System.Windows.Forms.Label();
            this.lblCakajo = new System.Windows.Forms.Label();
            this.pnlDanes = new GymManager.Kontrole.ZaobljenPanel();
            this.lblDanesNaslov = new System.Windows.Forms.Label();
            this.lblDanes = new System.Windows.Forms.Label();
            this.lblDanesObiskov = new System.Windows.Forms.Label();
            this.pnlMesec = new GymManager.Kontrole.ZaobljenPanel();
            this.lblMesecNaslov = new System.Windows.Forms.Label();
            this.lblMesec = new System.Windows.Forms.Label();
            this.lblMesecPrejsnji = new System.Windows.Forms.Label();
            this.pnlPrihodki = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPrihodkiNaslov = new System.Windows.Forms.Label();
            this.lblPrihodki = new System.Windows.Forms.Label();
            this.lblPrihodkiPrejsnji = new System.Windows.Forms.Label();
            this.pnlGraf = new GymManager.Kontrole.ZaobljenPanel();
            this.lblGrafNaslov = new System.Windows.Forms.Label();
            this.chtObiski = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlDesno = new GymManager.Kontrole.ZaobljenPanel();
            this.lblVadbeNaslov = new System.Windows.Forms.Label();
            this.dgvVadbe = new System.Windows.Forms.DataGridView();
            this.colUra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVadba = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZasedenost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPotekajoNaslov = new System.Windows.Forms.Label();
            this.dgvPotekajo = new System.Windows.Forms.DataGridView();
            this.colClan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPotece = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlClani.SuspendLayout();
            this.pnlDanes.SuspendLayout();
            this.pnlMesec.SuspendLayout();
            this.pnlPrihodki.SuspendLayout();
            this.pnlGraf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtObiski)).BeginInit();
            this.pnlDesno.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVadbe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPotekajo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlClani
            //
            this.pnlClani.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlClani.Controls.Add(this.lblClaniNaslov);
            this.pnlClani.Controls.Add(this.lblClani);
            this.pnlClani.Controls.Add(this.lblCakajo);
            this.pnlClani.Location = new System.Drawing.Point(0, 0);
            this.pnlClani.Name = "pnlClani";
            this.pnlClani.Polmer = 14;
            this.pnlClani.Size = new System.Drawing.Size(228, 110);
            this.pnlClani.TabIndex = 0;
            //
            // lblClaniNaslov
            //
            this.lblClaniNaslov.AutoSize = true;
            this.lblClaniNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblClaniNaslov.Name = "lblClaniNaslov";
            this.lblClaniNaslov.Size = new System.Drawing.Size(90, 19);
            this.lblClaniNaslov.TabIndex = 0;
            this.lblClaniNaslov.Tag = "sekundarno";
            this.lblClaniNaslov.Text = "Aktivni člani";
            //
            // lblClani
            //
            this.lblClani.AutoSize = true;
            this.lblClani.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblClani.Location = new System.Drawing.Point(15, 38);
            this.lblClani.Name = "lblClani";
            this.lblClani.Size = new System.Drawing.Size(33, 41);
            this.lblClani.TabIndex = 1;
            this.lblClani.Tag = "poudarek";
            this.lblClani.Text = "0";
            //
            // lblCakajo
            //
            this.lblCakajo.AutoSize = true;
            this.lblCakajo.Location = new System.Drawing.Point(20, 80);
            this.lblCakajo.Name = "lblCakajo";
            this.lblCakajo.Size = new System.Drawing.Size(80, 19);
            this.lblCakajo.TabIndex = 2;
            this.lblCakajo.Tag = "sekundarno";
            this.lblCakajo.Text = "(čakajo)";
            //
            // pnlDanes
            //
            this.pnlDanes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlDanes.Controls.Add(this.lblDanesNaslov);
            this.pnlDanes.Controls.Add(this.lblDanes);
            this.pnlDanes.Controls.Add(this.lblDanesObiskov);
            this.pnlDanes.Location = new System.Drawing.Point(244, 0);
            this.pnlDanes.Name = "pnlDanes";
            this.pnlDanes.Polmer = 14;
            this.pnlDanes.Size = new System.Drawing.Size(228, 110);
            this.pnlDanes.TabIndex = 1;
            //
            // lblDanesNaslov
            //
            this.lblDanesNaslov.AutoSize = true;
            this.lblDanesNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblDanesNaslov.Name = "lblDanesNaslov";
            this.lblDanesNaslov.Size = new System.Drawing.Size(100, 19);
            this.lblDanesNaslov.TabIndex = 0;
            this.lblDanesNaslov.Tag = "sekundarno";
            this.lblDanesNaslov.Text = "Zdaj v fitnesu";
            //
            // lblDanes
            //
            this.lblDanes.AutoSize = true;
            this.lblDanes.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblDanes.Location = new System.Drawing.Point(15, 38);
            this.lblDanes.Name = "lblDanes";
            this.lblDanes.Size = new System.Drawing.Size(33, 41);
            this.lblDanes.TabIndex = 1;
            this.lblDanes.Text = "0";
            //
            // lblDanesObiskov
            //
            this.lblDanesObiskov.AutoSize = true;
            this.lblDanesObiskov.Location = new System.Drawing.Point(20, 80);
            this.lblDanesObiskov.Name = "lblDanesObiskov";
            this.lblDanesObiskov.Size = new System.Drawing.Size(80, 19);
            this.lblDanesObiskov.TabIndex = 2;
            this.lblDanesObiskov.Tag = "sekundarno";
            this.lblDanesObiskov.Text = "(danes)";
            //
            // pnlMesec
            //
            this.pnlMesec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlMesec.Controls.Add(this.lblMesecNaslov);
            this.pnlMesec.Controls.Add(this.lblMesec);
            this.pnlMesec.Controls.Add(this.lblMesecPrejsnji);
            this.pnlMesec.Location = new System.Drawing.Point(488, 0);
            this.pnlMesec.Name = "pnlMesec";
            this.pnlMesec.Polmer = 14;
            this.pnlMesec.Size = new System.Drawing.Size(228, 110);
            this.pnlMesec.TabIndex = 2;
            //
            // lblMesecNaslov
            //
            this.lblMesecNaslov.AutoSize = true;
            this.lblMesecNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblMesecNaslov.Name = "lblMesecNaslov";
            this.lblMesecNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblMesecNaslov.TabIndex = 0;
            this.lblMesecNaslov.Tag = "sekundarno";
            this.lblMesecNaslov.Text = "Obiski ta mesec";
            //
            // lblMesec
            //
            this.lblMesec.AutoSize = true;
            this.lblMesec.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblMesec.Location = new System.Drawing.Point(15, 38);
            this.lblMesec.Name = "lblMesec";
            this.lblMesec.Size = new System.Drawing.Size(33, 41);
            this.lblMesec.TabIndex = 1;
            this.lblMesec.Text = "0";
            //
            // lblMesecPrejsnji
            //
            this.lblMesecPrejsnji.AutoSize = true;
            this.lblMesecPrejsnji.Location = new System.Drawing.Point(20, 80);
            this.lblMesecPrejsnji.Name = "lblMesecPrejsnji";
            this.lblMesecPrejsnji.Size = new System.Drawing.Size(80, 19);
            this.lblMesecPrejsnji.TabIndex = 2;
            this.lblMesecPrejsnji.Tag = "sekundarno";
            this.lblMesecPrejsnji.Text = "(prejšnji)";
            //
            // pnlPrihodki
            //
            this.pnlPrihodki.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlPrihodki.Controls.Add(this.lblPrihodkiNaslov);
            this.pnlPrihodki.Controls.Add(this.lblPrihodki);
            this.pnlPrihodki.Controls.Add(this.lblPrihodkiPrejsnji);
            this.pnlPrihodki.Location = new System.Drawing.Point(732, 0);
            this.pnlPrihodki.Name = "pnlPrihodki";
            this.pnlPrihodki.Polmer = 14;
            this.pnlPrihodki.Size = new System.Drawing.Size(228, 110);
            this.pnlPrihodki.TabIndex = 3;
            //
            // lblPrihodkiNaslov
            //
            this.lblPrihodkiNaslov.AutoSize = true;
            this.lblPrihodkiNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblPrihodkiNaslov.Name = "lblPrihodkiNaslov";
            this.lblPrihodkiNaslov.Size = new System.Drawing.Size(120, 19);
            this.lblPrihodkiNaslov.TabIndex = 0;
            this.lblPrihodkiNaslov.Tag = "sekundarno";
            this.lblPrihodkiNaslov.Text = "Prihodki ta mesec";
            //
            // lblPrihodki
            //
            this.lblPrihodki.AutoSize = true;
            this.lblPrihodki.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblPrihodki.Location = new System.Drawing.Point(15, 38);
            this.lblPrihodki.Name = "lblPrihodki";
            this.lblPrihodki.Size = new System.Drawing.Size(33, 41);
            this.lblPrihodki.TabIndex = 1;
            this.lblPrihodki.Text = "0";
            //
            // lblPrihodkiPrejsnji
            //
            this.lblPrihodkiPrejsnji.AutoSize = true;
            this.lblPrihodkiPrejsnji.Location = new System.Drawing.Point(20, 80);
            this.lblPrihodkiPrejsnji.Name = "lblPrihodkiPrejsnji";
            this.lblPrihodkiPrejsnji.Size = new System.Drawing.Size(80, 19);
            this.lblPrihodkiPrejsnji.TabIndex = 2;
            this.lblPrihodkiPrejsnji.Tag = "sekundarno";
            this.lblPrihodkiPrejsnji.Text = "(prejšnji)";
            //
            // pnlGraf
            //
            this.pnlGraf.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGraf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlGraf.Controls.Add(this.lblGrafNaslov);
            this.pnlGraf.Controls.Add(this.chtObiski);
            this.pnlGraf.Location = new System.Drawing.Point(0, 126);
            this.pnlGraf.Name = "pnlGraf";
            this.pnlGraf.Polmer = 14;
            this.pnlGraf.Size = new System.Drawing.Size(580, 514);
            this.pnlGraf.TabIndex = 4;
            //
            // lblGrafNaslov
            //
            this.lblGrafNaslov.AutoSize = true;
            this.lblGrafNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblGrafNaslov.Name = "lblGrafNaslov";
            this.lblGrafNaslov.Size = new System.Drawing.Size(150, 19);
            this.lblGrafNaslov.TabIndex = 0;
            this.lblGrafNaslov.Tag = "podnaslov";
            this.lblGrafNaslov.Text = "Obiski zadnjih 14 dni";
            //
            // chtObiski
            //
            this.chtObiski.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "Obmocje";
            this.chtObiski.ChartAreas.Add(chartArea1);
            this.chtObiski.Location = new System.Drawing.Point(16, 52);
            this.chtObiski.Name = "chtObiski";
            series1.ChartArea = "Obmocje";
            series1.Name = "Obiski";
            series1.ToolTip = "#VALX: #VAL";
            this.chtObiski.Series.Add(series1);
            this.chtObiski.Size = new System.Drawing.Size(548, 446);
            this.chtObiski.TabIndex = 1;
            //
            // pnlDesno
            //
            this.pnlDesno.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDesno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlDesno.Controls.Add(this.lblVadbeNaslov);
            this.pnlDesno.Controls.Add(this.dgvVadbe);
            this.pnlDesno.Controls.Add(this.lblPotekajoNaslov);
            this.pnlDesno.Controls.Add(this.dgvPotekajo);
            this.pnlDesno.Location = new System.Drawing.Point(596, 126);
            this.pnlDesno.Name = "pnlDesno";
            this.pnlDesno.Polmer = 14;
            this.pnlDesno.Size = new System.Drawing.Size(364, 514);
            this.pnlDesno.TabIndex = 5;
            //
            // lblVadbeNaslov
            //
            this.lblVadbeNaslov.AutoSize = true;
            this.lblVadbeNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblVadbeNaslov.Name = "lblVadbeNaslov";
            this.lblVadbeNaslov.Size = new System.Drawing.Size(120, 19);
            this.lblVadbeNaslov.TabIndex = 0;
            this.lblVadbeNaslov.Tag = "podnaslov";
            this.lblVadbeNaslov.Text = "Danes na urniku";
            //
            // dgvVadbe
            //
            this.dgvVadbe.AllowUserToAddRows = false;
            this.dgvVadbe.AllowUserToDeleteRows = false;
            this.dgvVadbe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUra,
            this.colVadba,
            this.colZasedenost});
            this.dgvVadbe.Location = new System.Drawing.Point(16, 50);
            this.dgvVadbe.MultiSelect = false;
            this.dgvVadbe.Name = "dgvVadbe";
            this.dgvVadbe.ReadOnly = true;
            this.dgvVadbe.RowHeadersVisible = false;
            this.dgvVadbe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVadbe.Size = new System.Drawing.Size(332, 206);
            this.dgvVadbe.TabIndex = 1;
            //
            // colUra
            //
            this.colUra.HeaderText = "Ura";
            this.colUra.Name = "colUra";
            this.colUra.ReadOnly = true;
            this.colUra.Width = 70;
            //
            // colVadba
            //
            this.colVadba.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colVadba.HeaderText = "Vadba";
            this.colVadba.Name = "colVadba";
            this.colVadba.ReadOnly = true;
            //
            // colZasedenost
            //
            this.colZasedenost.HeaderText = "Mesta";
            this.colZasedenost.Name = "colZasedenost";
            this.colZasedenost.ReadOnly = true;
            this.colZasedenost.Width = 70;
            //
            // lblPotekajoNaslov
            //
            this.lblPotekajoNaslov.AutoSize = true;
            this.lblPotekajoNaslov.Location = new System.Drawing.Point(20, 272);
            this.lblPotekajoNaslov.Name = "lblPotekajoNaslov";
            this.lblPotekajoNaslov.Size = new System.Drawing.Size(200, 19);
            this.lblPotekajoNaslov.TabIndex = 2;
            this.lblPotekajoNaslov.Tag = "podnaslov";
            this.lblPotekajoNaslov.Text = "Kmalu potečejo";
            //
            // dgvPotekajo
            //
            this.dgvPotekajo.AllowUserToAddRows = false;
            this.dgvPotekajo.AllowUserToDeleteRows = false;
            this.dgvPotekajo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvPotekajo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colClan,
            this.colPotece});
            this.dgvPotekajo.Location = new System.Drawing.Point(16, 304);
            this.dgvPotekajo.MultiSelect = false;
            this.dgvPotekajo.Name = "dgvPotekajo";
            this.dgvPotekajo.ReadOnly = true;
            this.dgvPotekajo.RowHeadersVisible = false;
            this.dgvPotekajo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPotekajo.Size = new System.Drawing.Size(332, 194);
            this.dgvPotekajo.TabIndex = 3;
            //
            // colClan
            //
            this.colClan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colClan.HeaderText = "Član";
            this.colClan.Name = "colClan";
            this.colClan.ReadOnly = true;
            //
            // colPotece
            //
            this.colPotece.HeaderText = "Poteče";
            this.colPotece.Name = "colPotece";
            this.colPotece.ReadOnly = true;
            this.colPotece.Width = 110;
            //
            // NadzornaPloscaUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlClani);
            this.Controls.Add(this.pnlDanes);
            this.Controls.Add(this.pnlMesec);
            this.Controls.Add(this.pnlPrihodki);
            this.Controls.Add(this.pnlGraf);
            this.Controls.Add(this.pnlDesno);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "NadzornaPloscaUC";
            this.Size = new System.Drawing.Size(960, 640);
            this.Load += new System.EventHandler(this.NadzornaPloscaUC_Load);
            this.pnlClani.ResumeLayout(false);
            this.pnlClani.PerformLayout();
            this.pnlDanes.ResumeLayout(false);
            this.pnlDanes.PerformLayout();
            this.pnlMesec.ResumeLayout(false);
            this.pnlMesec.PerformLayout();
            this.pnlPrihodki.ResumeLayout(false);
            this.pnlPrihodki.PerformLayout();
            this.pnlGraf.ResumeLayout(false);
            this.pnlGraf.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtObiski)).EndInit();
            this.pnlDesno.ResumeLayout(false);
            this.pnlDesno.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVadbe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPotekajo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlClani;
        private System.Windows.Forms.Label lblClaniNaslov;
        private System.Windows.Forms.Label lblClani;
        private System.Windows.Forms.Label lblCakajo;
        private GymManager.Kontrole.ZaobljenPanel pnlDanes;
        private System.Windows.Forms.Label lblDanesNaslov;
        private System.Windows.Forms.Label lblDanes;
        private System.Windows.Forms.Label lblDanesObiskov;
        private GymManager.Kontrole.ZaobljenPanel pnlMesec;
        private System.Windows.Forms.Label lblMesecNaslov;
        private System.Windows.Forms.Label lblMesec;
        private System.Windows.Forms.Label lblMesecPrejsnji;
        private GymManager.Kontrole.ZaobljenPanel pnlPrihodki;
        private System.Windows.Forms.Label lblPrihodkiNaslov;
        private System.Windows.Forms.Label lblPrihodki;
        private System.Windows.Forms.Label lblPrihodkiPrejsnji;
        private GymManager.Kontrole.ZaobljenPanel pnlGraf;
        private System.Windows.Forms.Label lblGrafNaslov;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtObiski;
        private GymManager.Kontrole.ZaobljenPanel pnlDesno;
        private System.Windows.Forms.Label lblVadbeNaslov;
        private System.Windows.Forms.DataGridView dgvVadbe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVadba;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZasedenost;
        private System.Windows.Forms.Label lblPotekajoNaslov;
        private System.Windows.Forms.DataGridView dgvPotekajo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPotece;
    }
}
