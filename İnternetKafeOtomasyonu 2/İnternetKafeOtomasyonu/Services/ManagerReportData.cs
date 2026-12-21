using Microsoft.EntityFrameworkCore;
using İnternetKafeOtomasyonu.Data;

namespace İnternetKafeOtomasyonu.Services
{
    /// <summary>Figures for the manager report, for sessions that ended in [From, To).</summary>
    public class ManagerReportData
    {
        public record Item(string Name, int Count, decimal Total);
        public record Day(DateTime Date, decimal Total);

        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
        public decimal Revenue { get; private set; }
        public decimal OrderRevenue { get; private set; }
        public decimal UsageRevenue => Revenue - OrderRevenue;
        public int SessionCount { get; private set; }
        public double TotalHours { get; private set; }
        public decimal AverageSession => SessionCount == 0 ? 0 : Revenue / SessionCount;
        public decimal PreviousRevenue { get; private set; }
        /// <summary>Weekday with the lowest average revenue, or the quietest part of the day for short periods.</summary>
        public string? QuietTime { get; private set; }
        public string? BusyDay { get; private set; }
        public List<Day> Days { get; private set; } = new();
        public List<Item> TopDesks { get; private set; } = new();
        public List<Item> TopProducts { get; private set; } = new();
        public List<Item> LowStock { get; private set; } = new();

        public static ManagerReportData Load(DateTime from, DateTime to)
        {
            using var db = new AppDbContext();
            var sessions = db.Sessions.AsNoTracking()
                .Include(s => s.Computer).Include(s => s.Orders).ThenInclude(o => o.Product)
                .Where(s => !s.IsActive && s.EndTime >= from && s.EndTime < to).ToList();
            var orders = sessions.SelectMany(s => s.Orders).ToList();
            var previousFrom = from - (to - from);

            var result = new ManagerReportData
            {
                From = from,
                To = to,
                Revenue = sessions.Sum(s => s.TotalPrice),
                OrderRevenue = orders.Sum(o => o.TotalPrice),
                SessionCount = sessions.Count,
                TotalHours = sessions.Sum(s => (s.EndTime!.Value - s.StartTime).TotalHours),
                PreviousRevenue = db.Sessions.Where(s => !s.IsActive && s.EndTime >= previousFrom && s.EndTime < from).Sum(s => s.TotalPrice),
                Days = sessions.GroupBy(s => s.EndTime!.Value.Date).OrderBy(g => g.Key).Select(g => new Day(g.Key, g.Sum(s => s.TotalPrice))).ToList(),
                TopDesks = sessions.GroupBy(s => s.Computer.Name).Select(g => new Item(g.Key, g.Count(), g.Sum(s => s.TotalPrice)))
                    .OrderByDescending(i => i.Total).Take(5).ToList(),
                TopProducts = orders.GroupBy(o => o.Product.Name).Select(g => new Item(g.Key, g.Sum(o => o.Quantity), g.Sum(o => o.TotalPrice)))
                    .OrderByDescending(i => i.Count).Take(5).ToList(),
                LowStock = db.Products.AsNoTracking().Where(p => p.StockQuantity <= 20).OrderBy(p => p.StockQuantity).ToList()
                    .Select(p => new Item(p.Name, p.StockQuantity, p.Price)).ToList(),
            };
            result.FindQuietAndBusyTimes(sessions);
            return result;
        }

        private void FindQuietAndBusyTimes(List<Core.Models.Session> sessions)
        {
            if (Days.Count >= 14)
            {
                var days = Days.GroupBy(d => d.Date.DayOfWeek).OrderBy(g => g.Average(d => d.Total)).Select(g => AiChatService.Tr.DateTimeFormat.GetDayName(g.Key)).ToList();
                QuietTime = days[0].ToLower(AiChatService.Tr) + " günleri";
                BusyDay = days[^1].ToLower(AiChatService.Tr);
            }
            else if (Days.Count >= 3)
            {
                int In(int from, int to) => sessions.Count(s => s.StartTime.Hour >= from && s.StartTime.Hour < to);
                QuietTime = new[] { ("öğle saatleri", In(11, 15)), ("öğleden sonra", In(15, 19)), ("akşam saatleri", In(19, 24)) }.MinBy(x => x.Item2).Item1;
            }
        }
    }
}
