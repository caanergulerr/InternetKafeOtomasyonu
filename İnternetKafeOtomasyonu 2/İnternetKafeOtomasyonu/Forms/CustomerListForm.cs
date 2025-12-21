using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class CustomerListForm : DevExpress.XtraEditors.XtraForm
    {
        private AppDbContext _context;

        public CustomerListForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            gridCustomers.DataSource = _context.Customers.ToList();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (var frm = new CustomerEditorForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _context.Customers.Add(frm.CustomerData);
                    _context.SaveChanges();
                    LoadCustomers();
                }
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            var selectedRow = gridViewCustomers.GetFocusedRow() as Customer;
            if (selectedRow == null) return;

            using (var frm = new CustomerEditorForm(selectedRow))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _context.SaveChanges();
                    LoadCustomers();
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var selectedRow = gridViewCustomers.GetFocusedRow() as Customer;
            if (selectedRow == null) return;

            if (XtraMessageBox.Show($"{selectedRow.Name} adlı müşteriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _context.Customers.Remove(selectedRow);
                _context.SaveChanges();
                LoadCustomers();
            }
        }
    }
}
