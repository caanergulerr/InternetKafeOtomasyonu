using System.Diagnostics;
using System.IO;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace İnternetKafeOtomasyonu.Services.Maintenance
{
    /// <summary>Checks this computer. Nothing here installs anything; the only change it can make is starting Steam.</summary>
    public class MaintenanceTools
    {
        public const string NvidiaMcp = @"C:\Program Files\NVIDIA Corporation\NVIDIA App\McpServer\NvAppMcpServer.exe";
        private const string Unreachable = "Katalog şu an cevap vermiyor. Birkaç dakika sonra yeniden denetleyin.";
        private const string SteamKey = @"HKEY_CURRENT_USER\Software\Valve\Steam";

        // These two wait on Microsoft's servers for up to a minute, so they start right away while the agent does the other checks.
        private readonly Task<ToolReport> _windows = Task.Run(SearchWindowsUpdate);
        private readonly Task<ToolReport> _devices = Task.Run(CheckDevicesAsync);

        public ToolReport Hardware()
        {
            var cpu = Query("SELECT Name FROM Win32_Processor").Select(x => Text(x, "Name")).FirstOrDefault() ?? "bilinmiyor";
            var gpus = Query("SELECT Name, PNPDeviceID FROM Win32_VideoController").Where(x => IsHardware(Text(x, "PNPDeviceID"))).Select(x => Text(x, "Name")).ToList();
            var pc = Query("SELECT Manufacturer, Model FROM Win32_ComputerSystem").Select(x => $"{Text(x, "Manufacturer")} {Text(x, "Model")}").FirstOrDefault() ?? "";
            var items = Query("SELECT SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS")
                .Select(b => new MaintenanceItem("Aygıt sürücüleri", $"BIOS ({pc})", $"{Text(b, "SMBIOSBIOSVersion")} ({Date(b, "ReleaseDate"):dd.MM.yyyy})", null, ItemState.Unknown,
                    "BIOS yalnızca bilgisayar üreticisinin sitesinden denetlenmeli.")).ToList();
            return new($"Bilgisayar: {pc}. İşlemci: {cpu}. Ekran kartları: {string.Join(", ", gpus)}.", items);
        }

        public Task<ToolReport> DeviceDrivers(CancellationToken ct) => _devices.WaitAsync(ct);

        private static async Task<ToolReport> CheckDevicesAsync()
        {
            var catalog = new DriverCatalog();
            var nvidiaApp = File.Exists(NvidiaMcp);
            var devices = Query("SELECT DeviceName, DeviceClass, DriverProviderName, DriverVersion, DriverDate, HardWareID FROM Win32_PnPSignedDriver")
                .Select(d => new { Name = Text(d, "DeviceName"), Class = Text(d, "DeviceClass"), Provider = Text(d, "DriverProviderName"), Version = Text(d, "DriverVersion"), Date = Date(d, "DriverDate"), Id = Text(d, "HardWareID") })
                .Where(d => IsHardware(d.Id) && d.Provider != "" && !d.Provider.Contains("Microsoft") && System.Version.TryParse(d.Version, out _))
                // The NVIDIA App knows its own drivers better than the catalog does
                .Where(d => !(nvidiaApp && d.Provider.StartsWith("NVIDIA")))
                // Intel dates its chipset files 1968: they only give parts a name and hold no driver
                .Where(d => d.Date is not { Year: < 2000 })
                .DistinctBy(d => (d.Id, d.Version)).ToList();

            var checkedItems = new System.Collections.Concurrent.ConcurrentBag<MaintenanceItem>();
            await Parallel.ForEachAsync(devices, new ParallelOptions { MaxDegreeOfParallelism = 2 }, async (d, token) =>
            {
                var group = d.Class.Equals("DISPLAY", StringComparison.OrdinalIgnoreCase) ? "Ekran kartı" : "Aygıt sürücüleri";
                MaintenanceItem Item(ItemState state, string note, string? latest = null, string? url = null) =>
                    new(group, d.Name, d.Version, latest, state, note, url == null ? ItemAction.None : ItemAction.Link, url);
                try
                {
                    var found = await catalog.FindAsync(d.Id, token);
                    var date = found?.Date.Year >= 2000 ? $" ({found.Date:dd.MM.yyyy})" : "";
                    checkedItems.Add(found == null ? Item(ItemState.Unknown, "Microsoft kataloğunda kaydı yok, üretici sitesinden denetlenmeli.")
                        : !DriverCatalog.IsNewer(found, System.Version.Parse(d.Version), d.Date) ? Item(ItemState.Current, "Katalogda daha yeni sürüm yok.")
                        : Item(ItemState.Outdated, found.ExactModel
                            ? $"Bu modele özel yeni sürüm{date}."
                            : $"Aynı yonga için genel sürüm{date}. Önce üreticinin sitesine bakın.", found.Version.ToString(), found.PageUrl));
                }
                catch (Exception)
                {
                    checkedItems.Add(Item(ItemState.Unknown, Unreachable));
                }
            });
            catalog.Save();

            // Parts that share one driver are shown on one line
            var items = checkedItems.GroupBy(i => (i.Group, i.Installed, i.Latest, i.State, i.Note)).Select(g =>
            {
                var first = g.OrderBy(i => i.Name).First();
                return g.Count() == 1 ? first : first with { Name = $"{first.Name} ve {g.Count() - 1} aygıt daha" };
            }).ToList();

            items.AddRange(Query("SELECT Name, ConfigManagerErrorCode FROM Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0")
                .Select(p => (Name: Text(p, "Name"), Code: Convert.ToInt32(p["ConfigManagerErrorCode"])))
                .Where(p => p.Code != 45) // 45: not plugged in
                .Select(p => new MaintenanceItem("Aygıt sürücüleri", p.Name, null, null, ItemState.Problem,
                    p.Code switch { 22 => "Aygıt devre dışı bırakılmış.", 28 => "Sürücüsü yüklü değil.", _ => $"Aygıt çalışmıyor (Windows hata kodu {p.Code})." })));
            var unreachable = checkedItems.Count(i => i.Note == Unreachable);
            return Report($"{devices.Count - unreachable} aygıt denetlendi." + (unreachable > 0 ? $" {unreachable} aygıt için kataloğa ulaşılamadı." : ""), items);
        }

        public Task<ToolReport> WindowsUpdates(CancellationToken ct) => _windows.WaitAsync(ct);

        private static ToolReport SearchWindowsUpdate()
        {
            try
            {
                dynamic session = Activator.CreateInstance(Type.GetTypeFromProgID("Microsoft.Update.Session", true)!)!;
                dynamic updates = session.CreateUpdateSearcher().Search("IsInstalled=0 and IsHidden=0").Updates;
                var items = new List<MaintenanceItem>();
                for (var i = 0; i < updates.Count; i++)
                {
                    var u = updates.Item(i);
                    items.Add(new("Windows Update", (string)u.Title, null, null, ItemState.Outdated,
                        (int)u.Type == 2 ? "Windows bu sürücüyü bu bilgisayar için öneriyor." : "Windows güncellemesi.", ItemAction.WindowsUpdate, (string)u.Identity.UpdateID));
                }
                return Report("Windows Update denetlendi.", items);
            }
            catch (Exception ex)
            {
                return new("Windows Update denetlenemedi.", new() { new("Windows Update", "Windows Update", null, null, ItemState.Unknown, $"Denetlenemedi: {ex.Message}") });
            }
        }

        public ToolReport SteamStatus() =>
            new(SteamPath() == null ? "Steam bu bilgisayarda kurulu değil." : SteamRunning() ? "Steam açık." : "Steam kurulu ama kapalı.", new());

        public async Task<ToolReport> StartSteam(CancellationToken ct)
        {
            if (SteamPath() is not { } path) return new("Steam bu bilgisayarda kurulu değil.", new());
            if (SteamRunning()) return new("Steam zaten açık.", new());
            Process.Start(new ProcessStartInfo(Path.Combine(path, "steam.exe"), "-silent") { UseShellExecute = true });
            for (var i = 0; i < 30; i++)
            {
                await Task.Delay(1000, ct);
                if (!SteamSignedIn()) continue;
                await Task.Delay(5000, ct); // time to look for game updates
                return new("Steam açıldı.", new());
            }
            return new("Steam açıldı ama hesaba giriş yapılmamış.", new() { new("Steam", "Steam hesabı", null, null, ItemState.Problem, "Oyunların güncellenmesi için Steam'e giriş yapılmalı.", ItemAction.Steam) });
        }

        public ToolReport SteamGames()
        {
            if (SteamPath() is not { } path) return new("Steam bu bilgisayarda kurulu değil.", new());
            if (!SteamRunning()) return new("Steam kapalı. Önce Steam'i aç.", new());
            var libraries = Path.Combine(path, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(libraries)) return new("Steam kütüphanesi bulunamadı.", new());

            var items = Regex.Matches(File.ReadAllText(libraries), "\"path\"\\s+\"(.+?)\"")
                .Select(m => Path.Combine(m.Groups[1].Value.Replace(@"\\", @"\"), "steamapps")).Where(Directory.Exists)
                .SelectMany(d => Directory.GetFiles(d, "appmanifest_*.acf"))
                .Select(f => ReadGame(File.ReadAllText(f))).OfType<MaintenanceItem>().ToList();
            return Report($"{items.Count} Steam oyunu denetlendi.", items);
        }

        public static MaintenanceItem? ReadGame(string manifest)
        {
            string Value(string key) => Regex.Match(manifest, $"\"{key}\"\\s+\"(.*?)\"", RegexOptions.IgnoreCase).Groups[1].Value;
            if (Value("appid") == "228980") return null; // shared runtime files, not a game
            long.TryParse(Value("BytesToDownload"), out var total);
            long.TryParse(Value("BytesDownloaded"), out var done);
            int.TryParse(Value("StateFlags"), out var flags);
            var left = Math.Max(0, total - done);
            var pending = (flags & 2) != 0 || left > 0; // flag 2: update required
            return new("Steam", Value("name"), null, null, pending ? ItemState.Outdated : ItemState.Current,
                !pending ? "Bekleyen güncelleme yok." : left > 0 ? $"İndirilecek: {(left / 1073741824.0).ToString("N2", AiChatService.Tr)} GB." : "Güncelleme bekliyor.",
                pending ? ItemAction.Steam : ItemAction.None);
        }

        public async Task<ToolReport> Programs(CancellationToken ct)
        {
            try
            {
                var info = new ProcessStartInfo("winget") { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8 };
                foreach (var a in new[] { "upgrade", "--disable-interactivity", "--accept-source-agreements" }) info.ArgumentList.Add(a);
                using var process = Process.Start(info)!;
                var output = await process.StandardOutput.ReadToEndAsync(ct);
                return Report("Programlar denetlendi.", ParseWinget(output));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new("Programlar denetlenemedi.", new() { new("Programlar", "winget", null, null, ItemState.Unknown, $"Denetlenemedi: {ex.Message}") });
            }
        }

        /// <summary>winget has no machine-readable output, so columns are cut at the positions of the header words.</summary>
        public static List<MaintenanceItem> ParseWinget(string output)
        {
            var items = new List<MaintenanceItem>();
            var lines = output.Split('\n').Select(l => l.TrimEnd('\r')).Select(l => l[(l.LastIndexOf('\r') + 1)..]).ToList();
            var rule = lines.FindIndex(l => l.Length > 20 && l.All(c => c == '-'));
            if (rule < 1) return items;
            var starts = Regex.Matches(lines[rule - 1], @"\S+").Select(m => m.Index).ToList();
            if (starts.Count != 5) return items;
            foreach (var line in lines.Skip(rule + 1))
            {
                if (line.Length <= starts[4]) break; // the total line ends the table
                string Cell(int i) => line[starts[i]..(i < 4 ? starts[i + 1] : line.Length)].Trim();
                if (Cell(1).Contains('…')) continue;
                items.Add(new("Programlar", Cell(0), Cell(2), Cell(3), ItemState.Outdated, "Yeni sürümü var.", ItemAction.Winget, Cell(1)));
            }
            return items;
        }

        private static ToolReport Report(string intro, List<MaintenanceItem> items)
        {
            // A short list keeps the small local model accurate; the screen shows everything.
            string List(ItemState state, string label, Func<MaintenanceItem, string> text)
            {
                var found = items.Where(i => i.State == state).ToList();
                return found.Count == 0 ? "" : $" {label} ({found.Count}): {string.Join("; ", found.Take(12).Select(text))}{(found.Count > 12 ? " ve diğerleri" : "")}.";
            }
            var open = List(ItemState.Outdated, "Güncel olmayan", i => i.Name) + List(ItemState.Problem, "Çalışmayan", i => $"{i.Name}: {i.Note.TrimEnd('.')}");
            return new(intro + (open == "" ? " Güncel olmayan yok." : open), items);
        }

        private static string? SteamPath() =>
            Registry.GetValue(SteamKey, "SteamPath", null) is string p && File.Exists(Path.Combine(p, "steam.exe")) ? Path.GetFullPath(p) : null;

        private static bool SteamRunning()
        {
            var found = Process.GetProcessesByName("steam");
            foreach (var p in found) p.Dispose();
            return found.Length > 0;
        }

        private static bool SteamSignedIn() => SteamRunning() && Registry.GetValue(SteamKey + @"\ActiveProcess", "ActiveUser", 0) is int and not 0;

        private static bool IsHardware(string id) => Regex.IsMatch(id, @"^(PCI|USB|HDAUDIO|INTELAUDIO|ACPI|BTH)\\", RegexOptions.IgnoreCase);

        private static IEnumerable<ManagementObject> Query(string wql)
        {
            using var searcher = new ManagementObjectSearcher(wql);
            return searcher.Get().Cast<ManagementObject>().ToList();
        }

        private static string Text(ManagementObject o, string name) => o[name]?.ToString()?.Trim() ?? "";
        private static DateTime? Date(ManagementObject o, string name) => o[name] is string s ? ManagementDateTimeConverter.ToDateTime(s).ToUniversalTime() : null;
    }
}
