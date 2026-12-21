using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Preview;
using İnternetKafeOtomasyonu.Services;

namespace İnternetKafeOtomasyonu.Forms
{
    /// <summary>Creates the manager report for a date range, previews it and saves it as PDF.</summary>
    public class ManagerReportForm : XtraForm
    {
        private readonly DateEdit _from = new() { Width = 120, EditValue = DateTime.Today.AddDays(-29) };
        private readonly DateEdit _to = new() { Width = 120, EditValue = DateTime.Today };
        private readonly SimpleButton _create = new() { Text = "Raporu oluştur", Width = 130, Height = 28 };
        private readonly SimpleButton _pdf = new() { Text = "PDF olarak kaydet", Width = 140, Height = 28, Enabled = false };
        private readonly LabelControl _status = new() { Margin = new Padding(12, 10, 3, 3) };
        private readonly DocumentViewer _viewer = new() { Dock = DockStyle.Fill };
        private ManagerReport? _report;

        public ManagerReportForm()
        {
            Text = "Yönetici Raporu";
            ClientSize = new Size(960, 820);
            StartPosition = FormStartPosition.CenterParent;

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
            LabelControl Label(string text) => new() { Text = text, Margin = new Padding(6, 10, 3, 3) };
            foreach (var edit in new[] { _from, _to }) edit.Margin = new Padding(3, 6, 6, 3);
            bar.Controls.AddRange(new Control[] { Label("Başlangıç"), _from, Label("Bitiş"), _to, _create, _pdf, _status });
            Controls.Add(_viewer);
            Controls.Add(bar);

            _create.Click += async (_, _) => await CreateReportAsync();
            _pdf.Click += (_, _) => SavePdf();
            FormClosed += (_, _) => _report?.Dispose();
        }

        private async Task CreateReportAsync()
        {
            DateTime from = _from.DateTime.Date, to = _to.DateTime.Date;
            if (from > to)
            {
                XtraMessageBox.Show(this, "Başlangıç tarihi bitişten sonra olamaz.", "Tarih aralığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _create.Enabled = _pdf.Enabled = false;
            _status.Text = "Rapor hazırlanıyor…";
            try
            {
                var data = await Task.Run(() => ManagerReportData.Load(from, to.AddDays(1)));
                var problem = await AiChatService.CheckAsync();
                using var client = problem == null ? AiChatService.CreateBaseClient() : null;
                var comment = await new ManagerReportWriter(client).WriteAsync(data);
                if (IsDisposed) return;

                var old = _report;
                _report = new ManagerReport(data, comment);
                _viewer.DocumentSource = _report;
                _report.CreateDocument();
                old?.Dispose();
                _pdf.Enabled = true;
                _status.Text = comment.Idea != null || data.QuietTime == null ? "" : problem ?? "Uygun bir yapay zeka fikri üretilemedi.";
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _status.Text = "";
                XtraMessageBox.Show(this, $"Rapor oluşturulamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) _create.Enabled = true;
            }
        }

        private void SavePdf()
        {
            using var dialog = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = $"Yonetici-Raporu-{_report!.DateRange}.pdf" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                _report.ExportToPdf(dialog.FileName);
                _status.Text = "PDF kaydedildi.";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"PDF kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
