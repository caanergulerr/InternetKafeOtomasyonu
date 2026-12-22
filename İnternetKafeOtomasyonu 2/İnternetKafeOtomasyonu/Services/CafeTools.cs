using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;

namespace İnternetKafeOtomasyonu.Services
{
    /// <summary>Read-only queries the assistant can call. Every figure is calculated here, not by the model.</summary>
    public class CafeTools
    {
        public List<AITool> All { get; }

        public CafeTools() => All = new List<AITool>
        {
            AIFunctionFactory.Create(MasalariListele, "masalari_listele"),
            AIFunctionFactory.Create(CiroGetir, "ciro_getir"),
            AIFunctionFactory.Create(StokGetir, "stok_getir"),
            AIFunctionFactory.Create(RezervasyonlariGetir, "rezervasyonlari_getir"),
            AIFunctionFactory.Create(AcikOturumlariGetir, "acik_oturumlari_getir"),
            AIFunctionFactory.Create(EnCokKullanilanlar, "en_cok_kullanilanlar"),
        };

        [Description("Masaların durumunu, ekran kartını ve oyunlarını verir. Boş, dolu veya belirli oyunu olan masalar sorulunca kullan.")]
        public string MasalariListele(
            [Description("bos, dolu, rezerve, kapali veya hepsi")] string durum = "hepsi",
            [Description("Yalnızca bu oyunun yüklü olduğu masalar. Oyun sorulmadıysa boş bırak.")] string oyun = "")
        {
            using var db = new AppDbContext();
            var busy = db.Sessions.Where(s => s.IsActive).Select(s => s.ComputerId).ToHashSet();
            var now = DateTime.UtcNow;
            var desks = db.Computers.AsNoTracking()
                .Include(c => c.Reservations).Include(c => c.ComputerGames).ThenInclude(g => g.Game)
                .ToList()
                .Select(c =>
                {
                    var next = c.Reservations.Where(r => r.IsActive && r.EndTime > now).OrderBy(r => r.StartTime).FirstOrDefault();
                    var state = busy.Contains(c.Id) ? "dolu"
                        : c.Status is ComputerStatus.Off or ComputerStatus.Maintenance ? "kapali"
                        : next != null && next.StartTime <= now ? "rezerve" : "bos";
                    return (c.Name, State: state, c.Gpu, Games: c.ComputerGames.Select(g => g.Game.Name).ToList(), Next: next);
                })
                .ToList();

            if (!string.IsNullOrWhiteSpace(oyun) && Key(oyun) is not ("" or "hepsi"))
                desks = desks.Where(d => d.Games.Any(g => Key(g).Contains(Key(oyun)) || Key(oyun).Contains(Key(g)))).ToList();
            var wanted = Key(durum);
            if (wanted is "bos" or "dolu" or "rezerve" or "kapali") desks = desks.Where(d => d.State == wanted).ToList();

            if (desks.Count == 0) return "Bu koşula uyan masa yok.";
            return $"Toplam {desks.Count} masa{(Key(oyun ?? "") is "" or "hepsi" ? "" : $" ({oyun} yüklü)")}:\n" + string.Join("\n", desks.Select(d =>
                $"{d.Name}: {Label(d.State)}, {d.Gpu ?? "ekran kartı kayıtlı değil"}"
                + (d.Next != null ? $", rezervasyon {Local(d.Next.StartTime):dd.MM HH:mm}-{Local(d.Next.EndTime):HH:mm}" : "")
                + (desks.Count <= 5 ? $", oyunlar: {string.Join(", ", d.Games)}" : "")));
        }

        [Description("Kapanan oturumların cirosunu, oturum sayısını ve sipariş tutarını verir.")]
        public string CiroGetir([Description("bugun, dun, bu_hafta, bu_ay veya tumu")] string donem = "bugun")
        {
            var (from, to, label) = Period(donem);
            var r = ManagerReportData.Load(from, to);
            return $"{label}: ciro {Money(r.Revenue)}, kapanan oturum {r.SessionCount}, bunun sipariş tutarı {Money(r.OrderRevenue)}, toplam kullanım {r.TotalHours.ToString("N1", AiChatService.Tr)} saat.";
        }

