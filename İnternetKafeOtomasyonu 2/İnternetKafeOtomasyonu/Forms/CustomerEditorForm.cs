using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Core.Models;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class CustomerEditorForm : DevExpress.XtraEditors.XtraForm
    {
        public Customer CustomerData { get; private set; }

        public CustomerEditorForm(Customer customer = null)
        {
            InitializeComponent();
            if (customer != null)
            {
                CustomerData = customer;
                txtName.Text = customer.Name;
                txtPhone.Text = customer.PhoneNumber;
                numBalance.Value = customer.Balance;
            }
            else
            {
                CustomerData = new Customer();
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                XtraMessageBox.Show("Ad Soyad boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CustomerData.Name = txtName.Text;
            CustomerData.PhoneNumber = txtPhone.Text;
            CustomerData.Balance = numBalance.Value;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
