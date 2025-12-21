namespace İnternetKafeOtomasyonu.Forms
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraGrid.GridControl gridControlInventory;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewInventory;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraGrid.Columns.GridColumn colCategory;
        private DevExpress.XtraGrid.Columns.GridColumn colStock;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;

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
            this.gridControlInventory = new DevExpress.XtraGrid.GridControl();
            this.gridViewInventory = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategory = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStock = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();

            ((System.ComponentModel.ISupportInitialize)(this.gridControlInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewInventory)).BeginInit();
            this.SuspendLayout();

            // 
            // gridControlInventory
            // 
            this.gridControlInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlInventory.Location = new System.Drawing.Point(0, 0);
            this.gridControlInventory.MainView = this.gridViewInventory;
            this.gridControlInventory.Name = "gridControlInventory";
            this.gridControlInventory.Size = new System.Drawing.Size(800, 450);
            this.gridControlInventory.TabIndex = 0;
            this.gridControlInventory.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewInventory});

            // 
            // gridViewInventory
            // 
            this.gridViewInventory.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colName,
            this.colCategory,
            this.colStock,
            this.colStatus});
            this.gridViewInventory.GridControl = this.gridControlInventory;
            this.gridViewInventory.Name = "gridViewInventory";
            this.gridViewInventory.OptionsBehavior.Editable = false;
            this.gridViewInventory.OptionsView.ShowGroupPanel = false;
            // Add conditional formatting event here via code or designer
            
            // 
            // colName
            // 
            this.colName.Caption = "Ürün Adı";
            this.colName.FieldName = "Name";
            this.colName.Visible = true;
            this.colName.VisibleIndex = 0;

            // 
            // colCategory
            // 
            this.colCategory.Caption = "Kategori";
            this.colCategory.FieldName = "Category";
            this.colCategory.Visible = true;
            this.colCategory.VisibleIndex = 1;

            // 
            // colStock
            // 
            this.colStock.Caption = "Stok Miktarı";
            this.colStock.FieldName = "StockQuantity";
            this.colStock.Visible = true;
            this.colStock.VisibleIndex = 2;
            this.colStock.SortOrder = DevExpress.Data.ColumnSortOrder.Ascending; // Sort low to high

            // 
            // colStatus
            // 
            this.colStatus.Caption = "Durum";
            this.colStatus.FieldName = "Status"; 
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 3;
            // Unbound column configuration
            this.colStatus.UnboundType = DevExpress.Data.UnboundColumnType.String;

            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridControlInventory);
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stok ve Envanter Kontrolü";

            ((System.ComponentModel.ISupportInitialize)(this.gridControlInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewInventory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
