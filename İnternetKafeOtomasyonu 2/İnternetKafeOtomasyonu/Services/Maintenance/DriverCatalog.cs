using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace İnternetKafeOtomasyonu.Services.Maintenance
{
    public record CatalogDriver(Version Version, DateTime Date, bool ExactModel, string PageUrl);

    /// <summary>Finds the newest driver for a hardware ID in Microsoft's official update catalog.</summary>
    public class DriverCatalog
    {
        private const string Search = "https://www.catalog.update.microsoft.com/Search.aspx?q=";
        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private static readonly string CacheFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GalaxyNet", "surucu-katalogu.json");
        private readonly ConcurrentDictionary<string, Entry> _saved = Load();
        private volatile bool _limited;

        public record Entry(string? Version, DateTime Date, DateTime Checked);

        // First Windows build each catalog product name applies to
        private static readonly Dictionary<string, int> Builds = new()
        {
            ["21H2"] = 22000, ["22H2"] = 22621, ["23H2"] = 22631, ["24H2"] = 26100, ["25H2"] = 26200, ["26H1"] = 28000,
        };

        /// <summary>Tries the exact model first, then the chip in general. Returns null when the catalog has no entry.</summary>
        public async Task<CatalogDriver?> FindAsync(string hardwareId, CancellationToken ct)
        {
            var model = Regex.Replace(hardwareId, "&REV_[^&]*", "", RegexOptions.IgnoreCase);
            var chip = Regex.Replace(model, "&SUBSYS_[^&]*", "", RegexOptions.IgnoreCase);
            foreach (var id in new[] { model, chip }.Distinct())
            {
                var entry = await SearchAsync(id, ct);
                if (entry.Version != null)
                    return new(Version.Parse(entry.Version), entry.Date, id.Contains("SUBSYS", StringComparison.OrdinalIgnoreCase), Search + Uri.EscapeDataString(id));
            }
            return null;
        }

        private async Task<Entry> SearchAsync(string id, CancellationToken ct)
        {
            if (_saved.TryGetValue(id, out var known) && known.Checked > DateTime.UtcNow.AddDays(-7)) return known;
            if (_limited) throw new HttpRequestException("Katalog istek sınırı doldu.");
            var html = await Http.GetStringAsync(Search + Uri.EscapeDataString(id), ct);
            // The site limits searches per address. Asking again would only prolong that, so the rest waits for the next check.
            if (!html.Contains("_R0\"") && !html.Contains("noResultText"))
            {
                _limited = true;
                throw new HttpRequestException("Katalog istek sınırı doldu.");
            }
            var newest = Parse(html, Environment.OSVersion.Version.Build).OrderByDescending(r => r.Item2).ThenByDescending(r => r.Item1).FirstOrDefault();
            return _saved[id] = new(newest.Item1?.ToString(), newest.Item2, DateTime.UtcNow);
        }

        /// <summary>Keeps answers for a week, so repeated checks are quick and stay within the site's limit.</summary>
        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
                File.WriteAllText(CacheFile, JsonSerializer.Serialize(_saved));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static ConcurrentDictionary<string, Entry> Load()
        {
            try { return JsonSerializer.Deserialize<ConcurrentDictionary<string, Entry>>(File.ReadAllText(CacheFile)) ?? new(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return new(); }
        }

        public static List<(Version, DateTime)> Parse(string html, int build)
        {
            var result = new List<(Version, DateTime)>();
            foreach (Match row in Regex.Matches(html, "<tr id=\"[0-9a-f-]+_R\\d+\".*?</tr>", RegexOptions.Singleline))
            {
                var cells = Regex.Matches(row.Value, "<td.*?</td>", RegexOptions.Singleline)
                    .Select(c => Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(c.Value, "<[^>]+>", "")), "\\s+", " ").Trim()).ToList();
                if (cells.Count < 6 || !Applies(cells[2], build)) continue;
                var text = Regex.Match(cells[1], @"\d+(\.\d+){1,3}(?=\)?$)");
                if (Version.TryParse(text.Success ? text.Value : cells[5], out var version)
                    && DateTime.TryParse(cells[4], CultureInfo.GetCultureInfo("en-US"), out var date))
                    result.Add((version, date));
            }
            return result;
        }

        private static bool Applies(string products, int build)
        {
            if (build < 22000) return products.Contains("Windows 10");
            var versions = Regex.Matches(products, @"(?:Windows 11 Client|Windows - Client)[^,]*, version (\w+)");
            return versions.Any(v => Builds.TryGetValue(v.Groups[1].Value, out var min) && min <= build);
        }

        /// <summary>Vendors sometimes change numbering, so a driver counts as newer only when both version and date are newer.</summary>
        public static bool IsNewer(CatalogDriver found, Version installed, DateTime? installedDate) =>
            found.Version > installed && (installedDate is not { Year: > 2000 } old || found.Date.Year < 2000 || found.Date > old.AddDays(1));
    }
}
