namespace GymManager.Obrazci
{
    partial class TerminObrazec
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
            this.lblVadba = new System.Windows.Forms.Label();
            this.cmbVadba = new System.Windows.Forms.ComboBox();
            this.lblDatum = new System.Windows.Forms.Label();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.lblUra = new System.Windows.Forms.Label();
            this.dtpUra = new System.Windows.Forms.DateTimePicker();
            this.lblTrajanje = new System.Windows.Forms.Label();
            this.nudTrajanje = new System.Windows.Forms.NumericUpDown();
            this.lblKapaciteta = new System.Windows.Forms.Label();
            this.nudKapaciteta = new System.Windows.Forms.NumericUpDown();
            this.lblTrener = new System.Windows.Forms.Label();
            this.txtTrener = new System.Windows.Forms.TextBox();
            this.lblDvorana = new System.Windows.Forms.Label();
            this.cmbDvorana = new System.Windows.Forms.ComboBox();
            this.lblKonec = new System.Windows.Forms.Label();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapaciteta)).BeginInit();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(100, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Nov termin";
            //
            // lblVadba
            //
            this.lblVadba.AutoSize = true;
            this.lblVadba.Location = new System.Drawing.Point(30, 72);
            this.lblVadba.Name = "lblVadba";
            this.lblVadba.Size = new System.Drawing.Size(49, 19);
            this.lblVadba.TabIndex = 1;
            this.lblVadba.Text = "Vadba";
            //
            // cmbVadba
            //
            this.cmbVadba.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVadba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVadba.Location = new System.Drawing.Point(32, 94);
            this.cmbVadba.Name = "cmbVadba";
            this.cmbVadba.Size = new System.Drawing.Size(496, 25);
            this.cmbVadba.TabIndex = 2;
            this.cmbVadba.SelectedIndexChanged += new System.EventHandler(this.cmbVadba_SelectedIndexChanged);
            //
            // lblDatum
            //
            this.lblDatum.AutoSize = true;
            this.lblDatum.Location = new System.Drawing.Point(30, 138);
            this.lblDatum.Name = "lblDatum";
            this.lblDatum.Size = new System.Drawing.Size(51, 19);
            this.lblDatum.TabIndex = 3;
            this.lblDatum.Text = "Datum";
            //
            // dtpDatum
            //
            this.dtpDatum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatum.Location = new System.Drawing.Point(32, 160);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(238, 25);
            this.dtpDatum.TabIndex = 4;
            //
            // lblUra
            //
            this.lblUra.AutoSize = true;
            this.lblUra.Location = new System.Drawing.Point(288, 138);
            this.lblUra.Name = "lblUra";
            this.lblUra.Size = new System.Drawing.Size(94, 19);
            this.lblUra.TabIndex = 5;
            this.lblUra.Text = "Ura začetka";
            //
            // dtpUra
            //
            this.dtpUra.CustomFormat = "HH:mm";
            this.dtpUra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpUra.Location = new System.Drawing.Point(290, 160);
            this.dtpUra.Name = "dtpUra";
            this.dtpUra.ShowUpDown = true;
            this.dtpUra.Size = new System.Drawing.Size(238, 25);
            this.dtpUra.TabIndex = 6;
            this.dtpUra.ValueChanged += new System.EventHandler(this.Cas_Spremenjen);
            //
            // lblTrajanje
            //
            this.lblTrajanje.AutoSize = true;
            this.lblTrajanje.Location = new System.Drawing.Point(30, 204);
            this.lblTrajanje.Name = "lblTrajanje";
            this.lblTrajanje.Size = new System.Drawing.Size(100, 19);
            this.lblTrajanje.TabIndex = 7;
            this.lblTrajanje.Text = "Trajanje (min)";
            //
            // nudTrajanje
            //
            this.nudTrajanje.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTrajanje.Location = new System.Drawing.Point(32, 226);
            this.nudTrajanje.Maximum = new decimal(new int[] {
            240,
            0,
            0,
            0});
            this.nudTrajanje.Minimum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudTrajanje.Name = "nudTrajanje";
            this.nudTrajanje.Size = new System.Drawing.Size(238, 25);
            this.nudTrajanje.TabIndex = 8;
            this.nudTrajanje.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudTrajanje.ValueChanged += new System.EventHandler(this.Cas_Spremenjen);
            //
            // lblKapaciteta
            //
            this.lblKapaciteta.AutoSize = true;
            this.lblKapaciteta.Location = new System.Drawing.Point(288, 204);
            this.lblKapaciteta.Name = "lblKapaciteta";
            this.lblKapaciteta.Size = new System.Drawing.Size(130, 19);
            this.lblKapaciteta.TabIndex = 9;
            this.lblKapaciteta.Text = "Število mest";
            //
            // nudKapaciteta
            //
            this.nudKapaciteta.Location = new System.Drawing.Point(290, 226);
            this.nudKapaciteta.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKapaciteta.Name = "nudKapaciteta";
            this.nudKapaciteta.Size = new System.Drawing.Size(238, 25);
            this.nudKapaciteta.TabIndex = 10;
            this.nudKapaciteta.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            //
            // lblTrener
            //
            this.lblTrener.AutoSize = true;
            this.lblTrener.Location = new System.Drawing.Point(30, 270);
            this.lblTrener.Name = "lblTrener";
            this.lblTrener.Size = new System.Drawing.Size(50, 19);
            this.lblTrener.TabIndex = 11;
            this.lblTrener.Text = "Trener";
            //
            // txtTrener
            //
            this.txtTrener.Location = new System.Drawing.Point(32, 292);
            this.txtTrener.Name = "txtTrener";
            this.txtTrener.Size = new System.Drawing.Size(238, 25);
            this.txtTrener.TabIndex = 12;
            //
            // lblDvorana
            //
            this.lblDvorana.AutoSize = true;
            this.lblDvorana.Location = new System.Drawing.Point(288, 270);
            this.lblDvorana.Name = "lblDvorana";
            this.lblDvorana.Size = new System.Drawing.Size(63, 19);
            this.lblDvorana.TabIndex = 13;
            this.lblDvorana.Text = "Dvorana";
            //
            // cmbDvorana
            //
            this.cmbDvorana.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDvorana.Items.AddRange(new object[] {
            "Dvorana A",
            "Dvorana B",
            "Spinning dvorana"});
            this.cmbDvorana.Location = new System.Drawing.Point(290, 292);
            this.cmbDvorana.Name = "cmbDvorana";
            this.cmbDvorana.Size = new System.Drawing.Size(238, 25);
            this.cmbDvorana.TabIndex = 14;
            //
            // lblKonec
            //
            this.lblKonec.AutoSize = true;
            this.lblKonec.Location = new System.Drawing.Point(30, 334);
            this.lblKonec.Name = "lblKonec";
            this.lblKonec.Size = new System.Drawing.Size(80, 19);
            this.lblKonec.TabIndex = 15;
            this.lblKonec.Tag = "sekundarno";
            this.lblKonec.Text = "(konec)";
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnShrani.Location = new System.Drawing.Point(32, 374);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(238, 46);
            this.btnShrani.TabIndex = 16;
            this.btnShrani.Text = "Shrani";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnPreklici.Location = new System.Drawing.Point(290, 374);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(238, 46);
            this.btnPreklici.TabIndex = 17;
            this.btnPreklici.Text = "Prekliči";
            //
            // TerminObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(560, 448);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblVadba);
            this.Controls.Add(this.cmbVadba);
            this.Controls.Add(this.lblDatum);
            this.Controls.Add(this.dtpDatum);
            this.Controls.Add(this.lblUra);
            this.Controls.Add(this.dtpUra);
            this.Controls.Add(this.lblTrajanje);
            this.Controls.Add(this.nudTrajanje);
            this.Controls.Add(this.lblKapaciteta);
            this.Controls.Add(this.nudKapaciteta);
            this.Controls.Add(this.lblTrener);
            this.Controls.Add(this.txtTrener);
            this.Controls.Add(this.lblDvorana);
            this.Controls.Add(this.cmbDvorana);
            this.Controls.Add(this.lblKonec);
            this.Controls.Add(this.btnShrani);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TerminObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – termin vadbe";
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapaciteta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblVadba;
        private System.Windows.Forms.ComboBox cmbVadba;
        private System.Windows.Forms.Label lblDatum;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label lblUra;
        private System.Windows.Forms.DateTimePicker dtpUra;
        private System.Windows.Forms.Label lblTrajanje;
        private System.Windows.Forms.NumericUpDown nudTrajanje;
        private System.Windows.Forms.Label lblKapaciteta;
        private System.Windows.Forms.NumericUpDown nudKapaciteta;
        private System.Windows.Forms.Label lblTrener;
        private System.Windows.Forms.TextBox txtTrener;
        private System.Windows.Forms.Label lblDvorana;
        private System.Windows.Forms.ComboBox cmbDvorana;
        private System.Windows.Forms.Label lblKonec;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
