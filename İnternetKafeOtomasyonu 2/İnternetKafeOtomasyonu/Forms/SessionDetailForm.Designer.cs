namespace İnternetKafeOtomasyonu.Forms
{
    partial class SessionDetailForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.LabelControl lblSummary;
        private DevExpress.XtraGrid.GridControl gridControlOrders;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewOrders;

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
            this.lblSummary = new DevExpress.XtraEditors.LabelControl();
            this.gridControlOrders = new DevExpress.XtraGrid.GridControl();
            this.gridViewOrders = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOrders)).BeginInit();
            this.SuspendLayout();

            // 
            // lblSummary
            // 
            this.lblSummary.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Appearance.Options.UseFont = true;
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Location = new System.Drawing.Point(10, 10);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblSummary.Size = new System.Drawing.Size(300, 30);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "Özet Bilgi...";

            // 
            // gridControlOrders
            // 
            this.gridControlOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlOrders.Location = new System.Drawing.Point(10, 40);
            this.gridControlOrders.MainView = this.gridViewOrders;
            this.gridControlOrders.Name = "gridControlOrders";
            this.gridControlOrders.Size = new System.Drawing.Size(480, 260);
            this.gridControlOrders.TabIndex = 1;
            this.gridControlOrders.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewOrders});

            // 
            // gridViewOrders
            // 
            this.gridViewOrders.GridControl = this.gridControlOrders;
            this.gridViewOrders.Name = "gridViewOrders";
            this.gridViewOrders.OptionsBehavior.Editable = false;
            this.gridViewOrders.OptionsView.ShowGroupPanel = false;

            // 
            // SessionDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 310);
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Controls.Add(this.gridControlOrders);
            this.Controls.Add(this.lblSummary);
            this.Name = "SessionDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Oturum Detayı / Fiş";
            
            ((System.ComponentModel.ISupportInitialize)(this.gridControlOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
