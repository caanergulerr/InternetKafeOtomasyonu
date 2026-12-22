using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace İnternetKafeOtomasyonu.Services.Maintenance
{
    /// <summary>Runs only the items staff ticked and confirmed. The model never reaches this class.</summary>
    public static class MaintenanceInstaller
    {
        public const string Argument = "--windows-guncelle";
        private const int RestartNeeded = 3010;

        public static bool Installs(MaintenanceItem item) => item.Action is ItemAction.WindowsUpdate or ItemAction.Winget;

        /// <summary>Returns one line per item telling what happened.</summary>
        public static async Task<List<string>> RunAsync(IReadOnlyList<MaintenanceItem> items, IProgress<string> progress)
        {
            var log = new List<string>();
            var windows = items.Where(i => i.Action == ItemAction.WindowsUpdate).ToList();
            if (windows.Count > 0)
            {
                progress.Report("Windows güncellemeleri kuruluyor…");
                var code = await StartAsync(new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true, Verb = "runas" }, [Argument, .. windows.Select(i => i.Target!)]);
                var outcome = code switch
                {
                    0 => "kuruldu", RestartNeeded => "kuruldu, bilgisayarı yeniden başlatın", null => "yönetici izni verilmedi, kurulmadı",
                    _ => "kurulamadı veya bir kısmı kurulamadı, yeniden denetleyin",
                };
                log.Add($"Windows Update ({windows.Count}): {outcome}.");
            }
            foreach (var item in items.Where(i => i.Action == ItemAction.Winget))
            {
                progress.Report($"{item.Name} güncelleniyor…");
                var code = await StartAsync(new ProcessStartInfo("winget") { UseShellExecute = false, CreateNoWindow = true },
                    ["upgrade", "--id", item.Target!, "--exact", "--silent", "--disable-interactivity", "--accept-package-agreements", "--accept-source-agreements"]);
                log.Add($"{item.Name}: {await Task.Run(() => Explain(code, item.Name))}");
            }
            foreach (var item in items.Where(i => !Installs(i) && i.Action != ItemAction.None))
                log.Add(Open(item) ? $"{item.Name}: sayfası açıldı, güncellemeyi oradan tamamlayın." : $"{item.Name}: açılamadı.");
            return log;
        }

        /// <summary>Says in plain words why winget could not update a program.</summary>
        public static string Explain(int? code, string program)
        {
            switch (code is { } c ? (uint)c : (uint?)null)
            {
                case 0: return "güncellendi.";
                case null: return "güncellenemedi, bu bilgisayarda winget bulunamadı.";
                case 0x8A15010A: return "güncellenemedi. Bilgisayarı yeniden başlatıp tekrar deneyin.";
                case 0x8A150109: return "bilgisayar yeniden başlatılınca güncelleme tamamlanacak.";
                case 0x8A15010C: return "kurulum iptal edildi.";
                case 0x8A150102: return "başka bir kurulum sürüyor. O bitince yeniden deneyin.";
                case 0x8A150008: return "indirilemedi. İnternet bağlantısını denetleyin.";
                case 0x8A150006 or 0x8A150101 or 0x8A150103: // the setup program gave up, usually because its files are in use
                    var users = UsedBy(program);
                    return users.Count > 0
                        ? $"güncellenemedi, dosyalarını şu programlar kullanıyor: {string.Join(", ", users)}. Bunları kapatıp yeniden deneyin."
                        : "kurulum programı yarıda bıraktı. Program açıksa kapatıp yeniden deneyin.";
                default: return $"güncellenemedi (winget kodu 0x{code:X}).";
            }
        }

        /// <summary>Names of the running programs that have files of the given program loaded.</summary>
        public static List<string> UsedBy(string program)
        {
            if (FindFolder(program) is not { } folder) return new();
            // Shared parts live next to it in ProgramData, e.g. obs-studio-hook
            var shared = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), Path.GetFileName(folder));
            var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var process in Process.GetProcesses())
                using (process)
                {
                    try
                    {
                        if (process.Modules.Cast<ProcessModule>().Any(m => m.FileName.StartsWith(folder + "\\", StringComparison.OrdinalIgnoreCase)
                                || m.FileName.StartsWith(shared, StringComparison.OrdinalIgnoreCase)))
                            names.Add(process.ProcessName);
                    }
                    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException) { } // protected or already closed
                }
            return names.ToList();
        }

        private static string? FindFolder(string program)
        {
            foreach (var (root, path) in new[] { (Registry.LocalMachine, "SOFTWARE"), (Registry.LocalMachine, @"SOFTWARE\WOW6432Node"), (Registry.CurrentUser, "SOFTWARE") })
            {
                using var list = root.OpenSubKey(path + @"\Microsoft\Windows\CurrentVersion\Uninstall");
                foreach (var name in list?.GetSubKeyNames() ?? [])
                {
                    using var key = list!.OpenSubKey(name);
                    if (key?.GetValue("DisplayName") as string != program) continue;
                    var folder = key.GetValue("InstallLocation") as string is { Length: > 0 } location ? location
                        : Path.GetDirectoryName((key.GetValue("UninstallString") as string ?? "").Trim('"').Split('"')[0]);
                    folder = folder?.Trim('"').TrimEnd('\\');
                    // A shared folder such as C:\Program Files would match every program
                    if (!string.IsNullOrEmpty(folder) && folder.Count(ch => ch == '\\') >= 2) return folder;
                }
            }
            return null;
        }

        public static bool Open(MaintenanceItem item)
        {
            var target = item.Action switch
            {
                ItemAction.NvidiaApp => @"C:\Program Files\NVIDIA Corporation\NVIDIA App\CEF\NVIDIA App.exe",
                ItemAction.Steam => "steam://open/downloads",
                ItemAction.Link when item.Target?.StartsWith("https://www.catalog.update.microsoft.com/") == true => item.Target,
                _ => null,
            };
            if (target == null) return false;
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true })?.Dispose(); return true; }
            catch (Win32Exception) { return false; }
        }

        private static async Task<int?> StartAsync(ProcessStartInfo info, IEnumerable<string> args)
        {
            foreach (var a in args) info.ArgumentList.Add(a);
            try
            {
                using var process = Process.Start(info)!;
                await process.WaitForExitAsync();
                return process.ExitCode;
            }
            catch (Win32Exception) { return null; } // permission prompt refused, or program missing
        }

        /// <summary>Runs in the elevated copy of the program. Installs exactly the given update IDs.</summary>
        public static int InstallWindowsUpdates(string[] ids)
        {
            try
            {
                var wanted = ids.Where(i => Guid.TryParse(i, out _)).ToHashSet(StringComparer.OrdinalIgnoreCase);
                dynamic New(string name) => Activator.CreateInstance(Type.GetTypeFromProgID(name, true)!)!;
                dynamic session = New("Microsoft.Update.Session");
                dynamic found = session.CreateUpdateSearcher().Search("IsInstalled=0 and IsHidden=0").Updates;
                dynamic chosen = New("Microsoft.Update.UpdateColl");
                for (var i = 0; i < found.Count; i++)
                {
                    var u = found.Item(i);
                    // Updates with their own licence text must be accepted in Windows Update itself
                    if (wanted.Contains((string)u.Identity.UpdateID) && (bool)u.EulaAccepted) chosen.Add(u);
                }
                if (chosen.Count == 0) return 1;

                dynamic downloader = session.CreateUpdateDownloader();
                downloader.Updates = chosen;
                downloader.Download();
                dynamic installer = session.CreateUpdateInstaller();
                installer.Updates = chosen;
                dynamic result = installer.Install();
                if ((int)result.ResultCode != 2 || chosen.Count != wanted.Count) return 1; // 2: all succeeded
                return (bool)result.RebootRequired ? RestartNeeded : 0;
            }
            catch (Exception) { return 1; }
        }
    }
}
