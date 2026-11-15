namespace GymManager.Obrazci
{
    partial class MojeVadbeUC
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
            this.pnlOrodja = new System.Windows.Forms.Panel();
            this.flpGumbi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrijava = new GymManager.Kontrole.ZeleniGumb();
            this.btnOdjava = new GymManager.Kontrole.ZeleniGumb();
            this.lblTeden = new System.Windows.Forms.Label();
            this.btnTaTeden = new GymManager.Kontrole.ZeleniGumb();
            this.btnNaslednji = new GymManager.Kontrole.ZeleniGumb();
            this.btnPrejsnji = new GymManager.Kontrole.ZeleniGumb();
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.urnik = new GymManager.Kontrole.UrnikKontrola();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlOrodja.SuspendLayout();
            this.flpGumbi.SuspendLayout();
            this.pnlKartica.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlOrodja
            //
            this.pnlOrodja.Controls.Add(this.flpGumbi);
            this.pnlOrodja.Controls.Add(this.lblTeden);
            this.pnlOrodja.Controls.Add(this.btnTaTeden);
            this.pnlOrodja.Controls.Add(this.btnNaslednji);
            this.pnlOrodja.Controls.Add(this.btnPrejsnji);
            this.pnlOrodja.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrodja.Location = new System.Drawing.Point(0, 0);
            this.pnlOrodja.Name = "pnlOrodja";
            this.pnlOrodja.Size = new System.Drawing.Size(1100, 76);
            this.pnlOrodja.TabIndex = 0;
            //
            // flpGumbi
            //
            this.flpGumbi.Controls.Add(this.btnPrijava);
            this.flpGumbi.Controls.Add(this.btnOdjava);
            this.flpGumbi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpGumbi.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpGumbi.Location = new System.Drawing.Point(760, 0);
            this.flpGumbi.Name = "flpGumbi";
            this.flpGumbi.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpGumbi.Size = new System.Drawing.Size(340, 76);
            this.flpGumbi.TabIndex = 4;
            this.flpGumbi.WrapContents = false;
            //
            // btnPrijava
            //
            this.btnPrijava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrijava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrijava.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrijava.Location = new System.Drawing.Point(187, 19);
            this.btnPrijava.Name = "btnPrijava";
            this.btnPrijava.Sekundarni = false;
            this.btnPrijava.Size = new System.Drawing.Size(150, 40);
            this.btnPrijava.TabIndex = 0;
            this.btnPrijava.Text = "Prijavi se";
            this.btnPrijava.Click += new System.EventHandler(this.btnPrijava_Click);
            //
            // btnOdjava
            //
            this.btnOdjava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdjava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjava.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOdjava.Location = new System.Drawing.Point(31, 19);
            this.btnOdjava.Name = "btnOdjava";
            this.btnOdjava.Sekundarni = true;
            this.btnOdjava.Size = new System.Drawing.Size(150, 40);
            this.btnOdjava.TabIndex = 1;
            this.btnOdjava.Text = "Odjavi se";
            this.btnOdjava.Click += new System.EventHandler(this.btnOdjava_Click);
            //
            // lblTeden
            //
            this.lblTeden.AutoSize = true;
            this.lblTeden.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTeden.Location = new System.Drawing.Point(224, 26);
            this.lblTeden.Name = "lblTeden";
            this.lblTeden.Size = new System.Drawing.Size(200, 25);
            this.lblTeden.TabIndex = 3;
            this.lblTeden.Text = "(teden)";
            //
            // btnTaTeden
            //
            this.btnTaTeden.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaTeden.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaTeden.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTaTeden.Location = new System.Drawing.Point(100, 18);
            this.btnTaTeden.Name = "btnTaTeden";
            this.btnTaTeden.Sekundarni = true;
            this.btnTaTeden.Size = new System.Drawing.Size(108, 40);
            this.btnTaTeden.TabIndex = 2;
            this.btnTaTeden.Text = "Ta teden";
            this.btnTaTeden.Click += new System.EventHandler(this.btnTaTeden_Click);
            //
            // btnNaslednji
            //
            this.btnNaslednji.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNaslednji.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNaslednji.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnNaslednji.Location = new System.Drawing.Point(50, 18);
            this.btnNaslednji.Name = "btnNaslednji";
            this.btnNaslednji.Sekundarni = true;
            this.btnNaslednji.Size = new System.Drawing.Size(44, 40);
            this.btnNaslednji.TabIndex = 1;
            this.btnNaslednji.Text = "›";
            this.btnNaslednji.Click += new System.EventHandler(this.btnNaslednji_Click);
            //
            // btnPrejsnji
            //
            this.btnPrejsnji.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrejsnji.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrejsnji.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnPrejsnji.Location = new System.Drawing.Point(0, 18);
            this.btnPrejsnji.Name = "btnPrejsnji";
            this.btnPrejsnji.Sekundarni = true;
            this.btnPrejsnji.Size = new System.Drawing.Size(44, 40);
            this.btnPrejsnji.TabIndex = 0;
            this.btnPrejsnji.Text = "‹";
            this.btnPrejsnji.Click += new System.EventHandler(this.btnPrejsnji_Click);
            //
            // pnlKartica
            //
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.urnik);
            this.pnlKartica.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartica.Location = new System.Drawing.Point(0, 76);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(12);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(1100, 532);
            this.pnlKartica.TabIndex = 1;
            //
            // urnik
            //
            this.urnik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urnik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.urnik.Location = new System.Drawing.Point(12, 12);
            this.urnik.Name = "urnik";
            this.urnik.Size = new System.Drawing.Size(1076, 508);
            this.urnik.TabIndex = 0;
            //
            // lblInfo
            //
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInfo.Location = new System.Drawing.Point(0, 608);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1100, 32);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Tag = "sekundarno";
            this.lblInfo.Text = "(info)";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // MojeVadbeUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlKartica);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.pnlOrodja);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "MojeVadbeUC";
            this.Size = new System.Drawing.Size(1100, 640);
            this.pnlOrodja.ResumeLayout(false);
            this.pnlOrodja.PerformLayout();
            this.flpGumbi.ResumeLayout(false);
            this.pnlKartica.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlOrodja;
        private GymManager.Kontrole.ZeleniGumb btnPrejsnji;
        private GymManager.Kontrole.ZeleniGumb btnNaslednji;
        private GymManager.Kontrole.ZeleniGumb btnTaTeden;
        private System.Windows.Forms.Label lblTeden;
        private System.Windows.Forms.FlowLayoutPanel flpGumbi;
        private GymManager.Kontrole.ZeleniGumb btnPrijava;
        private GymManager.Kontrole.ZeleniGumb btnOdjava;
        private GymManager.Kontrole.ZaobljenPanel pnlKartica;
        private GymManager.Kontrole.UrnikKontrola urnik;
        private System.Windows.Forms.Label lblInfo;
    }
}
