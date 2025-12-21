namespace İnternetKafeOtomasyonu.Forms
{
    partial class SessionHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraGrid.GridControl gridControlSessions;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSessions;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colComputer;
        private DevExpress.XtraGrid.Columns.GridColumn colStart;
        private DevExpress.XtraGrid.Columns.GridColumn colEnd;
        private DevExpress.XtraGrid.Columns.GridColumn colTotal;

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
            this.gridControlSessions = new DevExpress.XtraGrid.GridControl();
            this.gridViewSessions = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colComputer = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStart = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEnd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotal = new DevExpress.XtraGrid.Columns.GridColumn();

            ((System.ComponentModel.ISupportInitialize)(this.gridControlSessions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSessions)).BeginInit();
            this.SuspendLayout();

            // 
            // gridControlSessions
            // 
            this.gridControlSessions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlSessions.Location = new System.Drawing.Point(0, 0);
            this.gridControlSessions.MainView = this.gridViewSessions;
            this.gridControlSessions.Name = "gridControlSessions";
            this.gridControlSessions.Size = new System.Drawing.Size(800, 450);
            this.gridControlSessions.TabIndex = 0;
            this.gridControlSessions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewSessions});

            // 
            // gridViewSessions
            // 
            this.gridViewSessions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colId,
            this.colComputer,
            this.colStart,
            this.colEnd,
            this.colTotal});
            this.gridViewSessions.GridControl = this.gridControlSessions;
            this.gridViewSessions.Name = "gridViewSessions";
            this.gridViewSessions.OptionsBehavior.Editable = false;
            this.gridViewSessions.OptionsView.ShowGroupPanel = false;
            this.gridViewSessions.DoubleClick += new System.EventHandler(this.gridViewSessions_DoubleClick);

            // 
            // colId
            // 
            this.colId.Caption = "ID";
            this.colId.FieldName = "Id";
            this.colId.Name = "colId";
            this.colId.Visible = true;
            this.colId.VisibleIndex = 0;
            this.colId.Width = 50;

            // 
            // colComputer
            // 
            this.colComputer.Caption = "Bilgisayar";
            this.colComputer.FieldName = "ComputerName"; 
            this.colComputer.Name = "colComputer";
            this.colComputer.Visible = true;
            this.colComputer.VisibleIndex = 1;

            // 
            // colStart
            // 
            this.colStart.Caption = "Başlangıç";
            this.colStart.FieldName = "StartTime";
            this.colStart.Name = "colStart";
            this.colStart.Visible = true;
            this.colStart.VisibleIndex = 2;
            this.colStart.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colStart.DisplayFormat.FormatString = "g";

            // 
            // colEnd
            // 
            this.colEnd.Caption = "Bitiş";
            this.colEnd.FieldName = "EndTime";
            this.colEnd.Name = "colEnd";
            this.colEnd.Visible = true;
            this.colEnd.VisibleIndex = 3;
            this.colEnd.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colEnd.DisplayFormat.FormatString = "g";

            // 
            // colTotal
            // 
            this.colTotal.Caption = "Toplam Tutar";
            this.colTotal.FieldName = "TotalPrice";
            this.colTotal.Name = "colTotal";
            this.colTotal.Visible = true;
            this.colTotal.VisibleIndex = 4;
            this.colTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotal.DisplayFormat.FormatString = "c2";

            // 
            // SessionHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridControlSessions);
            this.Name = "SessionHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Geçmiş Oturumlar / Kasa";
            
            ((System.ComponentModel.ISupportInitialize)(this.gridControlSessions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSessions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
