namespace GymManager.Obrazci
{
    partial class TelefonPrijavaObrazec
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
            this.components = new System.ComponentModel.Container();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();
            this.picQr = new System.Windows.Forms.PictureBox();
            this.lblOdstevanje = new System.Windows.Forms.Label();
            this.lblNaslovStreznika = new System.Windows.Forms.Label();
            this.btnNovaKoda = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.tmrPreveri = new System.Windows.Forms.Timer(this.components);
            this.pnlKartica.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            this.SuspendLayout();
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.lblNaslov);
            this.pnlKartica.Controls.Add(this.lblOpis);
            this.pnlKartica.Controls.Add(this.picQr);
            this.pnlKartica.Controls.Add(this.lblOdstevanje);
            this.pnlKartica.Controls.Add(this.lblNaslovStreznika);
            this.pnlKartica.Controls.Add(this.btnNovaKoda);
            this.pnlKartica.Controls.Add(this.btnPreklici);
            this.pnlKartica.Location = new System.Drawing.Point(32, 32);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(380, 570);
            this.pnlKartica.TabIndex = 0;
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(28, 26);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(140, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "naslov";
            this.lblNaslov.Text = "Prijava s telefonom";
            //
            // lblOpis
            //
            this.lblOpis.Location = new System.Drawing.Point(30, 74);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(320, 44);
            this.lblOpis.TabIndex = 1;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Skeniraj kodo s kamero telefona. Telefon mora biti v istem omrežju (Wi-Fi ali hotspot).";
            //
            // picQr
            //
            this.picQr.BackColor = System.Drawing.Color.White;
            this.picQr.Location = new System.Drawing.Point(50, 132);
            this.picQr.Name = "picQr";
            this.picQr.Size = new System.Drawing.Size(280, 280);
            this.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 2;
            this.picQr.TabStop = false;
            //
            // lblOdstevanje
            //
            this.lblOdstevanje.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblOdstevanje.Location = new System.Drawing.Point(30, 424);
            this.lblOdstevanje.Name = "lblOdstevanje";
            this.lblOdstevanje.Size = new System.Drawing.Size(320, 26);
            this.lblOdstevanje.TabIndex = 3;
            this.lblOdstevanje.Tag = "poudarek";
            this.lblOdstevanje.Text = "(odštevanje)";
            this.lblOdstevanje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblNaslovStreznika
            //
            this.lblNaslovStreznika.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNaslovStreznika.Location = new System.Drawing.Point(30, 452);
            this.lblNaslovStreznika.Name = "lblNaslovStreznika";
            this.lblNaslovStreznika.Size = new System.Drawing.Size(320, 36);
            this.lblNaslovStreznika.TabIndex = 4;
            this.lblNaslovStreznika.Tag = "sekundarno";
            this.lblNaslovStreznika.Text = "(naslov)";
            this.lblNaslovStreznika.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // btnNovaKoda
            //
            this.btnNovaKoda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaKoda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaKoda.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNovaKoda.Location = new System.Drawing.Point(30, 500);
            this.btnNovaKoda.Name = "btnNovaKoda";
            this.btnNovaKoda.Sekundarni = true;
            this.btnNovaKoda.Size = new System.Drawing.Size(154, 42);
            this.btnNovaKoda.TabIndex = 5;
            this.btnNovaKoda.Text = "Nova koda";
            this.btnNovaKoda.Click += new System.EventHandler(this.btnNovaKoda_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPreklici.Location = new System.Drawing.Point(196, 500);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(154, 42);
            this.btnPreklici.TabIndex = 6;
            this.btnPreklici.Text = "Prekliči";
            //
            // tmrPreveri
            //
            this.tmrPreveri.Interval = 1000;
            this.tmrPreveri.Tick += new System.EventHandler(this.tmrPreveri_Tick);
            //
            // TelefonPrijavaObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(444, 634);
            this.Controls.Add(this.pnlKartica);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TelefonPrijavaObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – prijava s telefonom";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TelefonPrijavaObrazec_FormClosing);
            this.Load += new System.EventHandler(this.TelefonPrijavaObrazec_Load);
            this.pnlKartica.ResumeLayout(false);
            this.pnlKartica.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.PictureBox picQr;
        private System.Windows.Forms.Label lblOdstevanje;
        private System.Windows.Forms.Label lblNaslovStreznika;
        private GymManager.Kontrole.ZeleniGumb btnNovaKoda;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
        private System.Windows.Forms.Timer tmrPreveri;
    }
}
