namespace GymManager.Obrazci
{
    partial class MojaTezaUC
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
            this.pnlZacetna = new GymManager.Kontrole.ZaobljenPanel();
            this.lblZacetnaNaslov = new System.Windows.Forms.Label();
            this.lblZacetna = new System.Windows.Forms.Label();
            this.lblZacetnaDatum = new System.Windows.Forms.Label();
            this.pnlTrenutna = new GymManager.Kontrole.ZaobljenPanel();
            this.lblTrenutnaNaslov = new System.Windows.Forms.Label();
            this.lblTrenutna = new System.Windows.Forms.Label();
            this.lblTrenutnaDatum = new System.Windows.Forms.Label();
            this.pnlSprememba = new GymManager.Kontrole.ZaobljenPanel();
            this.lblSpremembaNaslov = new System.Windows.Forms.Label();
            this.lblSprememba = new System.Windows.Forms.Label();
            this.lblSpremembaOpis = new System.Windows.Forms.Label();
            this.pnlItm = new GymManager.Kontrole.ZaobljenPanel();
            this.lblItmNaslov = new System.Windows.Forms.Label();
            this.lblItm = new System.Windows.Forms.Label();
            this.lblItmOpis = new System.Windows.Forms.Label();
            this.pnlVnos = new GymManager.Kontrole.ZaobljenPanel();
            this.lblVnosNaslov = new System.Windows.Forms.Label();
            this.lblDatum = new System.Windows.Forms.Label();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.lblTeza = new System.Windows.Forms.Label();
            this.nudTeza = new System.Windows.Forms.NumericUpDown();
            this.lblOpomba = new System.Windows.Forms.Label();
            this.txtOpomba = new System.Windows.Forms.TextBox();
            this.btnDodaj = new GymManager.Kontrole.ZeleniGumb();
            this.dgvVnosi = new System.Windows.Forms.DataGridView();
            this.colDatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTeza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOpomba = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnIzbrisi = new GymManager.Kontrole.ZeleniGumb();
            this.pnlGraf = new GymManager.Kontrole.ZaobljenPanel();
            this.lblGrafNaslov = new System.Windows.Forms.Label();
            this.chtTeza = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblNiPodatkov = new System.Windows.Forms.Label();
            this.pnlZacetna.SuspendLayout();
            this.pnlTrenutna.SuspendLayout();
            this.pnlSprememba.SuspendLayout();
            this.pnlItm.SuspendLayout();
            this.pnlVnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTeza)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVnosi)).BeginInit();
            this.pnlGraf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtTeza)).BeginInit();
            this.SuspendLayout();
            //
            // pnlZacetna
            //
            this.pnlZacetna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlZacetna.Controls.Add(this.lblZacetnaNaslov);
            this.pnlZacetna.Controls.Add(this.lblZacetna);
            this.pnlZacetna.Controls.Add(this.lblZacetnaDatum);
            this.pnlZacetna.Location = new System.Drawing.Point(0, 0);
            this.pnlZacetna.Name = "pnlZacetna";
            this.pnlZacetna.Polmer = 14;
            this.pnlZacetna.Size = new System.Drawing.Size(228, 110);
            this.pnlZacetna.TabIndex = 0;
            //
            // lblZacetnaNaslov
            //
            this.lblZacetnaNaslov.AutoSize = true;
            this.lblZacetnaNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblZacetnaNaslov.Name = "lblZacetnaNaslov";
            this.lblZacetnaNaslov.Size = new System.Drawing.Size(90, 19);
            this.lblZacetnaNaslov.TabIndex = 0;
            this.lblZacetnaNaslov.Tag = "sekundarno";
            this.lblZacetnaNaslov.Text = "Začetna teža";
            //
            // lblZacetna
            //
            this.lblZacetna.AutoSize = true;
            this.lblZacetna.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblZacetna.Location = new System.Drawing.Point(15, 38);
            this.lblZacetna.Name = "lblZacetna";
            this.lblZacetna.Size = new System.Drawing.Size(33, 41);
            this.lblZacetna.TabIndex = 1;
            this.lblZacetna.Text = "–";
            //
            // lblZacetnaDatum
            //
            this.lblZacetnaDatum.AutoSize = true;
            this.lblZacetnaDatum.Location = new System.Drawing.Point(20, 80);
            this.lblZacetnaDatum.Name = "lblZacetnaDatum";
            this.lblZacetnaDatum.Size = new System.Drawing.Size(60, 19);
            this.lblZacetnaDatum.TabIndex = 2;
            this.lblZacetnaDatum.Tag = "sekundarno";
            this.lblZacetnaDatum.Text = "(datum)";
            //
            // pnlTrenutna
            //
            this.pnlTrenutna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlTrenutna.Controls.Add(this.lblTrenutnaNaslov);
            this.pnlTrenutna.Controls.Add(this.lblTrenutna);
            this.pnlTrenutna.Controls.Add(this.lblTrenutnaDatum);
            this.pnlTrenutna.Location = new System.Drawing.Point(244, 0);
            this.pnlTrenutna.Name = "pnlTrenutna";
            this.pnlTrenutna.Polmer = 14;
            this.pnlTrenutna.Size = new System.Drawing.Size(228, 110);
            this.pnlTrenutna.TabIndex = 1;
            //
            // lblTrenutnaNaslov
            //
            this.lblTrenutnaNaslov.AutoSize = true;
            this.lblTrenutnaNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblTrenutnaNaslov.Name = "lblTrenutnaNaslov";
            this.lblTrenutnaNaslov.Size = new System.Drawing.Size(90, 19);
            this.lblTrenutnaNaslov.TabIndex = 0;
            this.lblTrenutnaNaslov.Tag = "sekundarno";
            this.lblTrenutnaNaslov.Text = "Trenutna teža";
            //
            // lblTrenutna
            //
            this.lblTrenutna.AutoSize = true;
            this.lblTrenutna.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTrenutna.Location = new System.Drawing.Point(15, 38);
            this.lblTrenutna.Name = "lblTrenutna";
            this.lblTrenutna.Size = new System.Drawing.Size(33, 41);
            this.lblTrenutna.TabIndex = 1;
            this.lblTrenutna.Tag = "poudarek";
            this.lblTrenutna.Text = "–";
            //
            // lblTrenutnaDatum
            //
            this.lblTrenutnaDatum.AutoSize = true;
            this.lblTrenutnaDatum.Location = new System.Drawing.Point(20, 80);
            this.lblTrenutnaDatum.Name = "lblTrenutnaDatum";
            this.lblTrenutnaDatum.Size = new System.Drawing.Size(60, 19);
            this.lblTrenutnaDatum.TabIndex = 2;
            this.lblTrenutnaDatum.Tag = "sekundarno";
            this.lblTrenutnaDatum.Text = "(datum)";
            //
            // pnlSprememba
            //
            this.pnlSprememba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlSprememba.Controls.Add(this.lblSpremembaNaslov);
            this.pnlSprememba.Controls.Add(this.lblSprememba);
            this.pnlSprememba.Controls.Add(this.lblSpremembaOpis);
            this.pnlSprememba.Location = new System.Drawing.Point(488, 0);
            this.pnlSprememba.Name = "pnlSprememba";
            this.pnlSprememba.Polmer = 14;
            this.pnlSprememba.Size = new System.Drawing.Size(228, 110);
            this.pnlSprememba.TabIndex = 2;
            //
            // lblSpremembaNaslov
            //
            this.lblSpremembaNaslov.AutoSize = true;
            this.lblSpremembaNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblSpremembaNaslov.Name = "lblSpremembaNaslov";
            this.lblSpremembaNaslov.Size = new System.Drawing.Size(80, 19);
            this.lblSpremembaNaslov.TabIndex = 0;
            this.lblSpremembaNaslov.Tag = "sekundarno";
            this.lblSpremembaNaslov.Text = "Sprememba";
            //
            // lblSprememba
            //
            this.lblSprememba.AutoSize = true;
            this.lblSprememba.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblSprememba.Location = new System.Drawing.Point(15, 38);
            this.lblSprememba.Name = "lblSprememba";
            this.lblSprememba.Size = new System.Drawing.Size(33, 41);
            this.lblSprememba.TabIndex = 1;
            this.lblSprememba.Text = "–";
            //
            // lblSpremembaOpis
            //
            this.lblSpremembaOpis.AutoSize = true;
            this.lblSpremembaOpis.Location = new System.Drawing.Point(20, 80);
            this.lblSpremembaOpis.Name = "lblSpremembaOpis";
            this.lblSpremembaOpis.Size = new System.Drawing.Size(80, 19);
            this.lblSpremembaOpis.TabIndex = 2;
            this.lblSpremembaOpis.Tag = "sekundarno";
            this.lblSpremembaOpis.Text = "od začetka";
            //
            // pnlItm
            //
            this.pnlItm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlItm.Controls.Add(this.lblItmNaslov);
            this.pnlItm.Controls.Add(this.lblItm);
            this.pnlItm.Controls.Add(this.lblItmOpis);
            this.pnlItm.Location = new System.Drawing.Point(732, 0);
            this.pnlItm.Name = "pnlItm";
            this.pnlItm.Polmer = 14;
            this.pnlItm.Size = new System.Drawing.Size(228, 110);
            this.pnlItm.TabIndex = 3;
            //
            // lblItmNaslov
            //
            this.lblItmNaslov.AutoSize = true;
            this.lblItmNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblItmNaslov.Name = "lblItmNaslov";
            this.lblItmNaslov.Size = new System.Drawing.Size(150, 19);
            this.lblItmNaslov.TabIndex = 0;
            this.lblItmNaslov.Tag = "sekundarno";
            this.lblItmNaslov.Text = "Indeks telesne mase";
            //
            // lblItm
            //
            this.lblItm.AutoSize = true;
            this.lblItm.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblItm.Location = new System.Drawing.Point(15, 38);
            this.lblItm.Name = "lblItm";
            this.lblItm.Size = new System.Drawing.Size(33, 41);
            this.lblItm.TabIndex = 1;
            this.lblItm.Text = "–";
            //
            // lblItmOpis
            //
            this.lblItmOpis.AutoSize = true;
            this.lblItmOpis.Location = new System.Drawing.Point(20, 80);
            this.lblItmOpis.Name = "lblItmOpis";
            this.lblItmOpis.Size = new System.Drawing.Size(60, 19);
            this.lblItmOpis.TabIndex = 2;
            this.lblItmOpis.Tag = "sekundarno";
            this.lblItmOpis.Text = "(opis)";
            //
            // pnlVnos
            //
            this.pnlVnos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlVnos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlVnos.Controls.Add(this.lblVnosNaslov);
            this.pnlVnos.Controls.Add(this.lblDatum);
            this.pnlVnos.Controls.Add(this.dtpDatum);
            this.pnlVnos.Controls.Add(this.lblTeza);
            this.pnlVnos.Controls.Add(this.nudTeza);
            this.pnlVnos.Controls.Add(this.lblOpomba);
            this.pnlVnos.Controls.Add(this.txtOpomba);
            this.pnlVnos.Controls.Add(this.btnDodaj);
            this.pnlVnos.Controls.Add(this.dgvVnosi);
            this.pnlVnos.Controls.Add(this.btnIzbrisi);
            this.pnlVnos.Location = new System.Drawing.Point(0, 126);
            this.pnlVnos.Name = "pnlVnos";
            this.pnlVnos.Polmer = 14;
            this.pnlVnos.Size = new System.Drawing.Size(340, 514);
            this.pnlVnos.TabIndex = 4;
            //
            // lblVnosNaslov
            //
            this.lblVnosNaslov.AutoSize = true;
            this.lblVnosNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblVnosNaslov.Name = "lblVnosNaslov";
            this.lblVnosNaslov.Size = new System.Drawing.Size(70, 19);
            this.lblVnosNaslov.TabIndex = 0;
            this.lblVnosNaslov.Tag = "podnaslov";
            this.lblVnosNaslov.Text = "Nov vnos";
            //
            // lblDatum
            //
            this.lblDatum.AutoSize = true;
            this.lblDatum.Location = new System.Drawing.Point(22, 56);
            this.lblDatum.Name = "lblDatum";
            this.lblDatum.Size = new System.Drawing.Size(50, 19);
            this.lblDatum.TabIndex = 1;
            this.lblDatum.Text = "Datum";
            //
            // dtpDatum
            //
            this.dtpDatum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatum.Location = new System.Drawing.Point(24, 80);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(292, 25);
            this.dtpDatum.TabIndex = 2;
            //
            // lblTeza
            //
            this.lblTeza.AutoSize = true;
            this.lblTeza.Location = new System.Drawing.Point(22, 114);
            this.lblTeza.Name = "lblTeza";
            this.lblTeza.Size = new System.Drawing.Size(70, 19);
            this.lblTeza.TabIndex = 3;
            this.lblTeza.Text = "Teža (kg)";
            //
            // nudTeza
            //
            this.nudTeza.DecimalPlaces = 1;
            this.nudTeza.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudTeza.Location = new System.Drawing.Point(24, 138);
            this.nudTeza.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudTeza.Name = "nudTeza";
            this.nudTeza.Size = new System.Drawing.Size(120, 25);
            this.nudTeza.TabIndex = 4;
            this.nudTeza.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            //
            // lblOpomba
            //
            this.lblOpomba.AutoSize = true;
            this.lblOpomba.Location = new System.Drawing.Point(22, 172);
            this.lblOpomba.Name = "lblOpomba";
            this.lblOpomba.Size = new System.Drawing.Size(140, 19);
            this.lblOpomba.TabIndex = 5;
            this.lblOpomba.Text = "Opomba (neobvezno)";
            //
            // txtOpomba
            //
            this.txtOpomba.Location = new System.Drawing.Point(24, 196);
            this.txtOpomba.Name = "txtOpomba";
            this.txtOpomba.Size = new System.Drawing.Size(292, 25);
            this.txtOpomba.TabIndex = 6;
            //
            // btnDodaj
            //
            this.btnDodaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDodaj.Location = new System.Drawing.Point(24, 236);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Sekundarni = false;
            this.btnDodaj.Size = new System.Drawing.Size(292, 42);
            this.btnDodaj.TabIndex = 7;
            this.btnDodaj.Text = "Dodaj vnos";
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            //
            // dgvVnosi
            //
            this.dgvVnosi.AllowUserToAddRows = false;
            this.dgvVnosi.AllowUserToDeleteRows = false;
            this.dgvVnosi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvVnosi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDatum,
            this.colTeza,
            this.colOpomba});
            this.dgvVnosi.Location = new System.Drawing.Point(24, 294);
            this.dgvVnosi.MultiSelect = false;
            this.dgvVnosi.Name = "dgvVnosi";
            this.dgvVnosi.ReadOnly = true;
            this.dgvVnosi.RowHeadersVisible = false;
            this.dgvVnosi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVnosi.Size = new System.Drawing.Size(292, 154);
            this.dgvVnosi.TabIndex = 8;
            //
            // colDatum
            //
            this.colDatum.HeaderText = "Datum";
            this.colDatum.Name = "colDatum";
            this.colDatum.ReadOnly = true;
            this.colDatum.Width = 118;
            //
            // colTeza
            //
            this.colTeza.HeaderText = "Teža";
            this.colTeza.Name = "colTeza";
            this.colTeza.ReadOnly = true;
            this.colTeza.Width = 58;
            //
            // colOpomba
            //
            this.colOpomba.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colOpomba.HeaderText = "Opomba";
            this.colOpomba.Name = "colOpomba";
            this.colOpomba.ReadOnly = true;
            //
            // btnIzbrisi
            //
            this.btnIzbrisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnIzbrisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzbrisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzbrisi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIzbrisi.Location = new System.Drawing.Point(24, 458);
            this.btnIzbrisi.Name = "btnIzbrisi";
            this.btnIzbrisi.Sekundarni = true;
            this.btnIzbrisi.Size = new System.Drawing.Size(292, 40);
            this.btnIzbrisi.TabIndex = 9;
            this.btnIzbrisi.Text = "Izbriši izbrani vnos";
            this.btnIzbrisi.Click += new System.EventHandler(this.btnIzbrisi_Click);
            //
            // pnlGraf
            //
            this.pnlGraf.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGraf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlGraf.Controls.Add(this.lblNiPodatkov);
            this.pnlGraf.Controls.Add(this.lblGrafNaslov);
            this.pnlGraf.Controls.Add(this.chtTeza);
            this.pnlGraf.Location = new System.Drawing.Point(356, 126);
            this.pnlGraf.Name = "pnlGraf";
            this.pnlGraf.Polmer = 14;
            this.pnlGraf.Size = new System.Drawing.Size(604, 514);
            this.pnlGraf.TabIndex = 5;
            //
            // lblGrafNaslov
            //
            this.lblGrafNaslov.AutoSize = true;
            this.lblGrafNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblGrafNaslov.Name = "lblGrafNaslov";
            this.lblGrafNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblGrafNaslov.TabIndex = 0;
            this.lblGrafNaslov.Tag = "podnaslov";
            this.lblGrafNaslov.Text = "Teža skozi čas";
            //
            // chtTeza
            //
            this.chtTeza.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "Obmocje";
            this.chtTeza.ChartAreas.Add(chartArea1);
            this.chtTeza.Location = new System.Drawing.Point(16, 52);
            this.chtTeza.Name = "chtTeza";
            series1.BorderWidth = 3;
            series1.ChartArea = "Obmocje";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.MarkerSize = 8;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Teza";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            this.chtTeza.Series.Add(series1);
            this.chtTeza.Size = new System.Drawing.Size(572, 446);
            this.chtTeza.TabIndex = 1;
            //
            // lblNiPodatkov
            //
            this.lblNiPodatkov.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNiPodatkov.Location = new System.Drawing.Point(16, 52);
            this.lblNiPodatkov.Name = "lblNiPodatkov";
            this.lblNiPodatkov.Size = new System.Drawing.Size(572, 446);
            this.lblNiPodatkov.TabIndex = 2;
            this.lblNiPodatkov.Tag = "sekundarno";
            this.lblNiPodatkov.Text = "Še nimaš vnosov. Prvega dodaj levo.";
            this.lblNiPodatkov.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNiPodatkov.Visible = false;
            //
            // MojaTezaUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlZacetna);
            this.Controls.Add(this.pnlTrenutna);
            this.Controls.Add(this.pnlSprememba);
            this.Controls.Add(this.pnlItm);
            this.Controls.Add(this.pnlVnos);
            this.Controls.Add(this.pnlGraf);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "MojaTezaUC";
            this.Size = new System.Drawing.Size(960, 640);
            this.pnlZacetna.ResumeLayout(false);
            this.pnlZacetna.PerformLayout();
            this.pnlTrenutna.ResumeLayout(false);
            this.pnlTrenutna.PerformLayout();
            this.pnlSprememba.ResumeLayout(false);
            this.pnlSprememba.PerformLayout();
            this.pnlItm.ResumeLayout(false);
            this.pnlItm.PerformLayout();
            this.pnlVnos.ResumeLayout(false);
            this.pnlVnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTeza)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVnosi)).EndInit();
            this.pnlGraf.ResumeLayout(false);
            this.pnlGraf.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtTeza)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlZacetna;
        private System.Windows.Forms.Label lblZacetnaNaslov;
        private System.Windows.Forms.Label lblZacetna;
        private System.Windows.Forms.Label lblZacetnaDatum;
        private GymManager.Kontrole.ZaobljenPanel pnlTrenutna;
        private System.Windows.Forms.Label lblTrenutnaNaslov;
        private System.Windows.Forms.Label lblTrenutna;
        private System.Windows.Forms.Label lblTrenutnaDatum;
        private GymManager.Kontrole.ZaobljenPanel pnlSprememba;
        private System.Windows.Forms.Label lblSpremembaNaslov;
        private System.Windows.Forms.Label lblSprememba;
        private System.Windows.Forms.Label lblSpremembaOpis;
        private GymManager.Kontrole.ZaobljenPanel pnlItm;
        private System.Windows.Forms.Label lblItmNaslov;
        private System.Windows.Forms.Label lblItm;
        private System.Windows.Forms.Label lblItmOpis;
        private GymManager.Kontrole.ZaobljenPanel pnlVnos;
        private System.Windows.Forms.Label lblVnosNaslov;
        private System.Windows.Forms.Label lblDatum;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label lblTeza;
        private System.Windows.Forms.NumericUpDown nudTeza;
        private System.Windows.Forms.Label lblOpomba;
        private System.Windows.Forms.TextBox txtOpomba;
        private GymManager.Kontrole.ZeleniGumb btnDodaj;
        private System.Windows.Forms.DataGridView dgvVnosi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeza;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOpomba;
        private GymManager.Kontrole.ZeleniGumb btnIzbrisi;
        private GymManager.Kontrole.ZaobljenPanel pnlGraf;
        private System.Windows.Forms.Label lblGrafNaslov;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtTeza;
        private System.Windows.Forms.Label lblNiPodatkov;
    }
}