        [Description("Ürünlerin stok miktarını ve fiyatını verir.")]
        public string StokGetir([Description("true ise yalnızca 20 ve altındaki azalan ürünler")] bool sadeceAzalanlar = false)
        {
            using var db = new AppDbContext();
            var products = db.Products.AsNoTracking().Where(p => !sadeceAzalanlar || p.StockQuantity <= 20).OrderBy(p => p.StockQuantity).ToList();
            return products.Count == 0
                ? "Stoğu 20 ve altına düşen ürün yok."
                : string.Join("\n", products.Select(p => $"{p.Name}: {p.StockQuantity} adet, fiyatı {Money(p.Price)}"));
        }

        [Description("Aktif ve yaklaşan rezervasyonları verir.")]
        public string RezervasyonlariGetir()
        {
            using var db = new AppDbContext();
            var now = DateTime.UtcNow;
            var list = db.Reservations.AsNoTracking().Include(r => r.Computer).Where(r => r.IsActive && r.EndTime > now).OrderBy(r => r.StartTime).ToList();
            return list.Count == 0
                ? "Aktif veya yaklaşan rezervasyon yok."
                : string.Join("\n", list.Select(r => $"{r.Computer.Name}: {r.CustomerName}, {Local(r.StartTime):dd.MM.yyyy HH:mm}-{Local(r.EndTime):HH:mm}"));
        }

        [Description("Açık oturumları, geçen süreyi ve o ana kadarki tutarı verir. Bir masanın hesabı, borcu, ne kadar tuttuğu veya ne zamandır açık olduğu sorulunca kullan.")]
        public string AcikOturumlariGetir()
        {
            using var db = new AppDbContext();
            var list = db.Sessions.AsNoTracking().Include(s => s.Computer).Include(s => s.Orders).Where(s => s.IsActive).ToList();
            if (list.Count == 0) return "Şu an açık oturum yok.";
            return string.Join("\n", list.Select(s =>
            {
                var minutes = (DateTime.Now - s.StartTime).TotalMinutes;
                var total = (decimal)minutes * s.BasePrice / 60 + s.Orders.Sum(o => o.TotalPrice);
                return $"{s.Computer.Name}: {s.StartTime:dd.MM HH:mm} başladı, {(int)minutes} dakikadır açık, ödenecek tutar şu an {Money(total)}"
                    + (s.EndTime is { } e ? $", planlanan bitiş {e:HH:mm}" : ", süresiz");
            }));
        }

        [Description("En çok kullanılan masaları ve en çok satan ürünleri verir.")]
        public string EnCokKullanilanlar([Description("bugun, dun, bu_hafta, bu_ay veya tumu. Dönem söylenmediyse tumu.")] string donem = "tumu")
        {
            var (from, to, label) = Period(donem);
            var r = ManagerReportData.Load(from, to);
            return $"{label}\nMasalar: {Join(r.TopDesks.OrderByDescending(d => d.Count).Select(d => $"{d.Name} ({d.Count} oturum)"))}\nÜrünler: {Join(r.TopProducts.Select(p => $"{p.Name} ({p.Count} adet)"))}";
        }

        private static string Join(IEnumerable<string> xs) => string.Join(", ", xs) is { Length: > 0 } s ? s : "kayıt yok";
        private static string Money(decimal v) => ManagerReportWriter.Money(v);
        private static DateTime Local(DateTime utc) => DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime();
        private static string Label(string s) => s switch { "bos" => "boş", "kapali" => "kapalı", _ => s };

        private static string Key(string s) => new(s.ToLower(AiChatService.Tr)
            .Replace('ş', 's').Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o').Replace('ç', 'c')
            .Where(char.IsLetterOrDigit).ToArray());

        private static (DateTime From, DateTime To, string Label) Period(string donem)
        {
            var today = DateTime.Today;
            var week = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
            return Key(donem) switch
            {
                "dun" => (today.AddDays(-1), today, "Dün"),
                "buhafta" => (week, today.AddDays(1), "Bu hafta"),
                "buay" => (new DateTime(today.Year, today.Month, 1), today.AddDays(1), "Bu ay"),
                "tumu" => (new DateTime(2000, 1, 1), today.AddDays(1), "Tüm kayıtlar"),
                _ => (today, today.AddDays(1), "Bugün"),
            };
        }
    }
}
