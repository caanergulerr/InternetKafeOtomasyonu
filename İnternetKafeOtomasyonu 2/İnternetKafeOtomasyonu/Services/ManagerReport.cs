using System.Drawing;
using DevExpress.Drawing;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace İnternetKafeOtomasyonu.Services
{
    /// <summary>Manager report that can be previewed, printed and exported to PDF.</summary>
    public class ManagerReport : XtraReport
    {
        private static readonly Color Ink = Color.FromArgb(38, 32, 64), Muted = Color.FromArgb(105, 98, 130), Rule = Color.FromArgb(205, 200, 220);
        private const float W = 697; // A4 width minus margins, in hundredths of an inch
        private readonly DetailBand _detail = new() { HeightF = 0 };
        private float _y;

        public string DateRange { get; }

        public ManagerReport(ManagerReportData d, ManagerReportWriter.Result comment)
        {
            DateRange = $"{d.From:yyyy-MM-dd}-{d.To.AddDays(-1):yyyy-MM-dd}";
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
            Margins = new DXMargins(65, 65, 60, 52);
            DisplayName = "Yönetici Raporu";
            var bottom = new BottomMarginBand { HeightF = 52 };
            Bands.AddRange(new Band[] { new TopMarginBand { HeightF = 60 }, _detail, bottom });
            bottom.Controls.Add(new XRLabel { Text = $"Galaxy Net, {DateTime.Now:dd.MM.yyyy HH:mm} tarihinde oluşturuldu", BoundsF = new RectangleF(0, 8, 470, 18), Font = new DXFont("Segoe UI", 8), ForeColor = Muted });
            bottom.Controls.Add(new XRPageInfo { PageInfo = PageInfo.NumberOfTotal, TextFormatString = "Sayfa {0} / {1}", BoundsF = new RectangleF(W - 160, 8, 160, 18), Font = new DXFont("Segoe UI", 8), ForeColor = Muted, TextAlignment = TextAlignment.TopRight });

            Text("Yönetici Raporu", 22, true, Ink, 40);
            Text($"{ManagerReportWriter.Date(d.From)} – {ManagerReportWriter.Date(d.To.AddDays(-1))}", 11, false, Muted, 24);
            _y += 10;

            Table(new[] { "Toplam ciro", "Kapanan oturum", "Toplam kullanım", "Oturum ortalaması" },
                new[] { new[] { ManagerReportWriter.Money(d.Revenue), d.SessionCount.ToString(), d.TotalHours.ToString("N1", AiChatService.Tr) + " saat", ManagerReportWriter.Money(d.AverageSession) } }, 13);

            Heading("Değerlendirme");
            Text(comment.Text, 10.5f, false, Ink, 24);
            if (comment.Idea != null)
            {
                Heading("Yapay zekadan bir fikir");
                Text(comment.Idea, 10.5f, false, Ink, 24);
                Text("Bu bölümü yapay zeka yazdı; uygulamadan önce değerlendirin.", 8, false, Muted, 18);
            }

            if (d.Days.Count > 0)
            {
                Heading("Günlük ciro");
                var chart = new XRChart { BoundsF = new RectangleF(0, _y, W, 205), Borders = BorderSide.None };
                var series = new Series("Ciro", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
                foreach (var day in d.Days) series.Points.Add(new SeriesPoint(day.Date.ToString("dd.MM"), (double)day.Total));
                var view = (BarSeriesView)series.View;
                view.Color = Color.FromArgb(92, 74, 168);
                if (d.Days.Count < 5) view.BarWidth = 0.15 * d.Days.Count;
                series.LabelsVisibility = d.Days.Count <= 12 ? DevExpress.Utils.DefaultBoolean.True : DevExpress.Utils.DefaultBoolean.False;
                series.Label.TextPattern = "{V:N2}";
                chart.Series.Add(series);
                chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
                if (chart.Diagram is XYDiagram diagram) diagram.AxisY.Label.TextPattern = "{V:N0} TL";
                _detail.Controls.Add(chart);
                _y += 212;
            }

            Section("En çok kazandıran masalar", new[] { "Masa", "Oturum", "Tutar" }, d.TopDesks);
            Section("En çok satan ürünler", new[] { "Ürün", "Adet", "Tutar" }, d.TopProducts);
            Section("Stoğu azalan ürünler", new[] { "Ürün", "Kalan", "Birim fiyat" }, d.LowStock);
            _detail.HeightF = _y;
        }

        private void Section(string title, string[] headers, List<ManagerReportData.Item> items)
        {
            if (items.Count == 0) return;
            Heading(title);
            Table(headers, items.Select(i => new[] { i.Name, i.Count.ToString(), ManagerReportWriter.Money(i.Total) }));
        }

        private void Heading(string text)
        {
            _y += 12;
            Text(text, 13, true, Ink, 28);
        }

        private void Text(string text, float size, bool bold, Color color, float minHeight)
        {
            // Labels grow with their text and push the controls below; this height is only the starting size.
            _detail.Controls.Add(new XRLabel
            {
                Text = text, Multiline = true, CanGrow = true, ForeColor = color, BoundsF = new RectangleF(0, _y, W, minHeight),
                Font = new DXFont("Segoe UI", size, bold ? DXFontStyle.Bold : DXFontStyle.Regular), Padding = new PaddingInfo(0, 0, 0, 0),
            });
            _y += minHeight + 2;
        }

        private void Table(string[] headers, IEnumerable<string[]> rows, float size = 10)
        {
            var all = rows.Prepend(headers).ToList();
            float headerHeight = 22, rowHeight = size * 2.5f, height = headerHeight + rowHeight * (all.Count - 1);
            var table = new XRTable { BoundsF = new RectangleF(0, _y, W, height) };
            table.BeginInit();
            for (int r = 0; r < all.Count; r++)
            {
                bool header = r == 0;
                var row = new XRTableRow { HeightF = header ? headerHeight : rowHeight };
                for (int i = 0; i < headers.Length; i++)
                    row.Cells.Add(new XRTableCell
                    {
                        Text = all[r][i], WidthF = W / headers.Length, ForeColor = header ? Muted : Ink, Borders = BorderSide.Bottom, BorderColor = Rule,
                        Font = new DXFont("Segoe UI", header ? 9 : size, !header && size > 10 ? DXFontStyle.Bold : DXFontStyle.Regular),
                        TextAlignment = i == 0 || size > 10 ? TextAlignment.MiddleLeft : TextAlignment.MiddleRight,
                    });
                table.Rows.Add(row);
            }
            table.EndInit();
            _detail.Controls.Add(table);
            _y += height + 4;
        }
    }
}
