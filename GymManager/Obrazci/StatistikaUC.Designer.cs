namespace GymManager.Obrazci
{
    partial class StatistikaUC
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlPrihodki = new GymManager.Kontrole.ZaobljenPanel();
            this.lblPrihodkiNaslov = new System.Windows.Forms.Label();
            this.chtPrihodki = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlUre = new GymManager.Kontrole.ZaobljenPanel();
            this.lblUreNaslov = new System.Windows.Forms.Label();
            this.chtUre = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlVrste = new GymManager.Kontrole.ZaobljenPanel();
            this.lblVrsteNaslov = new System.Windows.Forms.Label();
            this.chtVrste = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblVrsteNiPodatkov = new System.Windows.Forms.Label();
            this.pnlPrihodki.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtPrihodki)).BeginInit();
            this.pnlUre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtUre)).BeginInit();
            this.pnlVrste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtVrste)).BeginInit();
            this.SuspendLayout();
            //
            // pnlPrihodki
            //
            this.pnlPrihodki.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlPrihodki.Controls.Add(this.lblPrihodkiNaslov);
            this.pnlPrihodki.Controls.Add(this.chtPrihodki);
            this.pnlPrihodki.Location = new System.Drawing.Point(0, 0);
            this.pnlPrihodki.Name = "pnlPrihodki";
            this.pnlPrihodki.Polmer = 14;
            this.pnlPrihodki.Size = new System.Drawing.Size(960, 300);
            this.pnlPrihodki.TabIndex = 0;
            //
            // lblPrihodkiNaslov
            //
            this.lblPrihodkiNaslov.AutoSize = true;
            this.lblPrihodkiNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblPrihodkiNaslov.Name = "lblPrihodkiNaslov";
            this.lblPrihodkiNaslov.Size = new System.Drawing.Size(250, 19);
            this.lblPrihodkiNaslov.TabIndex = 0;
            this.lblPrihodkiNaslov.Tag = "podnaslov";
            this.lblPrihodkiNaslov.Text = "Prihodki po mesecih (zadnjih 6 mesecev)";
            //
            // chtPrihodki
            //
            this.chtPrihodki.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "Obmocje";
            this.chtPrihodki.ChartAreas.Add(chartArea1);
            this.chtPrihodki.Location = new System.Drawing.Point(16, 50);
            this.chtPrihodki.Name = "chtPrihodki";
            series1.ChartArea = "Obmocje";
            series1.IsValueShownAsLabel = true;
            series1.LabelFormat = "0 €";
            series1.Name = "Prihodki";
            series1.ToolTip = "#VALX: #VAL{0.00} €";
            this.chtPrihodki.Series.Add(series1);
            this.chtPrihodki.Size = new System.Drawing.Size(928, 234);
            this.chtPrihodki.TabIndex = 1;
            //
            // pnlUre
            //
            this.pnlUre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlUre.Controls.Add(this.lblUreNaslov);
            this.pnlUre.Controls.Add(this.chtUre);
            this.pnlUre.Location = new System.Drawing.Point(0, 316);
            this.pnlUre.Name = "pnlUre";
            this.pnlUre.Polmer = 14;
            this.pnlUre.Size = new System.Drawing.Size(472, 324);
            this.pnlUre.TabIndex = 1;
            //
            // lblUreNaslov
            //
            this.lblUreNaslov.AutoSize = true;
            this.lblUreNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblUreNaslov.Name = "lblUreNaslov";
            this.lblUreNaslov.Size = new System.Drawing.Size(260, 19);
            this.lblUreNaslov.TabIndex = 0;
            this.lblUreNaslov.Tag = "podnaslov";
            this.lblUreNaslov.Text = "Prihodi po urah (zadnjih 30 dni)";
            //
            // chtUre
            //
            this.chtUre.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea2.Name = "Obmocje";
            this.chtUre.ChartAreas.Add(chartArea2);
            this.chtUre.Location = new System.Drawing.Point(16, 50);
            this.chtUre.Name = "chtUre";
            series2.ChartArea = "Obmocje";
            series2.Name = "Ure";
            series2.ToolTip = "#VALX h: #VAL";
            this.chtUre.Series.Add(series2);
            this.chtUre.Size = new System.Drawing.Size(440, 258);
            this.chtUre.TabIndex = 1;
            //
            // pnlVrste
            //
            this.pnlVrste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(26)))), ((int)(((byte)(24)))));
            this.pnlVrste.Controls.Add(this.lblVrsteNiPodatkov);
            this.pnlVrste.Controls.Add(this.lblVrsteNaslov);
            this.pnlVrste.Controls.Add(this.chtVrste);
            this.pnlVrste.Location = new System.Drawing.Point(488, 316);
            this.pnlVrste.Name = "pnlVrste";
            this.pnlVrste.Polmer = 14;
            this.pnlVrste.Size = new System.Drawing.Size(472, 324);
            this.pnlVrste.TabIndex = 2;
            //
            // lblVrsteNaslov
            //
            this.lblVrsteNaslov.AutoSize = true;
            this.lblVrsteNaslov.Location = new System.Drawing.Point(20, 18);
            this.lblVrsteNaslov.Name = "lblVrsteNaslov";
            this.lblVrsteNaslov.Size = new System.Drawing.Size(220, 19);
            this.lblVrsteNaslov.TabIndex = 0;
            this.lblVrsteNaslov.Tag = "podnaslov";
            this.lblVrsteNaslov.Text = "Prodane članarine letos";
            //
            // chtVrste
            //
            this.chtVrste.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea3.Name = "Obmocje";
            this.chtVrste.ChartAreas.Add(chartArea3);
            legend3.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Right;
            legend3.Name = "Legenda";
            this.chtVrste.Legends.Add(legend3);
            this.chtVrste.Location = new System.Drawing.Point(16, 50);
            this.chtVrste.Name = "chtVrste";
            series3.ChartArea = "Obmocje";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series3.IsValueShownAsLabel = true;
            series3.Legend = "Legenda";
            series3.Name = "Vrste";
            series3.ToolTip = "#VALX: #VAL";
            this.chtVrste.Series.Add(series3);
            this.chtVrste.Size = new System.Drawing.Size(440, 258);
            this.chtVrste.TabIndex = 1;
            //
            // lblVrsteNiPodatkov
            //
            this.lblVrsteNiPodatkov.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVrsteNiPodatkov.Location = new System.Drawing.Point(16, 50);
            this.lblVrsteNiPodatkov.Name = "lblVrsteNiPodatkov";
            this.lblVrsteNiPodatkov.Size = new System.Drawing.Size(440, 258);
            this.lblVrsteNiPodatkov.TabIndex = 2;
            this.lblVrsteNiPodatkov.Tag = "sekundarno";
            this.lblVrsteNiPodatkov.Text = "Letos še ni prodanih članarin.";
            this.lblVrsteNiPodatkov.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblVrsteNiPodatkov.Visible = false;
            //
            // StatistikaUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(14)))));
            this.Controls.Add(this.pnlPrihodki);
            this.Controls.Add(this.pnlUre);
            this.Controls.Add(this.pnlVrste);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(236)))));
            this.Name = "StatistikaUC";
            this.Size = new System.Drawing.Size(960, 640);
            this.Resize += new System.EventHandler(this.StatistikaUC_Resize);
            this.pnlPrihodki.ResumeLayout(false);
            this.pnlPrihodki.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtPrihodki)).EndInit();
            this.pnlUre.ResumeLayout(false);
            this.pnlUre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtUre)).EndInit();
            this.pnlVrste.ResumeLayout(false);
            this.pnlVrste.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtVrste)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GymManager.Kontrole.ZaobljenPanel pnlPrihodki;
        private System.Windows.Forms.Label lblPrihodkiNaslov;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtPrihodki;
        private GymManager.Kontrole.ZaobljenPanel pnlUre;
        private System.Windows.Forms.Label lblUreNaslov;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtUre;
        private GymManager.Kontrole.ZaobljenPanel pnlVrste;
        private System.Windows.Forms.Label lblVrsteNaslov;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtVrste;
        private System.Windows.Forms.Label lblVrsteNiPodatkov;
    }
}
