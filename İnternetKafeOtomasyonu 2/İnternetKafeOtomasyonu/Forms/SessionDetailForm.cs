using System;
using System.Linq;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class SessionDetailForm : DevExpress.XtraEditors.XtraForm
    {
        private int _sessionId;

        public SessionDetailForm(int sessionId)
        {
            InitializeComponent();
            _sessionId = sessionId;
            LoadDetails();
        }

        private void LoadDetails()
        {
            using (var db = new AppDbContext())
            {
                var session = db.Sessions
                    .Include(s => s.Computer)
                    .Include(s => s.Orders)
                    .ThenInclude(o => o.Product)
                    .FirstOrDefault(s => s.Id == _sessionId);

                if (session == null) return;

                // Calculate details
                var duration = session.EndTime.HasValue ? (session.EndTime.Value - session.StartTime).TotalMinutes : 0;
                // If BasePrice was 0 (old data), assume 30.
                decimal hourlyRate = session.BasePrice > 0 ? session.BasePrice : 30;
                decimal usageCost = (decimal)(duration / 60) * hourlyRate;
                decimal orderTotal = session.Orders.Sum(o => o.TotalPrice);
                decimal total = usageCost + orderTotal;

                // Update UI Summary
                lblSummary.Text = $"Masa: {session.Computer?.Name}\n" +
                                  $"Süre: {Math.Round(duration, 0)} dk  |  Saatlik: {hourlyRate:C2}\n" +
                                  $"--------------------------------------\n" +
                                  $"Kullanım Tutar: {usageCost:C2}\n" +
                                  $"Sipariş Toplam: {orderTotal:C2}\n" +
                                  $"GENEL TOPLAM: {total:C2}";

                // Load Orders Grid
                var orderList = session.Orders.Select(o => new
                {
                    Ürün = o.Product?.Name,
                    Adet = o.Quantity,
                    BirimFiyat = o.Product?.Price,
                    Tutar = o.TotalPrice
                }).ToList();

                gridControlOrders.DataSource = orderList;
            }
        }
    }
}
