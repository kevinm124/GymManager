namespace GymManager.Obrazci
{
    partial class GesloObrazec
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
            this.lblOpis = new System.Windows.Forms.Label();
            this.txtGeslo = new System.Windows.Forms.TextBox();
            this.btnPotrdi = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(180, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Izhod iz kiosk načina";
            //
            // lblOpis
            //
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(30, 60);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(300, 19);
            this.lblOpis.TabIndex = 1;
            this.lblOpis.Tag = "sekundarno";
            this.lblOpis.Text = "Vpiši geslo receptorja ali administratorja.";
            //
            // txtGeslo
            //
            this.txtGeslo.Location = new System.Drawing.Point(32, 92);
            this.txtGeslo.Name = "txtGeslo";
            this.txtGeslo.Size = new System.Drawing.Size(356, 25);
            this.txtGeslo.TabIndex = 2;
            this.txtGeslo.UseSystemPasswordChar = true;
            //
            // btnPotrdi
            //
            this.btnPotrdi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPotrdi.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnPotrdi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPotrdi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPotrdi.Location = new System.Drawing.Point(32, 140);
            this.btnPotrdi.Name = "btnPotrdi";
            this.btnPotrdi.Sekundarni = false;
            this.btnPotrdi.Size = new System.Drawing.Size(172, 42);
            this.btnPotrdi.TabIndex = 3;
            this.btnPotrdi.Text = "Potrdi";
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPreklici.Location = new System.Drawing.Point(216, 140);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(172, 42);
            this.btnPreklici.TabIndex = 4;
            this.btnPreklici.Text = "Prekliči";
            //
            // GesloObrazec
            //
            this.AcceptButton = this.btnPotrdi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(420, 208);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblOpis);
            this.Controls.Add(this.txtGeslo);
            this.Controls.Add(this.btnPotrdi);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GesloObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.TextBox txtGeslo;
        private GymManager.Kontrole.ZeleniGumb btnPotrdi;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
