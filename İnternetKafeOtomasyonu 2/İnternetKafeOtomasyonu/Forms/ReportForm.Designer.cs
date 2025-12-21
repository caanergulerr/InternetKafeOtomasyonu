namespace İnternetKafeOtomasyonu.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabIncome;
        private DevExpress.XtraTab.XtraTabPage tabProducts;
        private DevExpress.XtraTab.XtraTabPage tabUsage;
        private DevExpress.XtraCharts.ChartControl chartIncome;
        private DevExpress.XtraCharts.ChartControl chartProducts;
        private DevExpress.XtraCharts.ChartControl chartUsage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new DevExpress.XtraTab.XtraTabControl();
            this.tabIncome = new DevExpress.XtraTab.XtraTabPage();
            this.chartIncome = new DevExpress.XtraCharts.ChartControl();
            this.tabProducts = new DevExpress.XtraTab.XtraTabPage();
            this.chartProducts = new DevExpress.XtraCharts.ChartControl();
            this.tabUsage = new DevExpress.XtraTab.XtraTabPage();
            this.chartUsage = new DevExpress.XtraCharts.ChartControl();

            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabIncome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartIncome)).BeginInit();
            this.tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartProducts)).BeginInit();
            this.tabUsage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUsage)).BeginInit();
            this.SuspendLayout();

            // 
            // tabControl
            // 
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedTabPage = this.tabIncome;
            this.tabControl.Size = new System.Drawing.Size(800, 500);
            this.tabControl.TabIndex = 0;
            this.tabControl.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabIncome,
            this.tabProducts,
            this.tabUsage});

            // 
            // tabIncome (Ciro)
            // 
            this.tabIncome.Controls.Add(this.chartIncome);
            this.tabIncome.Name = "tabIncome";
            this.tabIncome.Size = new System.Drawing.Size(798, 470);
            this.tabIncome.Text = "Gelir Analizi";

            // chartIncome
            this.chartIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartIncome.Name = "chartIncome";
            this.chartIncome.Legend.Name = "Default Legend";
            this.chartIncome.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            
            // 
            // tabProducts (Ürünler)
            // 
            this.tabProducts.Controls.Add(this.chartProducts);
            this.tabProducts.Name = "tabProducts";
            this.tabProducts.Size = new System.Drawing.Size(798, 470);
            this.tabProducts.Text = "En Çok Satanlar";

            // chartProducts
            this.chartProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartProducts.Name = "chartProducts";
            this.chartProducts.Legend.Name = "Default Legend";
            this.chartProducts.SeriesSerializable = new DevExpress.XtraCharts.Series[0];

            // 
            // tabUsage (Yoğunluk)
            // 
            this.tabUsage.Controls.Add(this.chartUsage);
            this.tabUsage.Name = "tabUsage";
            this.tabUsage.Size = new System.Drawing.Size(798, 470);
            this.tabUsage.Text = "Masa Kullanımı";

            // chartUsage
            this.chartUsage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartUsage.Name = "chartUsage";
            this.chartUsage.Legend.Name = "Default Legend";
            this.chartUsage.SeriesSerializable = new DevExpress.XtraCharts.Series[0];

            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabControl);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Raporlar ve Analizler";

            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabIncome.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartIncome)).EndInit();
            this.tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartProducts)).EndInit();
            this.tabUsage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartUsage)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
