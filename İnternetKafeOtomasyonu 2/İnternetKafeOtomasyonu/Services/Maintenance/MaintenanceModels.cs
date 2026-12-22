using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace İnternetKafeOtomasyonu.Services.Maintenance
{
    public enum ItemState { Outdated, Problem, Unknown, Current }

    /// <summary>What happens when staff approve an item. Only WindowsUpdate and Winget install; the others open the right page or app.</summary>
    public enum ItemAction { None, WindowsUpdate, Winget, NvidiaApp, Steam, Link }

    public record MaintenanceItem(string Group, string Name, string? Installed, string? Latest, ItemState State,
        string Note, ItemAction Action = ItemAction.None, string? Target = null);

    /// <summary>A tool's answer: a short summary for the model and the full list for the screen.</summary>
    public record ToolReport(string Summary, List<MaintenanceItem> Items)
    {
        public static readonly JsonSerializerOptions Json = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },
        };
    }
}
