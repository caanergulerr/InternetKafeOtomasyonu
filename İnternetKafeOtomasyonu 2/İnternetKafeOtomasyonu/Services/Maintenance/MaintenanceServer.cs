using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace İnternetKafeOtomasyonu.Services.Maintenance
{
    /// <summary>Offers the checks over MCP (standard input/output). The program starts itself with --bakim-mcp for this.</summary>
    public static class MaintenanceServer
    {
        public const string Argument = "--bakim-mcp";

        public static async Task RunAsync()
        {
            var t = new MaintenanceTools();
            var tools = new McpServerPrimitiveCollection<McpServerTool>
            {
                Tool("donanim_tani", "İşlemciyi, ekran kartlarını ve bilgisayar modelini okur. Her zaman ilk çağrılır.", _ => Task.Run(t.Hardware)),
                Tool("aygit_suruculerini_denetle", "Ses, Wi-Fi, Bluetooth, ağ, yonga seti, Intel ve AMD ekran kartı gibi bütün aygıt sürücülerini Microsoft'un resmi kataloğuyla karşılaştırır.", t.DeviceDrivers),
                Tool("windows_guncellemelerini_denetle", "Windows Update'te bekleyen güncellemeleri ve sürücüleri listeler.", t.WindowsUpdates),
                Tool("steam_durumu", "Steam'in kurulu ve açık olup olmadığını söyler.", _ => Task.Run(t.SteamStatus)),
                Tool("steam_ac", "Steam'i açar. Yalnızca Steam kapalıysa çağır.", t.StartSteam, readOnly: false),
                Tool("steam_oyunlarini_denetle", "Yüklü Steam oyunlarından güncelleme bekleyenleri listeler. Steam açık olmalıdır.", _ => Task.Run(t.SteamGames)),
                Tool("programlari_denetle", "Chrome, Discord gibi kurulu programlardan yeni sürümü çıkanları listeler.", t.Programs),
            };
            await using var server = McpServer.Create(new StdioServerTransport("galaxy-bakim"),
                new McpServerOptions { ServerInfo = new Implementation { Name = "galaxy-bakim", Version = "1.0" }, ToolCollection = tools });
            await server.RunAsync();
        }

        /// <summary>The summary goes in the text part for the model, the full list in the structured part for the screen.</summary>
        private static McpServerTool Tool(string name, string description, Func<CancellationToken, Task<ToolReport>> check, bool readOnly = true) =>
            McpServerTool.Create(async (CancellationToken ct) =>
            {
                var report = await check(ct);
                return new CallToolResult
                {
                    Content = [new TextContentBlock { Text = report.Summary }],
                    StructuredContent = JsonSerializer.SerializeToElement(report, ToolReport.Json),
                };
            }, new McpServerToolCreateOptions { Name = name, Description = description, ReadOnly = readOnly, Destructive = false });
    }
}
