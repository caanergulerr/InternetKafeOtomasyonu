using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using İnternetKafeOtomasyonu.Data;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class InventoryForm : DevExpress.XtraEditors.XtraForm
    {
        public InventoryForm()
        {
            InitializeComponent();
            LoadData();
            
            // Handle CustomColumnDisplayText for the Unbound 'Status' column
            gridViewInventory.CustomUnboundColumnData += GridViewInventory_CustomUnboundColumnData;
            
            // Handle RowStyle for coloring critical rows
            gridViewInventory.RowStyle += GridViewInventory_RowStyle;
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                gridControlInventory.DataSource = db.Products.ToList();
            }
        }

        private void GridViewInventory_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Status" && e.IsGetData)
            {
                var row = e.Row as İnternetKafeOtomasyonu.Core.Models.Product;
                if (row != null)
                {
                    if (row.StockQuantity <= 5) e.Value = "KRİTİK";
                    else if (row.StockQuantity <= 20) e.Value = "AZALIYOR";
                    else e.Value = "NORMAL";
                }
            }
        }

        private void GridViewInventory_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                var view = sender as GridView;
                var stock = view.GetRowCellValue(e.RowHandle, "StockQuantity");
                if (stock != null && int.TryParse(stock.ToString(), out int qty))
                {
                    if (qty <= 5)
                    {
                        e.Appearance.BackColor = Color.LightCoral;
                        e.Appearance.BackColor2 = Color.White;
                        e.HighPriority = true; // Force override
                    }
                    else if (qty <= 20)
                    {
                        e.Appearance.BackColor = Color.LightYellow;
                        e.Appearance.BackColor2 = Color.White;
                        e.HighPriority = true; // Force override
                    }
                    else
                    {
                        e.Appearance.BackColor = Color.LightGreen;
                        e.Appearance.BackColor2 = Color.White;
                        e.HighPriority = true;
                    }
                }
            }
        }
    }
}
