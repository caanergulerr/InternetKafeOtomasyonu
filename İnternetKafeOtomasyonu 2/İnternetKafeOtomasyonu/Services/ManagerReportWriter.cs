using Microsoft.Extensions.AI;

namespace İnternetKafeOtomasyonu.Services
{
    /// <summary>
    /// Writes the commentary of the manager report. The summary and advice come from rules, so they always match the figures;
    /// the language model only adds one campaign idea for the quietest time.
    /// </summary>
    public class ManagerReportWriter
    {
        public record Result(string Text, string? Idea);

        private readonly IChatClient? _client;

        public ManagerReportWriter(IChatClient? client) => _client = client;

        public async Task<Result> WriteAsync(ManagerReportData data, CancellationToken ct = default)
        {
            if (data.SessionCount == 0) return new Result("Seçilen dönemde kapanan oturum bulunmuyor.", null);
            return new Result($"{Summary(data)}\n\n{string.Join(" ", Advice(data))}", await SuggestIdeaAsync(data, ct));
        }

        private async Task<string?> SuggestIdeaAsync(ManagerReportData data, CancellationToken ct)
        {
            if (_client == null || data.QuietTime == null) return null;
            var situation = $"Kafenin en sakin zamanı {data.QuietTime}."
                + (data.TopProducts.Count > 0 ? $" En çok satan ürün {data.TopProducts[0].Name.ToLower(AiChatService.Tr)}." : "");
            try
            {
                var messages = new List<ChatMessage>
                    {
                        new(ChatRole.System,
                            """
                            Bir internet kafenin yöneticisine danışmanlık yapıyorsun. Verilen duruma uygun, kolay uygulanabilir tek bir kampanya fikri yaz.
                            Kurallar: En fazla iki kısa cümle. Doğru ve sade Türkçe. Kampanya o zamanın tamamında geçerli olsun; saat, rakam, yüzde, fiyat ve tarih yazma. Giriş cümlesi, başlık, liste yazma. Fiyat artışı önerme.
                            Örnek durum: Kafenin en sakin zamanı cumartesi sabahları.
                            Örnek cevap: Cumartesi sabahları erken gelen gruplara ikinci içeceği ücretsiz verebilirsiniz. Duyuruyu kafenin web sitesinde yapmanız yeterli olur.
                            """),
                        new(ChatRole.User, situation),
                    };
                for (int attempt = 0; attempt < 4; attempt++)
                {
                    var response = await _client.GetResponseAsync(messages, new ChatOptions { Temperature = 0.4f, MaxOutputTokens = 160 }, ct);

                    var idea = response.Text.Trim();
                    if (IsUsableIdea(idea)) return idea;
                    messages.Add(new ChatMessage(ChatRole.Assistant, idea));
                    messages.Add(new ChatMessage(ChatRole.User, "Cevapta saat veya rakam olmamalı. Saat aralığını ve bütün rakamları çıkarıp iki düz cümleyle yeniden yaz."));
                }
            }
            catch (Exception) when (!ct.IsCancellationRequested) { }
            return null;
        }

        /// <summary>The model has no pricing data, so an idea that contains a figure is invented and is rejected.</summary>
        public static bool IsUsableIdea(string idea) =>
            idea.Length is > 30 and < 400 && !idea.Any(char.IsDigit) && !idea.Contains('%') && !idea.Contains("yüzde", StringComparison.OrdinalIgnoreCase)
            && idea[^1] is ('.' or '!') && IsPlainText(idea);

        private static bool IsPlainText(string text) =>
            !text.Contains("**") && !text.Split('\n').Any(l => l.TrimStart() is ['-' or '*' or '#' or '•', ..]);

        private static string Summary(ManagerReportData d)
        {
            var summary = $"Bu dönemde {d.SessionCount} oturum kapandı ve toplam {Money(d.Revenue)} ciro elde edildi. "
                + (d.OrderRevenue > 0 ? $"Cironun {Money(d.OrderRevenue)} tutarındaki kısmı siparişlerden geldi. " : "")
                + (d.PreviousRevenue > 0 ? Compare(d) + " " : "")
                + $"En çok kazandıran masa {Money(d.TopDesks[0].Total)} ile {d.TopDesks[0].Name} oldu.";
            if (d.Days.Count > 1)
            {
                var best = d.Days.MaxBy(x => x.Total)!;
                summary += $" En yüksek ciro {Money(best.Total)} ile {Date(best.Date)} tarihinde görüldü.";
            }
            return summary;
        }

        private static string Compare(ManagerReportData d)
        {
            var change = Math.Abs((d.Revenue - d.PreviousRevenue) / d.PreviousRevenue * 100).ToString("N0", AiChatService.Tr);
            return $"Ciro, aynı uzunluktaki önceki döneme göre yüzde {change} {(d.Revenue >= d.PreviousRevenue ? "arttı" : "azaldı")}.";
        }

        private static List<string> Advice(ManagerReportData d)
        {
            var advice = new List<string>();
            if (d.LowStock.Count > 0)
                advice.Add($"{string.Join(" ve ", d.LowStock.Take(3).Select(i => i.Name))} için yeni stok siparişi verilmeli.");
            if (d.QuietTime != null) advice.Add($"En sakin zaman {d.QuietTime}; bu zamana özel bir kampanya denenebilir.");
            if (d.BusyDay != null) advice.Add($"Ortalama cirosu en yüksek gün {d.BusyDay}; bu günde personel ve stok hazırlığı artırılmalı.");
            if (d.SessionCount > 0 && d.TopProducts.Count == 0)
                advice.Add("Oturumlarda ürün satışı yok; personel müşterilere sipariş isteyip istemediklerini sorabilir.");
            if (advice.Count == 0) advice.Add("Öne çıkan bir sorun yok; mevcut düzen sürdürülebilir.");
            return advice;
        }

        public static string Money(decimal v) => v.ToString("N2", AiChatService.Tr) + " TL";
        public static string Date(DateTime d) => d.ToString("dd.MM.yyyy");
    }
}
