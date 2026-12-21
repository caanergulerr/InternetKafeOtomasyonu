using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class MasaDetayForm : DevExpress.XtraEditors.XtraForm
    {
        private AppDbContext _context;
        private int _sessionId;
        private Session _session;

        public MasaDetayForm(int sessionId)
        {
            InitializeComponent();
            _sessionId = sessionId;
            InitializeData();
            LoadSession();
            LoadProducts();
            LoadOrders();
        }

        private void InitializeData()
        {
            _context = new AppDbContext();
        }

        private void LoadSession()
        {
            _session = _context.Sessions
                .Include(s => s.Computer)
                .Include(s => s.Orders)
                .FirstOrDefault(s => s.Id == _sessionId);

            if (_session != null)
            {
                lblComputerName.Text = _session.Computer.Name;
                lblStartTime.Text = $"Başlangıç: {_session.StartTime:HH:mm}";
                UpdateCalculations();
            }
        }

        private void LoadProducts()
        {
            var products = _context.Products.ToList();
            cmbProducts.Properties.DataSource = products;
            cmbProducts.Properties.DisplayMember = "Name";
            cmbProducts.Properties.ValueMember = "Id";
        }

        private void LoadOrders()
        {
            var orders = _context.Orders
                .Where(o => o.SessionId == _sessionId)
                .Include(o => o.Product)
                .Select(o => new 
                {
                    Ürün = o.Product.Name,
                    Adet = o.Quantity,
                    Fiyat = o.UnitPrice,
                    Toplam = o.TotalPrice
                })
                .ToList();

            gridOrders.DataSource = orders;
        }

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            UpdateCalculations();
        }

        private void UpdateCalculations()
        {
            if (_session == null) return;

            // Time Calculation
            // A timed session is not charged past its planned end
            var end = _session.EndTime < DateTime.Now ? _session.EndTime.Value : DateTime.Now;
            var duration = end - _session.StartTime;
            lblDuration.Text = $"Süre: {duration.Hours}sa {duration.Minutes}dk {duration.Seconds}sn";

            // Cost Calculation
            decimal computerCost = (decimal)duration.TotalMinutes * (_session.BasePrice / 60m);
            decimal ordersCost = _context.Orders.Where(o => o.SessionId == _sessionId).Sum(o => o.TotalPrice);
            decimal totalCost = computerCost + ordersCost;

            lblTotal.Text = $"{totalCost:C2}";
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            // LookUpEdit returns the actual object or ValueMember
            // Since we set ValueMember to "Id", EditValue will be the Id.
            if (cmbProducts.EditValue == null) return;

            int productId = (int)cmbProducts.EditValue;
            var selectedProduct = _context.Products.Find(productId);

            if (selectedProduct == null) return;

            _context.Entry(selectedProduct).Reload(); // Use the current stock, not the cached one
            if (selectedProduct.StockQuantity <= 0)
            {
                XtraMessageBox.Show($"{selectedProduct.Name} stokta kalmadı.", "Stok Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var order = new Order
            {
                SessionId = _sessionId,
                ProductId = selectedProduct.Id,
                Quantity = 1,
                UnitPrice = selectedProduct.Price,
                TotalPrice = selectedProduct.Price // * 1
            };

            _context.Orders.Add(order);
            selectedProduct.StockQuantity -= order.Quantity; // Saved together with the order
            _context.SaveChanges();
            LoadOrders();
            UpdateCalculations();
        }

        private void btnCloseSession_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
