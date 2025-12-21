using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class PricingForm : DevExpress.XtraEditors.XtraForm
    {
        private AppDbContext _context;
        private AppSetting _rateSetting;

        public PricingForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadData();
        }

        private void LoadData()
        {
            // Load Rate
            _rateSetting = _context.AppSettings.FirstOrDefault(x => x.Key == "HourlyRate");
            if (_rateSetting != null && decimal.TryParse(_rateSetting.Value, out decimal rate))
            {
                numRate.Value = rate;
            }

            // Load Products
            _context.Products.Load(); // Load into local cache
            gridControlProducts.DataSource = _context.Products.Local.ToBindingList();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Save Rate
                if (_rateSetting == null)
                {
                    _rateSetting = new AppSetting { Key = "HourlyRate" };
                    _context.AppSettings.Add(_rateSetting);
                }
                _rateSetting.Value = numRate.Value.ToString();

                // Save All Changes (Rate + Products)
                _context.SaveChanges();

                XtraMessageBox.Show("Fiyatlandırma ayarları kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
