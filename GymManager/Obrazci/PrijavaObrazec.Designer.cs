namespace GymManager.Obrazci
{
    partial class PrijavaObrazec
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
            this.pnlKartica = new GymManager.Kontrole.ZaobljenPanel();
            this.lblNamig = new System.Windows.Forms.Label();
            this.btnPrijava = new GymManager.Kontrole.ZeleniGumb();
            this.btnTelefon = new GymManager.Kontrole.ZeleniGumb();
            this.txtGeslo = new System.Windows.Forms.TextBox();
            this.lblGeslo = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPodnaslov = new System.Windows.Forms.Label();
            this.lblNaslov = new System.Windows.Forms.Label();
            this.pnlKartica.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKartica
            // 
            this.pnlKartica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlKartica.Controls.Add(this.lblNamig);
            this.pnlKartica.Controls.Add(this.btnPrijava);
            this.pnlKartica.Controls.Add(this.btnTelefon);
            this.pnlKartica.Controls.Add(this.txtGeslo);
            this.pnlKartica.Controls.Add(this.lblGeslo);
            this.pnlKartica.Controls.Add(this.txtEmail);
            this.pnlKartica.Controls.Add(this.lblEmail);
            this.pnlKartica.Controls.Add(this.lblPodnaslov);
            this.pnlKartica.Controls.Add(this.lblNaslov);
            this.pnlKartica.Location = new System.Drawing.Point(32, 32);
            this.pnlKartica.Name = "pnlKartica";
            this.pnlKartica.Padding = new System.Windows.Forms.Padding(16);
            this.pnlKartica.Polmer = 14;
            this.pnlKartica.Size = new System.Drawing.Size(380, 456);
            this.pnlKartica.TabIndex = 0;
            // 
            // lblNamig
            // 
            this.lblNamig.AutoSize = true;
            this.lblNamig.Location = new System.Drawing.Point(30, 410);
            this.lblNamig.Name = "lblNamig";
            this.lblNamig.Size = new System.Drawing.Size(174, 19);
            this.lblNamig.TabIndex = 7;
            this.lblNamig.Tag = "sekundarno";
            this.lblNamig.Text = "admin@gym.si / admin123";
            // 
            // btnPrijava
            // 
            this.btnPrijava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrijava.FlatAppearance.BorderSize = 0;
            this.btnPrijava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrijava.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPrijava.Location = new System.Drawing.Point(30, 290);
            this.btnPrijava.Name = "btnPrijava";
            this.btnPrijava.Sekundarni = false;
            this.btnPrijava.Size = new System.Drawing.Size(320, 44);
            this.btnPrijava.TabIndex = 6;
            this.btnPrijava.Text = "Prijava";
            this.btnPrijava.UseVisualStyleBackColor = true;
            this.btnPrijava.Click += new System.EventHandler(this.btnPrijava_Click);
            //
            // btnTelefon
            //
            this.btnTelefon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTelefon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTelefon.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnTelefon.Location = new System.Drawing.Point(30, 346);
            this.btnTelefon.Name = "btnTelefon";
            this.btnTelefon.Sekundarni = true;
            this.btnTelefon.Size = new System.Drawing.Size(320, 44);
            this.btnTelefon.TabIndex = 7;
            this.btnTelefon.Text = "Prijava s telefonom (QR)";
            this.btnTelefon.Click += new System.EventHandler(this.btnTelefon_Click);
            // 
            // txtGeslo
            // 
            this.txtGeslo.Location = new System.Drawing.Point(30, 225);
            this.txtGeslo.Name = "txtGeslo";
            this.txtGeslo.Size = new System.Drawing.Size(320, 25);
            this.txtGeslo.TabIndex = 5;
            this.txtGeslo.UseSystemPasswordChar = true;
            // 
            // lblGeslo
            // 
            this.lblGeslo.AutoSize = true;
            this.lblGeslo.Location = new System.Drawing.Point(30, 200);
            this.lblGeslo.Name = "lblGeslo";
            this.lblGeslo.Size = new System.Drawing.Size(43, 19);
            this.lblGeslo.TabIndex = 4;
            this.lblGeslo.Text = "Geslo";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(30, 155);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 25);
            this.txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 130);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(47, 19);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "E-mail";
            // 
            // lblPodnaslov
            // 
            this.lblPodnaslov.AutoSize = true;
            this.lblPodnaslov.Location = new System.Drawing.Point(30, 80);
            this.lblPodnaslov.Name = "lblPodnaslov";
            this.lblPodnaslov.Size = new System.Drawing.Size(139, 19);
            this.lblPodnaslov.TabIndex = 1;
            this.lblPodnaslov.Tag = "sekundarno";
            this.lblPodnaslov.Text = "Prijavi se v svoj račun";
            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(19, 26);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(49, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "naslov";
            this.lblNaslov.Text = "Prijava";
            // 
            // PrijavaObrazec
            // 
            this.AcceptButton = this.btnPrijava;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(444, 521);
            this.Controls.Add(this.pnlKartica);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PrijavaObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – prijava";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PrijavaObrazec_FormClosed);
            this.pnlKartica.ResumeLayout(false);
            this.pnlKartica.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Kontrole.ZaobljenPanel pnlKartica;
        private System.Windows.Forms.Label lblNaslov;
        private Kontrole.ZeleniGumb btnPrijava;
        private Kontrole.ZeleniGumb btnTelefon;
        private System.Windows.Forms.TextBox txtGeslo;
        private System.Windows.Forms.Label lblGeslo;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPodnaslov;
        private System.Windows.Forms.Label lblNamig;
    }
}
