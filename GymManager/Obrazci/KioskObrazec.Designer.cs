namespace GymManager.Obrazci
{
    partial class KioskObrazec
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
            this.pnlGlava = new System.Windows.Forms.Panel();
            this.lblUra = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlSpodaj = new System.Windows.Forms.Panel();
            this.lblIzhod = new System.Windows.Forms.Label();
            this.btnVnesi = new GymManager.Kontrole.ZeleniGumb();
            this.txtKoda = new System.Windows.Forms.TextBox();
            this.lblRocno = new System.Windows.Forms.Label();
            this.pnlKamera = new GymManager.Kontrole.ZaobljenPanel();
            this.picKamera = new System.Windows.Forms.PictureBox();
            this.lblKameraStatus = new System.Windows.Forms.Label();
            this.pnlDesno = new GymManager.Kontrole.ZaobljenPanel();
            this.pnlRezultat = new System.Windows.Forms.Panel();
            this.lblRezultatOpis = new System.Windows.Forms.Label();
            this.lblRezultatNaslov = new System.Windows.Forms.Label();
            this.picClan = new System.Windows.Forms.PictureBox();
            this.pnlCakanje = new System.Windows.Forms.Panel();
            this.lblPodnavodilo = new System.Windows.Forms.Label();
            this.lblNavodilo = new System.Windows.Forms.Label();
            this.tmrUra = new System.Windows.Forms.Timer(this.components);
            this.tmrRezultat = new System.Windows.Forms.Timer(this.components);
            this.pnlGlava.SuspendLayout();
            this.pnlSpodaj.SuspendLayout();
            this.pnlKamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picKamera)).BeginInit();
            this.pnlDesno.SuspendLayout();
            this.pnlRezultat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClan)).BeginInit();
            this.pnlCakanje.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlGlava
            //
            this.pnlGlava.Controls.Add(this.lblUra);
            this.pnlGlava.Controls.Add(this.lblLogo);
            this.pnlGlava.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGlava.Location = new System.Drawing.Point(0, 0);
            this.pnlGlava.Name = "pnlGlava";
            this.pnlGlava.Size = new System.Drawing.Size(1280, 90);
            this.pnlGlava.TabIndex = 0;
            //
            // lblUra
            //
            this.lblUra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUra.Font = new System.Drawing.Font("Segoe UI Semibold", 24F);
            this.lblUra.Location = new System.Drawing.Point(1000, 22);
            this.lblUra.Name = "lblUra";
            this.lblUra.Size = new System.Drawing.Size(240, 48);
            this.lblUra.TabIndex = 1;
            this.lblUra.Text = "00:00";
            this.lblUra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblLogo.Location = new System.Drawing.Point(38, 26);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(180, 37);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "(fitnes)";
            //
            // pnlSpodaj
            //
            this.pnlSpodaj.Controls.Add(this.lblIzhod);
            this.pnlSpodaj.Controls.Add(this.btnVnesi);
            this.pnlSpodaj.Controls.Add(this.txtKoda);
            this.pnlSpodaj.Controls.Add(this.lblRocno);
            this.pnlSpodaj.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSpodaj.Location = new System.Drawing.Point(0, 700);
            this.pnlSpodaj.Name = "pnlSpodaj";
            this.pnlSpodaj.Size = new System.Drawing.Size(1280, 100);
            this.pnlSpodaj.TabIndex = 3;
            //
            // lblIzhod
            //
            this.lblIzhod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIzhod.Location = new System.Drawing.Point(900, 50);
            this.lblIzhod.Name = "lblIzhod";
            this.lblIzhod.Size = new System.Drawing.Size(340, 22);
            this.lblIzhod.TabIndex = 3;
            this.lblIzhod.Tag = "sekundarno";
            this.lblIzhod.Text = "Esc – izhod iz kiosk načina";
            this.lblIzhod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnVnesi
            //
            this.btnVnesi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVnesi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVnesi.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnVnesi.Location = new System.Drawing.Point(472, 38);
            this.btnVnesi.Name = "btnVnesi";
            this.btnVnesi.Sekundarni = true;
            this.btnVnesi.Size = new System.Drawing.Size(130, 40);
            this.btnVnesi.TabIndex = 2;
            this.btnVnesi.Text = "Vnesi";
            this.btnVnesi.Click += new System.EventHandler(this.btnVnesi_Click);
            //
            // txtKoda
            //
            this.txtKoda.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtKoda.Location = new System.Drawing.Point(42, 42);
            this.txtKoda.Name = "txtKoda";
            this.txtKoda.Size = new System.Drawing.Size(414, 31);
            this.txtKoda.TabIndex = 1;
            this.txtKoda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKoda_KeyDown);
            //
            // lblRocno
            //
            this.lblRocno.AutoSize = true;
            this.lblRocno.Location = new System.Drawing.Point(40, 14);
            this.lblRocno.Name = "lblRocno";
            this.lblRocno.Size = new System.Drawing.Size(300, 19);
            this.lblRocno.TabIndex = 0;
            this.lblRocno.Tag = "sekundarno";
            this.lblRocno.Text = "Ročni vnos kode ali USB čitalec (Enter):";
            //
            // pnlKamera
            //
            this.pnlKamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKamera.Controls.Add(this.picKamera);
            this.pnlKamera.Controls.Add(this.lblKameraStatus);
            this.pnlKamera.Location = new System.Drawing.Point(40, 100);
            this.pnlKamera.Name = "pnlKamera";
            this.pnlKamera.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKamera.Polmer = 14;
            this.pnlKamera.Size = new System.Drawing.Size(580, 590);
            this.pnlKamera.TabIndex = 1;
            //
            // picKamera
            //
            this.picKamera.BackColor = System.Drawing.Color.Black;
            this.picKamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picKamera.Location = new System.Drawing.Point(12, 12);
            this.picKamera.Name = "picKamera";
            this.picKamera.Size = new System.Drawing.Size(556, 534);
            this.picKamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picKamera.TabIndex = 0;
            this.picKamera.TabStop = false;
            //
            // lblKameraStatus
            //
            this.lblKameraStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblKameraStatus.Location = new System.Drawing.Point(12, 546);
            this.lblKameraStatus.Name = "lblKameraStatus";
            this.lblKameraStatus.Size = new System.Drawing.Size(556, 32);
            this.lblKameraStatus.TabIndex = 1;
            this.lblKameraStatus.Tag = "sekundarno";
            this.lblKameraStatus.Text = "(kamera)";
            this.lblKameraStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlDesno
            //
            this.pnlDesno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlDesno.Controls.Add(this.pnlRezultat);
            this.pnlDesno.Controls.Add(this.pnlCakanje);
            this.pnlDesno.Location = new System.Drawing.Point(640, 100);
            this.pnlDesno.Name = "pnlDesno";
            this.pnlDesno.Padding = new System.Windows.Forms.Padding(16);
            this.pnlDesno.Polmer = 14;
            this.pnlDesno.Size = new System.Drawing.Size(600, 590);
            this.pnlDesno.TabIndex = 2;
            //
            // pnlRezultat
            //
            this.pnlRezultat.Controls.Add(this.lblRezultatOpis);
            this.pnlRezultat.Controls.Add(this.lblRezultatNaslov);
            this.pnlRezultat.Controls.Add(this.picClan);
            this.pnlRezultat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRezultat.Location = new System.Drawing.Point(16, 16);
            this.pnlRezultat.Name = "pnlRezultat";
            this.pnlRezultat.Size = new System.Drawing.Size(568, 558);
            this.pnlRezultat.TabIndex = 1;
            this.pnlRezultat.Visible = false;
            this.pnlRezultat.Resize += new System.EventHandler(this.pnlRezultat_Resize);
            //
            // lblRezultatOpis
            //
            this.lblRezultatOpis.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblRezultatOpis.Location = new System.Drawing.Point(20, 330);
            this.lblRezultatOpis.Name = "lblRezultatOpis";
            this.lblRezultatOpis.Size = new System.Drawing.Size(528, 120);
            this.lblRezultatOpis.TabIndex = 2;
            this.lblRezultatOpis.Text = "(opis)";
            this.lblRezultatOpis.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lblRezultatNaslov
            //
            this.lblRezultatNaslov.Font = new System.Drawing.Font("Segoe UI Semibold", 30F);
            this.lblRezultatNaslov.Location = new System.Drawing.Point(20, 250);
            this.lblRezultatNaslov.Name = "lblRezultatNaslov";
            this.lblRezultatNaslov.Size = new System.Drawing.Size(528, 70);
            this.lblRezultatNaslov.TabIndex = 1;
            this.lblRezultatNaslov.Text = "(naslov)";
            this.lblRezultatNaslov.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picClan
            //
            this.picClan.Location = new System.Drawing.Point(204, 60);
            this.picClan.Name = "picClan";
            this.picClan.Size = new System.Drawing.Size(160, 160);
            this.picClan.TabIndex = 0;
            this.picClan.TabStop = false;
            //
            // pnlCakanje
            //
            this.pnlCakanje.Controls.Add(this.lblPodnavodilo);
            this.pnlCakanje.Controls.Add(this.lblNavodilo);
            this.pnlCakanje.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCakanje.Location = new System.Drawing.Point(16, 16);
            this.pnlCakanje.Name = "pnlCakanje";
            this.pnlCakanje.Size = new System.Drawing.Size(568, 558);
            this.pnlCakanje.TabIndex = 0;
            //
            // lblPodnavodilo
            //
            this.lblPodnavodilo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPodnavodilo.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblPodnavodilo.Location = new System.Drawing.Point(0, 300);
            this.lblPodnavodilo.Name = "lblPodnavodilo";
            this.lblPodnavodilo.Size = new System.Drawing.Size(568, 60);
            this.lblPodnavodilo.TabIndex = 1;
            this.lblPodnavodilo.Tag = "sekundarno";
            this.lblPodnavodilo.Text = "Ob prihodu in ob odhodu drži telefon ali člansko kartico pred kamero.";
            this.lblPodnavodilo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lblNavodilo
            //
            this.lblNavodilo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavodilo.Font = new System.Drawing.Font("Segoe UI Semibold", 30F);
            this.lblNavodilo.Location = new System.Drawing.Point(0, 0);
            this.lblNavodilo.Name = "lblNavodilo";
            this.lblNavodilo.Size = new System.Drawing.Size(568, 300);
            this.lblNavodilo.TabIndex = 0;
            this.lblNavodilo.Text = "Pokaži svojo QR kodo";
            this.lblNavodilo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            //
            // tmrUra
            //
            this.tmrUra.Enabled = true;
            this.tmrUra.Interval = 1000;
            this.tmrUra.Tick += new System.EventHandler(this.tmrUra_Tick);
            //
            // tmrRezultat
            //
            this.tmrRezultat.Interval = 3000;
            this.tmrRezultat.Tick += new System.EventHandler(this.tmrRezultat_Tick);
            //
            // KioskObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlKamera);
            this.Controls.Add(this.pnlDesno);
            this.Controls.Add(this.pnlSpodaj);
            this.Controls.Add(this.pnlGlava);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "KioskObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymManager – kiosk";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.KioskObrazec_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.KioskObrazec_FormClosed);
            this.Load += new System.EventHandler(this.KioskObrazec_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KioskObrazec_KeyDown);
            this.Resize += new System.EventHandler(this.KioskObrazec_Resize);
            this.pnlGlava.ResumeLayout(false);
            this.pnlGlava.PerformLayout();
            this.pnlSpodaj.ResumeLayout(false);
            this.pnlSpodaj.PerformLayout();
            this.pnlKamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picKamera)).EndInit();
            this.pnlDesno.ResumeLayout(false);
            this.pnlRezultat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picClan)).EndInit();
            this.pnlCakanje.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlGlava;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblUra;
        private GymManager.Kontrole.ZaobljenPanel pnlKamera;
        private System.Windows.Forms.PictureBox picKamera;
        private System.Windows.Forms.Label lblKameraStatus;
        private GymManager.Kontrole.ZaobljenPanel pnlDesno;
        private System.Windows.Forms.Panel pnlCakanje;
        private System.Windows.Forms.Label lblNavodilo;
        private System.Windows.Forms.Label lblPodnavodilo;
        private System.Windows.Forms.Panel pnlRezultat;
        private System.Windows.Forms.PictureBox picClan;
        private System.Windows.Forms.Label lblRezultatNaslov;
        private System.Windows.Forms.Label lblRezultatOpis;
        private System.Windows.Forms.Panel pnlSpodaj;
        private System.Windows.Forms.Label lblRocno;
        private System.Windows.Forms.TextBox txtKoda;
        private GymManager.Kontrole.ZeleniGumb btnVnesi;
        private System.Windows.Forms.Label lblIzhod;
        private System.Windows.Forms.Timer tmrUra;
        private System.Windows.Forms.Timer tmrRezultat;
    }
}
