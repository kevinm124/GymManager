namespace GymManager.Obrazci
{
    partial class ZaposlenObrazec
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
            this.lblIme = new System.Windows.Forms.Label();
            this.txtIme = new System.Windows.Forms.TextBox();
            this.lblPriimek = new System.Windows.Forms.Label();
            this.txtPriimek = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblVloga = new System.Windows.Forms.Label();
            this.cmbVloga = new System.Windows.Forms.ComboBox();
            this.chkAktiven = new System.Windows.Forms.CheckBox();
            this.lblGeslo = new System.Windows.Forms.Label();
            this.txtGeslo = new System.Windows.Forms.TextBox();
            this.lblGeslo2 = new System.Windows.Forms.Label();
            this.txtGeslo2 = new System.Windows.Forms.TextBox();
            this.btnShrani = new GymManager.Kontrole.ZeleniGumb();
            this.btnPreklici = new GymManager.Kontrole.ZeleniGumb();
            this.SuspendLayout();
            //
            // lblNaslov
            //
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.Location = new System.Drawing.Point(30, 22);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(110, 19);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Tag = "podnaslov";
            this.lblNaslov.Text = "Nov zaposleni";
            //
            // lblIme
            //
            this.lblIme.AutoSize = true;
            this.lblIme.Location = new System.Drawing.Point(30, 72);
            this.lblIme.Name = "lblIme";
            this.lblIme.Size = new System.Drawing.Size(33, 19);
            this.lblIme.TabIndex = 1;
            this.lblIme.Text = "Ime";
            //
            // txtIme
            //
            this.txtIme.Location = new System.Drawing.Point(32, 94);
            this.txtIme.Name = "txtIme";
            this.txtIme.Size = new System.Drawing.Size(258, 25);
            this.txtIme.TabIndex = 2;
            //
            // lblPriimek
            //
            this.lblPriimek.AutoSize = true;
            this.lblPriimek.Location = new System.Drawing.Point(308, 72);
            this.lblPriimek.Name = "lblPriimek";
            this.lblPriimek.Size = new System.Drawing.Size(58, 19);
            this.lblPriimek.TabIndex = 3;
            this.lblPriimek.Text = "Priimek";
            //
            // txtPriimek
            //
            this.txtPriimek.Location = new System.Drawing.Point(310, 94);
            this.txtPriimek.Name = "txtPriimek";
            this.txtPriimek.Size = new System.Drawing.Size(258, 25);
            this.txtPriimek.TabIndex = 4;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(30, 138);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(47, 19);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "E-mail";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(32, 160);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(258, 25);
            this.txtEmail.TabIndex = 6;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(308, 138);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(57, 19);
            this.lblTelefon.TabIndex = 7;
            this.lblTelefon.Text = "Telefon";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(310, 160);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(258, 25);
            this.txtTelefon.TabIndex = 8;
            //
            // lblVloga
            //
            this.lblVloga.AutoSize = true;
            this.lblVloga.Location = new System.Drawing.Point(30, 204);
            this.lblVloga.Name = "lblVloga";
            this.lblVloga.Size = new System.Drawing.Size(45, 19);
            this.lblVloga.TabIndex = 9;
            this.lblVloga.Text = "Vloga";
            //
            // cmbVloga
            //
            this.cmbVloga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVloga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbVloga.Items.AddRange(new object[] {
            "Receptor",
            "Administrator"});
            this.cmbVloga.Location = new System.Drawing.Point(32, 226);
            this.cmbVloga.Name = "cmbVloga";
            this.cmbVloga.Size = new System.Drawing.Size(258, 25);
            this.cmbVloga.TabIndex = 10;
            //
            // chkAktiven
            //
            this.chkAktiven.AutoSize = true;
            this.chkAktiven.Checked = true;
            this.chkAktiven.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktiven.Location = new System.Drawing.Point(310, 228);
            this.chkAktiven.Name = "chkAktiven";
            this.chkAktiven.Size = new System.Drawing.Size(132, 23);
            this.chkAktiven.TabIndex = 11;
            this.chkAktiven.Text = "Račun je aktiven";
            //
            // lblGeslo
            //
            this.lblGeslo.AutoSize = true;
            this.lblGeslo.Location = new System.Drawing.Point(30, 270);
            this.lblGeslo.Name = "lblGeslo";
            this.lblGeslo.Size = new System.Drawing.Size(150, 19);
            this.lblGeslo.TabIndex = 12;
            this.lblGeslo.Text = "Geslo (vsaj 6 znakov)";
            //
            // txtGeslo
            //
            this.txtGeslo.Location = new System.Drawing.Point(32, 292);
            this.txtGeslo.Name = "txtGeslo";
            this.txtGeslo.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo.TabIndex = 13;
            this.txtGeslo.UseSystemPasswordChar = true;
            //
            // lblGeslo2
            //
            this.lblGeslo2.AutoSize = true;
            this.lblGeslo2.Location = new System.Drawing.Point(308, 270);
            this.lblGeslo2.Name = "lblGeslo2";
            this.lblGeslo2.Size = new System.Drawing.Size(92, 19);
            this.lblGeslo2.TabIndex = 14;
            this.lblGeslo2.Text = "Ponovi geslo";
            //
            // txtGeslo2
            //
            this.txtGeslo2.Location = new System.Drawing.Point(310, 292);
            this.txtGeslo2.Name = "txtGeslo2";
            this.txtGeslo2.Size = new System.Drawing.Size(258, 25);
            this.txtGeslo2.TabIndex = 15;
            this.txtGeslo2.UseSystemPasswordChar = true;
            //
            // btnShrani
            //
            this.btnShrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShrani.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnShrani.Location = new System.Drawing.Point(32, 352);
            this.btnShrani.Name = "btnShrani";
            this.btnShrani.Sekundarni = false;
            this.btnShrani.Size = new System.Drawing.Size(258, 46);
            this.btnShrani.TabIndex = 16;
            this.btnShrani.Text = "Shrani";
            this.btnShrani.Click += new System.EventHandler(this.btnShrani_Click);
            //
            // btnPreklici
            //
            this.btnPreklici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreklici.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPreklici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreklici.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnPreklici.Location = new System.Drawing.Point(310, 352);
            this.btnPreklici.Name = "btnPreklici";
            this.btnPreklici.Sekundarni = true;
            this.btnPreklici.Size = new System.Drawing.Size(258, 46);
            this.btnPreklici.TabIndex = 17;
            this.btnPreklici.Text = "Prekliči";
            //
            // ZaposlenObrazec
            //
            this.AcceptButton = this.btnShrani;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.CancelButton = this.btnPreklici;
            this.ClientSize = new System.Drawing.Size(600, 426);
            this.Controls.Add(this.lblNaslov);
            this.Controls.Add(this.lblIme);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.lblPriimek);
            this.Controls.Add(this.txtPriimek);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblVloga);
            this.Controls.Add(this.cmbVloga);
            this.Controls.Add(this.chkAktiven);
            this.Controls.Add(this.lblGeslo);
            this.Controls.Add(this.txtGeslo);
            this.Controls.Add(this.lblGeslo2);
            this.Controls.Add(this.txtGeslo2);
            this.Controls.Add(this.btnShrani);
            this.Controls.Add(this.btnPreklici);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ZaposlenObrazec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GymManager – zaposleni";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblIme;
        private System.Windows.Forms.TextBox txtIme;
        private System.Windows.Forms.Label lblPriimek;
        private System.Windows.Forms.TextBox txtPriimek;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblVloga;
        private System.Windows.Forms.ComboBox cmbVloga;
        private System.Windows.Forms.CheckBox chkAktiven;
        private System.Windows.Forms.Label lblGeslo;
        private System.Windows.Forms.TextBox txtGeslo;
        private System.Windows.Forms.Label lblGeslo2;
        private System.Windows.Forms.TextBox txtGeslo2;
        private GymManager.Kontrole.ZeleniGumb btnShrani;
        private GymManager.Kontrole.ZeleniGumb btnPreklici;
    }
}
