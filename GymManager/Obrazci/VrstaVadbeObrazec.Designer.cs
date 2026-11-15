namespace GymManager.Obrazci
{
    partial class VrstaVadbeObrazec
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
            this.lblBarva = new System.Windows.Forms.Label();
            this.pnlBarva = new System.Windows.Forms.Panel();
            this.btnBarva = new GymManager.Kontrole.ZeleniGumb();
            this.lblOpis = new System.Windows.Forms.Label();
            this.txtOpis = new System.Windows.Forms.TextBox();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.cdBarva = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).BeginInit();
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
            this.lblNaslov.Text = "Nova vadba";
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
            this.lblTrajanje.Size = new System.Drawing.Size(100, 19);
            this.lblTrajanje.TabIndex = 3;
            this.lblTrajanje.Text = "Trajanje (min)";
            //
            // nudTrajanje
            //
            this.nudTrajanje.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudTrajanje.Location = new System.Drawing.Point(32, 160);
            this.nudTrajanje.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.nudTrajanje.Minimum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudTrajanje.Name = "nudTrajanje";
            this.nudTrajanje.Size = new System.Drawing.Size(218, 25);
            this.nudTrajanje.TabIndex = 4;
            this.nudTrajanje.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            //
            // lblBarva
            //
            this.lblBarva.AutoSize = true;
            this.lblBarva.Location = new System.Drawing.Point(268, 138);
            this.lblBarva.Name = "lblBarva";
            this.lblBarva.Size = new System.Drawing.Size(47, 19);
            this.lblBarva.TabIndex = 5;
            this.lblBarva.Text = "Barva";
            //
            // pnlBarva
            //
            this.pnlBarva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlBarva.Location = new System.Drawing.Point(270, 160);
            this.pnlBarva.Name = "pnlBarva";
            this.pnlBarva.Size = new System.Drawing.Size(40, 32);
            this.pnlBarva.TabIndex = 6;
            //
            // btnBarva
            //
            this.btnBarva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBarva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarva.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnBarva.Location = new System.Drawing.Point(320, 156);
            this.btnBarva.Name = "btnBarva";
            this.btnBarva.Sekundarni = true;
            this.btnBarva.Size = new System.Drawing.Size(168, 38);
            this.btnBarva.TabIndex = 7;
            this.btnBarva.Text = "Izberi barvo";
            this.btnBarva.Click += new System.EventHandler(this.btnBarva_Click);
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(30, 210);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(38, 19);
            this.lblOpis.TabIndex = 8;
            this.lblOpis.Text = "Opis";
            //
            // txtOpis
            //
            this.txtOpis.Location = new System.Drawing.Point(32, 232);
            this.txtOpis.Multiline = true;
            this.txtOpis.Name = "txtOpis";
            this.txtOpis.Size = new System.Drawing.Size(456, 70);
            this.txtOpis.TabIndex = 9;
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnShrani.Location = new System.Drawing.Point(32, 326);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(218, 46);
            this.btnShrani.TabIndex = 10;
            this.btnShrani.Text = "Shrani";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnPreklici.Location = new System.Drawing.Point(270, 326);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(218, 46);
            this.btnPreklici.TabIndex = 11;
            this.btnPreklici.Text = "Prekliči";
            //
            // cdBarva
            //
            this.cdBarva.FullOpen = true;
            //
            // VrstaVadbeObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(520, 400);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblNaziv);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.lblTrajanje);
            this.Controls.Add(this.nudTrajanje);
            this.Controls.Add(this.lblBarva);
            this.Controls.Add(this.pnlBarva);
            this.Controls.Add(this.btnBarva);
            this.Controls.Add(this.lblOpis);
            this.Controls.Add(this.txtOpis);
            this.Controls.Add(this.btnShrani);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VrstaVadbeObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – vadba";
            ((System.ComponentModel.ISupportInitialize)(this.nudTrajanje)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label lblTrajanje;
        private System.Windows.Forms.NumericUpDown nudTrajanje;
        private System.Windows.Forms.Label lblBarva;
        private System.Windows.Forms.Panel pnlBarva;
        private GymManager.Kontrole.ZeleniGumb btnBarva;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.TextBox txtOpis;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
        private System.Windows.Forms.ColorDialog cdBarva;
    }
}
