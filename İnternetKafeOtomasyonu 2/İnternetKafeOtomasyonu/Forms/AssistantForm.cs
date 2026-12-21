using DevExpress.AIIntegration;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.XtraEditors;
using Ganss.Xss;
using Markdig;
using Microsoft.AspNetCore.Components;
using İnternetKafeOtomasyonu.Services;

namespace İnternetKafeOtomasyonu.Forms
{
    /// <summary>Chat window for staff questions about desks, revenue, stock and reservations.</summary>
    public class AssistantForm : XtraForm
    {
        private static bool _registered;
        private readonly LabelControl _status = new()
        {
            Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(12), Visible = false,
        };

        public AssistantForm()
        {
            Text = "Dijital Asistan";
            ClientSize = new Size(760, 760);
            StartPosition = FormStartPosition.CenterParent;

            if (!_registered)
            {
                AIExtensionsContainerDesktop.Default.RegisterChatClient(AiChatService.CreateAssistantClient());
                _registered = true;
            }

            var chat = new AIChatControl
            {
                Dock = DockStyle.Fill,
                UseStreaming = DevExpress.Utils.DefaultBoolean.False,
                ContentFormat = ResponseContentFormat.Markdown,
                ShowHeader = DevExpress.Utils.DefaultBoolean.True,
                HeaderText = "Dijital Asistan",
                EmptyStateText = "Masalar, ciro, stok ve rezervasyonlar hakkında soru sorabilirsiniz.",
                InputBoxNullText = "Sorunuzu yazın",
            };
            var sanitizer = new HtmlSanitizer();
            chat.MarkdownConvert += (_, e) => e.HtmlText = (MarkupString)sanitizer.Sanitize(Markdown.ToHtml(e.MarkdownText));
            chat.SetPromptSuggestions(new List<PromptSuggestion>
            {
                new("Boş masalar", "Şu an hangi masalar boş?", "Şu an hangi masalar boş?") { SendOnClick = true },
                new("Bugünkü ciro", "Bugün ne kadar kazandık?", "Bugünkü ciro ne kadar?") { SendOnClick = true },
                new("Stok durumu", "Azalan ürün var mı?", "Stoğu azalan ürün var mı?") { SendOnClick = true },
                new("Rezervasyonlar", "Yaklaşan rezervasyonlar", "Yaklaşan rezervasyonları listele") { SendOnClick = true },
            });

            Controls.Add(chat);
            Controls.Add(_status);
            Load += async (_, _) =>
            {
                var problem = await AiChatService.CheckAsync();
                if (problem == null || IsDisposed) return;
                _status.Text = problem;
                _status.Visible = true;
            };
        }
    }
}
