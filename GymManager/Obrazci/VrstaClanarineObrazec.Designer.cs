namespace GymManager.Obrazci
{
    partial class VrstaClanarineObrazec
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
            this.lblNaziv = new System.Windows.Forms.Label();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.lblTrajanje = new System.Windows.Forms.Label();
            this.nudTrajanje = new System.Windows.Forms.NumericUpDown();
            this.lblCena = new System.Windows.Forms.Label();
            this.nudCena = new System.Windows.Forms.NumericUpDown();
            this.lblOpis = new System.Windows.Forms.Label();
            this.txtOpis = new System.Windows.Forms.TextBox();
            this.chkPriporocena = new System.Windows.Forms.CheckBox();
            this.chkAktivna = new System.Windows.Forms.CheckBox();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).BeginInit();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(165, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Nova vrsta članarine";
            //
            // lblNaziv
            //
            this.lblNaziv.AutoSize = true;
            this.lblNaziv.Location = new System.Drawing.Point(30, 72);
            this.lblNaziv.Name = "lblNaziv";
            this.lblNaziv.Size = new System.Drawing.Size(46, 19);
            this.lblNaziv.TabIndex = 1;
            this.lblNaziv.Text = "Naziv";
            //
            // txtNaziv
            //
            this.txtNaziv.Location = new System.Drawing.Point(32, 94);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(456, 25);
            this.txtNaziv.TabIndex = 2;
            //
            // lblTrajanje
            //
            this.lblTrajanje.AutoSize = true;
            this.lblTrajanje.Location = new System.Drawing.Point(30, 138);
            this.lblTrajanje.Name = "lblTrajanje";
            this.lblTrajanje.Size = new System.Drawing.Size(97, 19);
            this.lblTrajanje.TabIndex = 3;
            this.lblTrajanje.Text = "Trajanje (dni)";
            //
            // nudTrajanje
            //
            this.nudTrajanje.Location = new System.Drawing.Point(32, 160);
            this.nudTrajanje.Maximum = new decimal(new int[] {
            730,
            0,
            0,
            0});
            this.nudTrajanje.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTrajanje.Name = "nudTrajanje";
            this.nudTrajanje.Size = new System.Drawing.Size(218, 25);
            this.nudTrajanje.TabIndex = 4;
            this.nudTrajanje.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            //
            // lblCena
            //
            this.lblCena.AutoSize = true;
            this.lblCena.Location = new System.Drawing.Point(268, 138);
            this.lblCena.Name = "lblCena";
            this.lblCena.Size = new System.Drawing.Size(66, 19);
            this.lblCena.TabIndex = 5;
            this.lblCena.Text = "Cena (€)";
            //
            // nudCena
            //
            this.nudCena.DecimalPlaces = 2;
            this.nudCena.Location = new System.Drawing.Point(270, 160);
            this.nudCena.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudCena.Name = "nudCena";
            this.nudCena.Size = new System.Drawing.Size(218, 25);
            this.nudCena.TabIndex = 6;
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(30, 204);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(38, 19);
            this.lblOpis.TabIndex = 7;
            this.lblOpis.Text = "Opis";
            //
            // txtOpis
            //
            this.txtOpis.Location = new System.Drawing.Point(32, 226);
            this.txtOpis.Multiline = true;
            this.txtOpis.Name = "txtOpis";
            this.txtOpis.Size = new System.Drawing.Size(456, 70);
            this.txtOpis.TabIndex = 8;
            //
            // chkPriporocena
            //
            this.chkPriporocena.AutoSize = true;
            this.chkPriporocena.Location = new System.Drawing.Point(32, 312);
            this.chkPriporocena.Name = "chkPriporocena";
            this.chkPriporocena.Size = new System.Drawing.Size(300, 23);
            this.chkPriporocena.TabIndex = 9;
            this.chkPriporocena.Text = "Priporočena (označena na začetni strani)";
            //
            // chkAktivna
            //
            this.chkAktivna.AutoSize = true;
            this.chkAktivna.Checked = true;
            this.chkAktivna.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktivna.Location = new System.Drawing.Point(32, 340);
            this.chkAktivna.Name = "chkAktivna";
            this.chkAktivna.Size = new System.Drawing.Size(240, 23);
            this.chkAktivna.TabIndex = 10;
            this.chkAktivna.Text = "Aktivna (v prodaji in na ceniku)";
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnShrani.Location = new System.Drawing.Point(32, 390);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(218, 46);
            this.btnShrani.TabIndex = 11;
            this.btnShrani.Text = "Shrani";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnPreklici.Location = new System.Drawing.Point(270, 390);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(218, 46);
            this.btnPreklici.TabIndex = 12;
            this.btnPreklici.Text = "Prekliči";
            //
            // VrstaClanarineObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(520, 464);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblTrajanje);
            this.Controls.Add(this.nudTrajanje);
            this.Controls.Add(this.lblCena);
            this.Controls.Add(this.nudCena);
            this.Controls.Add(this.lblOpis);
            this.Controls.Add(this.txtOpis);
            this.Controls.Add(this.chkPriporocena);
            this.Controls.Add(this.chkAktivna);
            this.Controls.Add(this.btnShrani);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VrstaClanarineObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – vrsta članarine";
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label lblTrajanje;
        private System.Windows.Forms.NumericUpDown nudTrajanje;
        private System.Windows.Forms.Label lblCena;
        private System.Windows.Forms.NumericUpDown nudCena;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.TextBox txtOpis;
        private System.Windows.Forms.CheckBox chkPriporocena;
        private System.Windows.Forms.CheckBox chkAktivna;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
