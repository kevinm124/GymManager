namespace GymManager.Obrazci
{
    partial class ProdajaClanarineObrazec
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
            this.pnlClan = new GymManager.Kontrole.ZaobljenPanel();
            this.lblTrenutna = new System.Windows.Forms.Label();
            this.lblClanEmail = new System.Windows.Forms.Label();
            this.lblClanIme = new System.Windows.Forms.Label();
            this.lblVrsta = new System.Windows.Forms.Label();
            this.cmbVrsta = new System.Windows.Forms.ComboBox();
            this.lblNacin = new System.Windows.Forms.Label();
            this.cmbNacin = new System.Windows.Forms.ComboBox();
            this.pnlPovzetek = new GymManager.Kontrole.ZaobljenPanel();
            this.lblZnesek = new System.Windows.Forms.Label();
            this.lblZaPlaciloNaslov = new System.Windows.Forms.Label();
            this.lblOpomba = new System.Windows.Forms.Label();
            this.lblObdobje = new System.Windows.Forms.Label();
            this.lblObdobjeNaslov = new System.Windows.Forms.Label();
            this.btnProdaj = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.pnlClan.SuspendLayout();
            this.pnlPovzetek.SuspendLayout();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(125, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Prodaja članarine";
            //
            // pnlClan
            //
            this.pnlClan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlClan.Controls.Add(this.lblTrenutna);
            this.pnlClan.Controls.Add(this.lblClanEmail);
            this.pnlClan.Controls.Add(this.lblClanIme);
            this.pnlClan.Location = new System.Drawing.Point(32, 66);
            this.pnlClan.Name = "pnlClan";
            this.pnlClan.Padding = new System.Windows.Forms.Padding(16);
            this.pnlClan.Polmer = 14;
            this.pnlClan.Size = new System.Drawing.Size(496, 108);
            this.pnlClan.TabIndex = 1;
            //
            // lblTrenutna
            //
            this.lblTrenutna.AutoSize = true;
            this.lblTrenutna.Location = new System.Drawing.Point(20, 72);
            this.lblTrenutna.Name = "lblTrenutna";
            this.lblTrenutna.Size = new System.Drawing.Size(130, 19);
            this.lblTrenutna.TabIndex = 2;
            this.lblTrenutna.Text = "(trenutna članarina)";
            //
            // lblClanEmail
            //
            this.lblClanEmail.AutoSize = true;
            this.lblClanEmail.Location = new System.Drawing.Point(20, 44);
            this.lblClanEmail.Name = "lblClanEmail";
            this.lblClanEmail.Size = new System.Drawing.Size(50, 19);
            this.lblClanEmail.TabIndex = 1;
            this.lblClanEmail.Tag = "sekundarno";
            this.lblClanEmail.Text = "(e-mail)";
            //
            // lblClanIme
            //
            this.lblClanIme.AutoSize = true;
            this.lblClanIme.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblClanIme.Location = new System.Drawing.Point(18, 14);
            this.lblClanIme.Name = "lblClanIme";
            this.lblClanIme.Size = new System.Drawing.Size(60, 25);
            this.lblClanIme.TabIndex = 0;
            this.lblClanIme.Text = "(član)";
            //
            // lblVrsta
            //
            this.lblVrsta.AutoSize = true;
            this.lblVrsta.Location = new System.Drawing.Point(30, 192);
            this.lblVrsta.Name = "lblVrsta";
            this.lblVrsta.Size = new System.Drawing.Size(107, 19);
            this.lblVrsta.TabIndex = 2;
            this.lblVrsta.Text = "Vrsta članarine";
            //
            // cmbVrsta
            //
            this.cmbVrsta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVrsta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVrsta.Location = new System.Drawing.Point(32, 214);
            this.cmbVrsta.Name = "cmbVrsta";
            this.cmbVrsta.Size = new System.Drawing.Size(496, 25);
            this.cmbVrsta.TabIndex = 3;
            this.cmbVrsta.SelectedIndexChanged += new System.EventHandler(this.cmbVrsta_SelectedIndexChanged);
            //
            // lblNacin
            //
            this.lblNacin.AutoSize = true;
            this.lblNacin.Location = new System.Drawing.Point(30, 256);
            this.lblNacin.Name = "lblNacin";
            this.lblNacin.Size = new System.Drawing.Size(97, 19);
            this.lblNacin.TabIndex = 4;
            this.lblNacin.Text = "Način plačila";
            //
            // cmbNacin
            //
            this.cmbNacin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNacin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbNacin.Items.AddRange(new object[] {
            "Gotovina",
            "Kartica"});
            this.cmbNacin.Location = new System.Drawing.Point(32, 278);
            this.cmbNacin.Name = "cmbNacin";
            this.cmbNacin.Size = new System.Drawing.Size(496, 25);
            this.cmbNacin.TabIndex = 5;
            //
            // pnlPovzetek
            //
            this.pnlPovzetek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlPovzetek.Controls.Add(this.lblZnesek);
            this.pnlPovzetek.Controls.Add(this.lblZaPlaciloNaslov);
            this.pnlPovzetek.Controls.Add(this.lblOpomba);
            this.pnlPovzetek.Controls.Add(this.lblObdobje);
            this.pnlPovzetek.Controls.Add(this.lblObdobjeNaslov);
            this.pnlPovzetek.Location = new System.Drawing.Point(32, 326);
            this.pnlPovzetek.Name = "pnlPovzetek";
            this.pnlPovzetek.Padding = new System.Windows.Forms.Padding(16);
            this.pnlPovzetek.Polmer = 14;
            this.pnlPovzetek.Size = new System.Drawing.Size(496, 128);
            this.pnlPovzetek.TabIndex = 6;
            //
            // lblZnesek
            //
            this.lblZnesek.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblZnesek.Location = new System.Drawing.Point(296, 40);
            this.lblZnesek.Name = "lblZnesek";
            this.lblZnesek.Size = new System.Drawing.Size(180, 44);
            this.lblZnesek.TabIndex = 4;
            this.lblZnesek.Tag = "poudarek";
            this.lblZnesek.Text = "0,00 €";
            this.lblZnesek.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblZaPlaciloNaslov
            //
            this.lblZaPlaciloNaslov.Location = new System.Drawing.Point(296, 16);
            this.lblZaPlaciloNaslov.Name = "lblZaPlaciloNaslov";
            this.lblZaPlaciloNaslov.Size = new System.Drawing.Size(180, 20);
            this.lblZaPlaciloNaslov.TabIndex = 3;
            this.lblZaPlaciloNaslov.Tag = "sekundarno";
            this.lblZaPlaciloNaslov.Text = "Za plačilo";
            this.lblZaPlaciloNaslov.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblOpomba
            //
            this.lblOpomba.AutoSize = true;
            this.lblOpomba.Location = new System.Drawing.Point(20, 76);
            this.lblOpomba.MaximumSize = new System.Drawing.Size(270, 0);
            this.lblOpomba.Name = "lblOpomba";
            this.lblOpomba.Size = new System.Drawing.Size(60, 19);
            this.lblOpomba.TabIndex = 2;
            this.lblOpomba.Tag = "sekundarno";
            this.lblOpomba.Text = "(opomba)";
            //
            // lblObdobje
            //
            this.lblObdobje.AutoSize = true;
            this.lblObdobje.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblObdobje.Location = new System.Drawing.Point(18, 40);
            this.lblObdobje.Name = "lblObdobje";
            this.lblObdobje.Size = new System.Drawing.Size(80, 21);
            this.lblObdobje.TabIndex = 1;
            this.lblObdobje.Text = "(od – do)";
            //
            // lblObdobjeNaslov
            //
            this.lblObdobjeNaslov.AutoSize = true;
            this.lblObdobjeNaslov.Location = new System.Drawing.Point(20, 16);
            this.lblObdobjeNaslov.Name = "lblObdobjeNaslov";
            this.lblObdobjeNaslov.Size = new System.Drawing.Size(62, 19);
            this.lblObdobjeNaslov.TabIndex = 0;
            this.lblObdobjeNaslov.Tag = "sekundarno";
            this.lblObdobjeNaslov.Text = "Obdobje";
            //
            // btnProdaj
            //
            this.btnProdaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProdaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProdaj.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnProdaj.Location = new System.Drawing.Point(32, 474);
            this.btnProdaj.Name = "btnProdaj";
            this.btnProdaj.Sekundarni = false;
            this.btnProdaj.Size = new System.Drawing.Size(496, 48);
            this.btnProdaj.TabIndex = 7;
            this.btnProdaj.Text = "Plačilo prejeto – prodaj članarino";
            this.btnProdaj.Click += new System.EventHandler(this.btnProdaj_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPreklici.Location = new System.Drawing.Point(32, 530);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(496, 40);
            this.btnPreklici.TabIndex = 8;
            this.btnPreklici.Text = "Prekliči";
            //
            // ProdajaClanarineObrazec
            //
            this.AcceptButton = this.btnProdaj;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(560, 596);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.pnlClan);
            this.Controls.Add(this.lblVrsta);
            this.Controls.Add(this.cmbVrsta);
            this.Controls.Add(this.lblNacin);
            this.Controls.Add(this.cmbNacin);
            this.Controls.Add(this.pnlPovzetek);
            this.Controls.Add(this.btnProdaj);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProdajaClanarineObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – prodaja članarine";
            this.pnlClan.ResumeLayout(false);
            this.pnlClan.PerformLayout();
            this.pnlPovzetek.ResumeLayout(false);
            this.pnlPovzetek.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private GymManager.Kontrole.ZaobljenPanel pnlClan;
        private System.Windows.Forms.Label lblClanIme;
        private System.Windows.Forms.Label lblClanEmail;
        private System.Windows.Forms.Label lblTrenutna;
        private System.Windows.Forms.Label lblVrsta;
        private System.Windows.Forms.ComboBox cmbVrsta;
        private System.Windows.Forms.Label lblNacin;
        private System.Windows.Forms.ComboBox cmbNacin;
        private GymManager.Kontrole.ZaobljenPanel pnlPovzetek;
        private System.Windows.Forms.Label lblObdobjeNaslov;
        private System.Windows.Forms.Label lblObdobje;
        private System.Windows.Forms.Label lblOpomba;
        private System.Windows.Forms.Label lblZaPlaciloNaslov;
        private System.Windows.Forms.Label lblZnesek;
        private GymManager.Kontrole.ZeleniGumb btnProdaj;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
