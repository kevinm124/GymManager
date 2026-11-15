namespace GymManager.Obrazci
{
    partial class GlavniObrazec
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
            this.pnlMeni = new System.Windows.Forms.Panel();
            this.flpMeni = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoSimbol = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlZgoraj = new System.Windows.Forms.Panel();
            this.lblNaslovStrani = new System.Windows.Forms.Label();
            this.flpZgorajDesno = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOdjava = new GymManager.Kontrole.ZeleniGumb();
            this.btnJezik = new GymManager.Kontrole.ZeleniGumb();
            this.lblUporabnik = new System.Windows.Forms.Label();
            this.pnlVsebina = new System.Windows.Forms.Panel();
            this.pnlMeni.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlZgoraj.SuspendLayout();
            this.flpZgorajDesno.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlMeni
            //
            this.pnlMeni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlMeni.Controls.Add(this.flpMeni);
            this.pnlMeni.Controls.Add(this.pnlLogo);
            this.pnlMeni.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMeni.Location = new System.Drawing.Point(0, 0);
            this.pnlMeni.Name = "pnlMeni";
            this.pnlMeni.Size = new System.Drawing.Size(240, 761);
            this.pnlMeni.TabIndex = 2;
            this.pnlMeni.Tag = "povrsina";
            //
            // flpMeni
            //
            this.flpMeni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMeni.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMeni.Location = new System.Drawing.Point(0, 84);
            this.flpMeni.Name = "flpMeni";
            this.flpMeni.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpMeni.Size = new System.Drawing.Size(240, 677);
            this.flpMeni.TabIndex = 1;
            this.flpMeni.WrapContents = false;
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.lblLogoSimbol);
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(240, 84);
            this.pnlLogo.TabIndex = 0;
            //
            // lblLogoSimbol
            //
            this.lblLogoSimbol.AutoSize = true;
            this.lblLogoSimbol.Font = new System.Drawing.Font("Segoe MDL2 Assets", 18F);
            this.lblLogoSimbol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblLogoSimbol.Location = new System.Drawing.Point(24, 28);
            this.lblLogoSimbol.Name = "lblLogoSimbol";
            this.lblLogoSimbol.Size = new System.Drawing.Size(30, 24);
            this.lblLogoSimbol.TabIndex = 1;
            this.lblLogoSimbol.Tag = "poudarek";
            this.lblLogoSimbol.Text = "";
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblLogo.Location = new System.Drawing.Point(58, 26);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(117, 25);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Tag = "podnaslov";
            this.lblLogo.Text = "GymManager";
            //
            // pnlZgoraj
            //
            this.pnlZgoraj.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlZgoraj.Controls.Add(this.lblNaslovStrani);
            this.pnlZgoraj.Controls.Add(this.flpZgorajDesno);
            this.pnlZgoraj.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlZgoraj.Location = new System.Drawing.Point(240, 0);
            this.pnlZgoraj.Name = "pnlZgoraj";
            this.pnlZgoraj.Size = new System.Drawing.Size(1024, 84);
            this.pnlZgoraj.TabIndex = 1;
            this.pnlZgoraj.Tag = "povrsina";
            //
            // lblNaslovStrani
            //
            this.lblNaslovStrani.AutoSize = true;
            this.lblNaslovStrani.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblNaslovStrani.Location = new System.Drawing.Point(28, 28);
            this.lblNaslovStrani.Name = "lblNaslovStrani";
            this.lblNaslovStrani.Size = new System.Drawing.Size(128, 25);
            this.lblNaslovStrani.TabIndex = 0;
            this.lblNaslovStrani.Tag = "podnaslov";
            this.lblNaslovStrani.Text = "Naslov strani";
            //
            // flpZgorajDesno
            //
            this.flpZgorajDesno.Controls.Add(this.btnOdjava);
            this.flpZgorajDesno.Controls.Add(this.btnJezik);
            this.flpZgorajDesno.Controls.Add(this.lblUporabnik);
            this.flpZgorajDesno.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpZgorajDesno.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpZgorajDesno.Location = new System.Drawing.Point(504, 0);
            this.flpZgorajDesno.Name = "flpZgorajDesno";
            this.flpZgorajDesno.Padding = new System.Windows.Forms.Padding(0, 20, 20, 0);
            this.flpZgorajDesno.Size = new System.Drawing.Size(520, 84);
            this.flpZgorajDesno.TabIndex = 1;
            this.flpZgorajDesno.WrapContents = false;
            //
            // btnOdjava
            //
            this.btnOdjava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdjava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjava.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdjava.Location = new System.Drawing.Point(387, 23);
            this.btnOdjava.Name = "btnOdjava";
            this.btnOdjava.Sekundarni = true;
            this.btnOdjava.Size = new System.Drawing.Size(110, 40);
            this.btnOdjava.TabIndex = 0;
            this.btnOdjava.Text = "Odjava";
            this.btnOdjava.Click += new System.EventHandler(this.btnOdjava_Click);
            //
            // btnJezik
            //
            this.btnJezik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJezik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJezik.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnJezik.Location = new System.Drawing.Point(321, 23);
            this.btnJezik.Name = "btnJezik";
            this.btnJezik.Sekundarni = true;
            this.btnJezik.Size = new System.Drawing.Size(60, 40);
            this.btnJezik.TabIndex = 1;
            this.btnJezik.Text = "EN";
            this.btnJezik.Click += new System.EventHandler(this.btnJezik_Click);
            //
            // lblUporabnik
            //
            this.lblUporabnik.AutoSize = true;
            this.lblUporabnik.Location = new System.Drawing.Point(180, 31);
            this.lblUporabnik.Margin = new System.Windows.Forms.Padding(3, 11, 12, 0);
            this.lblUporabnik.Name = "lblUporabnik";
            this.lblUporabnik.Size = new System.Drawing.Size(126, 19);
            this.lblUporabnik.TabIndex = 2;
            this.lblUporabnik.Tag = "sekundarno";
            this.lblUporabnik.Text = "Ime Priimek · vloga";
            //
            // pnlVsebina
            //
            this.pnlVsebina.AutoScroll = true;
            this.pnlVsebina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVsebina.Location = new System.Drawing.Point(240, 84);
            this.pnlVsebina.Name = "pnlVsebina";
            this.pnlVsebina.Padding = new System.Windows.Forms.Padding(28);
            this.pnlVsebina.Size = new System.Drawing.Size(1024, 677);
            this.pnlVsebina.TabIndex = 0;
            //
            // GlavniObrazec
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(1264, 761);
            this.Controls.Add(this.pnlVsebina);
            this.Controls.Add(this.pnlZgoraj);
            this.Controls.Add(this.pnlMeni);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "GlavniObrazec";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GlavniObrazec_FormClosed);
            this.pnlMeni.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlZgoraj.ResumeLayout(false);
            this.pnlZgoraj.PerformLayout();
            this.flpZgorajDesno.ResumeLayout(false);
            this.flpZgorajDesno.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMeni;
        private System.Windows.Forms.FlowLayoutPanel flpMeni;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoSimbol;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlZgoraj;
        private System.Windows.Forms.Label lblNaslovStrani;
        private System.Windows.Forms.FlowLayoutPanel flpZgorajDesno;
        private GymManager.Kontrole.ZeleniGumb btnOdjava;
        private GymManager.Kontrole.ZeleniGumb btnJezik;
        private System.Windows.Forms.Label lblUporabnik;
        private System.Windows.Forms.Panel pnlVsebina;
    }
}
