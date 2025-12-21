using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class ComputerListForm : DevExpress.XtraEditors.XtraForm
    {
        private AppDbContext _context;

        public ComputerListForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadComputers();
            gridViewComputers.CustomColumnDisplayText += GridViewComputers_CustomColumnDisplayText;
        }

        private void LoadComputers()
        {
            gridComputers.DataSource = _context.Computers.ToList();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (var frm = new ComputerEditorForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _context.Computers.Add(frm.ComputerData);
                    _context.SaveChanges();
                    LoadComputers();
                }
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            var selectedRow = gridViewComputers.GetFocusedRow() as Computer;
            if (selectedRow == null) return;

            using (var frm = new ComputerEditorForm(selectedRow))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Entity is tracked if loaded from same context, typically
                    // But here we might be passing data. ComputerEditorForm handles modifying the object.
                    _context.SaveChanges();
                    LoadComputers();
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var selectedRow = gridViewComputers.GetFocusedRow() as Computer;
            if (selectedRow == null) return;

            if (XtraMessageBox.Show($"{selectedRow.Name} adlı masayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _context.Computers.Remove(selectedRow);
                _context.SaveChanges();
                LoadComputers();
            }
        }


        private void GridViewComputers_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "Status" && e.Value != null)
            {
                if (e.Value is ComputerStatus status)
                {
                    switch (status)
                    {
                        case ComputerStatus.Available:
                            e.DisplayText = "Boş";
                            break;
                        case ComputerStatus.Occupied:
                            e.DisplayText = "Dolu";
                            break;
                        default:
                            e.DisplayText = status.ToString();
                            break;
                    }
                }
            }
        }
    }
}
