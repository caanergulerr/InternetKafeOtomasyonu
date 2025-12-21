namespace İnternetKafeOtomasyonu.Forms
{
    partial class GameListForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraGrid.GridControl gridControlGames;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewGames;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraGrid.Columns.GridColumn colCategory;
        private DevExpress.XtraEditors.SimpleButton btnSave;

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
            this.gridControlGames = new DevExpress.XtraGrid.GridControl();
            this.gridViewGames = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategory = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.gridControlGames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewGames)).BeginInit();
            this.SuspendLayout();

            // 
            // gridControlGames
            // 
            this.gridControlGames.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridControlGames.Location = new System.Drawing.Point(0, 0);
            this.gridControlGames.MainView = this.gridViewGames;
            this.gridControlGames.Name = "gridControlGames";
            this.gridControlGames.Size = new System.Drawing.Size(600, 350);
            this.gridControlGames.TabIndex = 0;
            this.gridControlGames.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewGames});
            // Enable embedded navigator for deleting
            this.gridControlGames.UseEmbeddedNavigator = true;
            this.gridControlGames.EmbeddedNavigator.Buttons.Remove.Visible = true;

            // 
            // gridViewGames
            // 
            this.gridViewGames.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colName,
            this.colCategory});
            this.gridViewGames.GridControl = this.gridControlGames;
            this.gridViewGames.Name = "gridViewGames";
            this.gridViewGames.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gridViewGames.OptionsView.ShowGroupPanel = false;

            // 
            // colName
            // 
            this.colName.Caption = "Oyun Adı";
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
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(400, 360); // Moved Left
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 40); // Increased Width
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "DEĞİŞİKLİKLERİ KAYDET";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // GameListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 410);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.gridControlGames);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Oyun Kütüphanesi Yöneticisi";

            ((System.ComponentModel.ISupportInitialize)(this.gridControlGames)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewGames)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
