namespace İnternetKafeOtomasyonu.Forms
{
    partial class ComputerListForm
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
            this.panelActions = new DevExpress.XtraEditors.PanelControl();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.gridComputers = new DevExpress.XtraGrid.GridControl();
            this.gridViewComputers = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIp = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStatus = new DevExpress.XtraGrid.Columns.GridColumn();

            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).BeginInit();
            this.panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridComputers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewComputers)).BeginInit();
            this.SuspendLayout();

            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnEkle);
            this.panelActions.Controls.Add(this.btnDuzenle);
            this.panelActions.Controls.Add(this.btnSil);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelActions.Location = new System.Drawing.Point(0, 0);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(800, 50);
            this.panelActions.TabIndex = 0;

            // Buttons
            this.btnEkle.Location = new System.Drawing.Point(12, 12);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(90, 26);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Yeni Masa Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnDuzenle.Location = new System.Drawing.Point(108, 12);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(90, 26);
            this.btnDuzenle.TabIndex = 1;
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);

            this.btnSil.Location = new System.Drawing.Point(204, 12);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(90, 26);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // 
            // gridComputers
            // 
            this.gridComputers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridComputers.MainView = this.gridViewComputers;
            this.gridComputers.Name = "gridComputers";
            this.gridComputers.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewComputers});
            this.gridComputers.TabIndex = 1;

            // Grid View
            this.gridViewComputers.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colId,
            this.colName,
            this.colIp,
            this.colStatus});
            this.gridViewComputers.GridControl = this.gridComputers;
            this.gridViewComputers.Name = "gridViewComputers";
            this.gridViewComputers.OptionsBehavior.Editable = false;
            this.gridViewComputers.OptionsView.ShowGroupPanel = false;

            // Columns
            this.colId.Caption = "ID";
            this.colId.FieldName = "Id";
            this.colId.Name = "colId";
            this.colId.Visible = true;
            this.colId.VisibleIndex = 0;
            this.colId.Width = 50;

            this.colName.Caption = "Masa Adı";
            this.colName.FieldName = "Name";
            this.colName.Name = "colName";
            this.colName.Visible = true;
            this.colName.VisibleIndex = 1;

            this.colIp.Caption = "IP Adresi";
            this.colIp.FieldName = "IpAddress";
            this.colIp.Name = "colIp";
            this.colIp.Visible = true;
            this.colIp.VisibleIndex = 2;

            this.colStatus.Caption = "Durum";
            this.colStatus.FieldName = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 3;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridComputers);
            this.Controls.Add(this.panelActions);
            this.Name = "ComputerListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Masa Yönetimi";

            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).EndInit();
            this.panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridComputers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewComputers)).EndInit();
            this.ResumeLayout(false);
        }

        private DevExpress.XtraEditors.PanelControl panelActions;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl gridComputers;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewComputers;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraGrid.Columns.GridColumn colIp;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
    }
}
