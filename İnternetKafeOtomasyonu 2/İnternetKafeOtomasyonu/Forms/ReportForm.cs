using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using İnternetKafeOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class ReportForm : DevExpress.XtraEditors.XtraForm
    {
        public ReportForm()
        {
            InitializeComponent();
            LoadCharts();
        }

        private void LoadCharts()
        {
            using (var db = new AppDbContext())
            {
                // 1. Income Chart (Daily)
                var incomeData = db.Sessions
                    .Where(s => !s.IsActive && s.EndTime != null)
                    .AsEnumerable() // Client-side grouping for simple Date
                    .GroupBy(s => s.EndTime.Value.Date)
                    .Select(g => new { Date = g.Key, Total = g.Sum(s => s.TotalPrice) })
                    .OrderBy(x => x.Date)
                    .ToList();

                Series seriesIncome = new Series("Günlük Ciro", ViewType.Line);
                foreach (var item in incomeData)
                {
                    seriesIncome.Points.Add(new SeriesPoint(item.Date.ToShortDateString(), item.Total));
                }
                
                // Customize View
                LineSeriesView view = (LineSeriesView)seriesIncome.View;
                view.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True; 
                view.LineMarkerOptions.Kind = MarkerKind.Circle;
                // view.LineMarkerOptions.Size = 10;
                
                chartIncome.Series.Add(seriesIncome);

                // Add Title
                if (chartIncome.Titles.Count == 0)
                {
                    ChartTitle title = new ChartTitle();
                    title.Text = "Günlük Ciro Analizi";
                    chartIncome.Titles.Add(title);
                }

                // Axis Formatting
                XYDiagram diagram = (XYDiagram)chartIncome.Diagram;
                if (diagram != null)
                {
                    diagram.AxisY.Label.TextPattern = "{V:C2}"; // Currency format
                    diagram.AxisX.Label.Angle = -45; // Rotate labels if date
                }

                // 2. Product Sales (Best Sellers)
                var productData = db.Orders
                    .Include(o => o.Product)
                    .GroupBy(o => o.Product.Name)
                    .Select(g => new { Product = g.Key, Count = g.Sum(o => o.Quantity) })
                    .OrderByDescending(x => x.Count)
                    .Take(10) // Top 10
                    .ToList();

                Series seriesProducts = new Series("En Çok Satanlar", ViewType.Pie);
                foreach (var item in productData)
                {
                    seriesProducts.Points.Add(new SeriesPoint(item.Product, item.Count));
                }
                // Show percent in label
                seriesProducts.Label.TextPattern = "{A}: {VP:P0}";
                chartProducts.Series.Add(seriesProducts);

                // 3. Computer Usage (Most popular tables)
                var usageData = db.Sessions
                    .Include(s => s.Computer)
                    .Where(s => !s.IsActive)
                    .GroupBy(s => s.Computer.Name)
                    .Select(g => new { Computer = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                Series seriesUsage = new Series("Masa Kullanımı", ViewType.Bar);
                foreach (var item in usageData)
                {
                    seriesUsage.Points.Add(new SeriesPoint(item.Computer, item.Count));
                }
                chartUsage.Series.Add(seriesUsage);
            }
        }
    }
}
