namespace İnternetKafeOtomasyonu.Forms
{
    partial class MasaDetayForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            this.groupInfo = new DevExpress.XtraEditors.GroupControl();
            this.lblTotal = new DevExpress.XtraEditors.LabelControl();
            this.lblDuration = new DevExpress.XtraEditors.LabelControl();
            this.lblStartTime = new DevExpress.XtraEditors.LabelControl();
            this.lblComputerName = new DevExpress.XtraEditors.LabelControl();
            this.groupOrders = new DevExpress.XtraEditors.GroupControl();
            this.gridOrders = new DevExpress.XtraGrid.GridControl();
            this.gridViewOrders = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colUrun = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAdet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelOrderInput = new DevExpress.XtraEditors.PanelControl();
            this.btnAddOrder = new DevExpress.XtraEditors.SimpleButton();
            this.cmbProducts = new DevExpress.XtraEditors.LookUpEdit();
            this.btnCloseSession = new DevExpress.XtraEditors.SimpleButton();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            
            ((System.ComponentModel.ISupportInitialize)(this.groupInfo)).BeginInit();
            this.groupInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupOrders)).BeginInit();
            this.groupOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOrderInput)).BeginInit();
            this.panelOrderInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbProducts.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // groupInfo
            // 
            this.groupInfo.Controls.Add(this.lblTotal);
            this.groupInfo.Controls.Add(this.lblDuration);
            this.groupInfo.Controls.Add(this.lblStartTime);
            this.groupInfo.Controls.Add(this.lblComputerName);
            this.groupInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupInfo.Location = new System.Drawing.Point(0, 0);
            this.groupInfo.Name = "groupInfo";
            this.groupInfo.Size = new System.Drawing.Size(300, 480);
            this.groupInfo.TabIndex = 0;
            this.groupInfo.Text = "Masa Bilgileri";

            // Labels
            this.lblComputerName.Appearance.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblComputerName.Appearance.Options.UseFont = true;
            this.lblComputerName.Location = new System.Drawing.Point(20, 50);
            this.lblComputerName.Name = "lblComputerName";
            this.lblComputerName.Size = new System.Drawing.Size(107, 28);
            this.lblComputerName.TabIndex = 0;
            this.lblComputerName.Text = "Masa Adı";

            this.lblStartTime.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblStartTime.Appearance.Options.UseFont = true;
            this.lblStartTime.Location = new System.Drawing.Point(20, 100);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(120, 21);
            this.lblStartTime.TabIndex = 1;
            this.lblStartTime.Text = "Başlangıç: --:--";

            this.lblDuration.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblDuration.Appearance.Options.UseFont = true;
            this.lblDuration.Location = new System.Drawing.Point(20, 140);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(100, 21);
            this.lblDuration.TabIndex = 2;
            this.lblDuration.Text = "Süre: 0 dk";

            this.lblTotal.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Appearance.ForeColor = System.Drawing.Color.Green;
            this.lblTotal.Appearance.Options.UseFont = true;
            this.lblTotal.Appearance.Options.UseForeColor = true;
            this.lblTotal.Location = new System.Drawing.Point(20, 200);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(95, 36);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "0.00 ₺";

            // 
            // groupOrders
            // 
            this.groupOrders.Controls.Add(this.gridOrders);
            this.groupOrders.Controls.Add(this.panelOrderInput);
            this.groupOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupOrders.Location = new System.Drawing.Point(300, 0);
            this.groupOrders.Name = "groupOrders";
            this.groupOrders.Size = new System.Drawing.Size(600, 480);
            this.groupOrders.TabIndex = 1;
            this.groupOrders.Text = "Siparişler / Adisyon";

            // Grid
            this.gridOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOrders.MainView = this.gridViewOrders;
            this.gridOrders.Name = "gridOrders";
            this.gridOrders.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewOrders});
            this.gridOrders.TabIndex = 0;

            // Grid View
            this.gridViewOrders.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colUrun,
            this.colAdet,
            this.colFiyat,
            this.colToplam});
            this.gridViewOrders.GridControl = this.gridOrders;
            this.gridViewOrders.Name = "gridViewOrders";
            this.gridViewOrders.OptionsView.ShowGroupPanel = false;
            this.gridViewOrders.OptionsBehavior.Editable = false;

            // Columns
            this.colUrun.Caption = "Ürün";
            this.colUrun.FieldName = "Ürün";
            this.colUrun.Name = "colUrun";
            this.colUrun.Visible = true;
            this.colUrun.VisibleIndex = 0;

            this.colAdet.Caption = "Adet";
            this.colAdet.FieldName = "Adet";
            this.colAdet.Name = "colAdet";
            this.colAdet.Visible = true;
            this.colAdet.VisibleIndex = 1;

            this.colFiyat.Caption = "Birim Fiyat";
            this.colFiyat.FieldName = "Fiyat";
            this.colFiyat.Name = "colFiyat";
            this.colFiyat.Visible = true;
            this.colFiyat.VisibleIndex = 2;
            this.colFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colFiyat.DisplayFormat.FormatString = "c2";

            this.colToplam.Caption = "Toplam";
            this.colToplam.FieldName = "Toplam";
            this.colToplam.Name = "colToplam";
            this.colToplam.Visible = true;
            this.colToplam.VisibleIndex = 3;
            this.colToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplam.DisplayFormat.FormatString = "c2";

            // Input Panel
            this.panelOrderInput.Controls.Add(this.btnAddOrder);
            this.panelOrderInput.Controls.Add(this.cmbProducts);
            this.panelOrderInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelOrderInput.Location = new System.Drawing.Point(2, 420);
            this.panelOrderInput.Name = "panelOrderInput";
            this.panelOrderInput.Size = new System.Drawing.Size(596, 58);
            this.panelOrderInput.TabIndex = 1;

            // LookUpEdit (Products)
            this.cmbProducts.Location = new System.Drawing.Point(15, 18);
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbProducts.Properties.NullText = "Ürün Seçiniz...";
            this.cmbProducts.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "Ürün Adı"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Price", "Fiyat")});
            this.cmbProducts.Size = new System.Drawing.Size(250, 22);
            this.cmbProducts.TabIndex = 0;

            // Btn Add
            this.btnAddOrder.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddOrder.Appearance.Options.UseFont = true;
            this.btnAddOrder.Location = new System.Drawing.Point(280, 10);
            this.btnAddOrder.Name = "btnAddOrder";
            this.btnAddOrder.Size = new System.Drawing.Size(100, 36);
            this.btnAddOrder.TabIndex = 1;
            this.btnAddOrder.Text = "EKLE";
            this.btnAddOrder.Click += new System.EventHandler(this.btnAddOrder_Click);

            // Btn Close Session
            this.btnCloseSession.Appearance.BackColor = System.Drawing.Color.IndianRed;
            this.btnCloseSession.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnCloseSession.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnCloseSession.Appearance.Options.UseBackColor = true;
            this.btnCloseSession.Appearance.Options.UseFont = true;
            this.btnCloseSession.Appearance.Options.UseForeColor = true;
            this.btnCloseSession.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCloseSession.Location = new System.Drawing.Point(0, 480);
            this.btnCloseSession.Name = "btnCloseSession";
            this.btnCloseSession.Size = new System.Drawing.Size(900, 60);
            this.btnCloseSession.TabIndex = 2;
            this.btnCloseSession.Text = "HESABI KES VE KAPAT";
            this.btnCloseSession.Click += new System.EventHandler(this.btnCloseSession_Click);

            // Timer
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 1000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.groupOrders);
            this.Controls.Add(this.groupInfo);
            this.Controls.Add(this.btnCloseSession);
            this.Name = "MasaDetayForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Masa Detay";

            ((System.ComponentModel.ISupportInitialize)(this.groupInfo)).EndInit();
            this.groupInfo.ResumeLayout(false);
            this.groupInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupOrders)).EndInit();
            this.groupOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelOrderInput)).EndInit();
            this.panelOrderInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbProducts.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.GroupControl groupInfo;
        private DevExpress.XtraEditors.LabelControl lblComputerName;
        private DevExpress.XtraEditors.LabelControl lblStartTime;
        private DevExpress.XtraEditors.LabelControl lblDuration;
        private DevExpress.XtraEditors.LabelControl lblTotal;
        private DevExpress.XtraEditors.GroupControl groupOrders;
        private DevExpress.XtraGrid.GridControl gridOrders;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewOrders;
        private DevExpress.XtraEditors.PanelControl panelOrderInput;
        private DevExpress.XtraEditors.LookUpEdit cmbProducts;
        private DevExpress.XtraEditors.SimpleButton btnAddOrder;
        private DevExpress.XtraEditors.SimpleButton btnCloseSession;
        private System.Windows.Forms.Timer timerUpdate;
        private DevExpress.XtraGrid.Columns.GridColumn colUrun;
        private DevExpress.XtraGrid.Columns.GridColumn colAdet;
        private DevExpress.XtraGrid.Columns.GridColumn colFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
    }
}
