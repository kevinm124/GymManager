namespace GymManager.Obrazci
{
    partial class SpremembaGeslaObrazec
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
            this.lblStaro = new System.Windows.Forms.Label();
            this.txtStaro = new System.Windows.Forms.TextBox();
            this.lblNovo = new System.Windows.Forms.Label();
            this.txtNovo = new System.Windows.Forms.TextBox();
            this.lblPonovi = new System.Windows.Forms.Label();
            this.txtPonovi = new System.Windows.Forms.TextBox();
            this.btnPotrdi = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(130, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Sprememba gesla";
            //
            // lblStaro
            //
            this.lblStaro.AutoSize = true;
            this.lblStaro.Location = new System.Drawing.Point(30, 64);
            this.lblStaro.Name = "lblStaro";
            this.lblStaro.Size = new System.Drawing.Size(110, 19);
            this.lblStaro.TabIndex = 1;
            this.lblStaro.Text = "Trenutno geslo";
            //
            // txtStaro
            //
            this.txtStaro.Location = new System.Drawing.Point(32, 88);
            this.txtStaro.Name = "txtStaro";
            this.txtStaro.Size = new System.Drawing.Size(356, 25);
            this.txtStaro.TabIndex = 2;
            this.txtStaro.UseSystemPasswordChar = true;
            //
            // lblNovo
            //
            this.lblNovo.AutoSize = true;
            this.lblNovo.Location = new System.Drawing.Point(30, 126);
            this.lblNovo.Name = "lblNovo";
            this.lblNovo.Size = new System.Drawing.Size(170, 19);
            this.lblNovo.TabIndex = 3;
            this.lblNovo.Text = "Novo geslo (vsaj 6 znakov)";
            //
            // txtNovo
            //
            this.txtNovo.Location = new System.Drawing.Point(32, 150);
            this.txtNovo.Name = "txtNovo";
            this.txtNovo.Size = new System.Drawing.Size(356, 25);
            this.txtNovo.TabIndex = 4;
            this.txtNovo.UseSystemPasswordChar = true;
            //
            // lblPonovi
            //
            this.lblPonovi.AutoSize = true;
            this.lblPonovi.Location = new System.Drawing.Point(30, 188);
            this.lblPonovi.Name = "lblPonovi";
            this.lblPonovi.Size = new System.Drawing.Size(130, 19);
            this.lblPonovi.TabIndex = 5;
            this.lblPonovi.Text = "Ponovi novo geslo";
            //
            // txtPonovi
            //
            this.txtPonovi.Location = new System.Drawing.Point(32, 212);
            this.txtPonovi.Name = "txtPonovi";
            this.txtPonovi.Size = new System.Drawing.Size(356, 25);
            this.txtPonovi.TabIndex = 6;
            this.txtPonovi.UseSystemPasswordChar = true;
            //
            // btnPotrdi
            //
            this.btnPotrdi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPotrdi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPotrdi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPotrdi.Location = new System.Drawing.Point(32, 262);
            this.btnPotrdi.Name = "btnPotrdi";
            this.btnPotrdi.Sekundarni = false;
            this.btnPotrdi.Size = new System.Drawing.Size(172, 42);
            this.btnPotrdi.TabIndex = 7;
            this.btnPotrdi.Text = "Spremeni geslo";
            this.btnPotrdi.Click += new System.EventHandler(this.btnPotrdi_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPreklici.Location = new System.Drawing.Point(216, 262);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(172, 42);
            this.btnPreklici.TabIndex = 8;
            this.btnPreklici.Text = "Prekliči";
            //
            // SpremembaGeslaObrazec
            //
            this.AcceptButton = this.btnPotrdi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(420, 332);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblStaro);
            this.Controls.Add(this.txtStaro);
            this.Controls.Add(this.lblNovo);
            this.Controls.Add(this.txtNovo);
            this.Controls.Add(this.lblPonovi);
            this.Controls.Add(this.txtPonovi);
            this.Controls.Add(this.btnPotrdi);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SpremembaGeslaObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblStaro;
        private System.Windows.Forms.TextBox txtStaro;
        private System.Windows.Forms.Label lblNovo;
        private System.Windows.Forms.TextBox txtNovo;
        private System.Windows.Forms.Label lblPonovi;
        private System.Windows.Forms.TextBox txtPonovi;
        private GymManager.Kontrole.ZeleniGumb btnPotrdi;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
