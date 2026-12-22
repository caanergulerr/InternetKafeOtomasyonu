using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using İnternetKafeOtomasyonu.Services;
using İnternetKafeOtomasyonu.Services.Maintenance;

namespace İnternetKafeOtomasyonu.Forms
{
    /// <summary>Runs the maintenance agent on this computer, shows what is out of date and updates only what staff approve.</summary>
    public class MaintenanceForm : XtraForm
    {
        public class Row
        {
            public const string First = "Önce bunlar (ajanın önerisi)";
            private readonly bool _first;
            public Row(MaintenanceItem item, bool first) => (Item, _first) = (item, first);
            public MaintenanceItem Item { get; }
            public bool Selected { get; set; }
            public string Group => _first ? First : Item.Group;
            public string Name => Item.Name;
            public string? Installed => Item.Installed;
            public string? Latest => Item.Latest;
            public string State => Item.State switch { ItemState.Outdated => "Güncel değil", ItemState.Problem => "Sorunlu", ItemState.Unknown => "Bilinmiyor", _ => "Güncel" };
            public string Note => Item.Note;
        }

        private readonly SimpleButton _check = new() { Text = "Bilgisayarı denetle", Width = 160, Height = 32 };
        private readonly SimpleButton _update = new() { Text = "Seçilenleri güncelle", Width = 170, Height = 32, Enabled = false };
        private readonly CheckEdit _all = new() { Text = "Güncel olanları da göster", Width = 190, Margin = new Padding(12, 9, 3, 3) };
        private readonly LabelControl _status = new() { Margin = new Padding(12, 12, 3, 3) };
        private readonly LabelControl _comment = new()
        {
            Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(14, 10, 14, 12),
            Text = "Ajan bu bilgisayarın donanımını tanır, sürücülerine, Steam oyunlarına, programlarına ve Windows güncellemelerine bakar. Steam kapalıysa açar. Siz onaylamadan hiçbir şey kurulmaz.",
        };
        private readonly ListBoxControl _steps = new() { Dock = DockStyle.Left, Width = 350, SelectionMode = SelectionMode.None };
        private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
        private readonly GridView _view;
        private readonly CancellationTokenSource _closing = new();
        private readonly List<string> _stepTools = new();
        private List<Row> _rows = new();
        private bool _updating;

        public MaintenanceForm()
        {
            Text = "Bakım Ajanı";
            ClientSize = new Size(1240, 760);
            StartPosition = FormStartPosition.CenterParent;

            _view = new GridView(_grid);
            _grid.MainView = _view;
            GridColumn Column(string field, string caption, int width, bool edit = false)
            {
                var c = _view.Columns.AddVisible(field, caption);
                c.Width = width;
                c.OptionsColumn.AllowEdit = edit;
                return c;
            }
            Column(nameof(Row.Selected), "Seç", 45, edit: true).ColumnEdit = new RepositoryItemCheckEdit();
            Column(nameof(Row.Name), "Ad", 270);
            Column(nameof(Row.Installed), "Kurulu", 125);
            Column(nameof(Row.Latest), "Yeni", 125);
            Column(nameof(Row.State), "Durum", 90);
            Column(nameof(Row.Note), "Açıklama", 270);
            var group = Column(nameof(Row.Group), "Grup", 100);
            group.SortMode = ColumnSortMode.Custom;
            group.GroupIndex = 0;
            var order = new[] { Row.First, "Ekran kartı", "Steam", "Windows Update", "Aygıt sürücüleri", "Programlar" };
            int Rank(object? name) => Array.IndexOf(order, name) is var i and >= 0 ? i : order.Length;
            _view.CustomColumnSort += (_, e) => { e.Result = Rank(e.Value1).CompareTo(Rank(e.Value2)); e.Handled = true; };
            // Items that can only be read have no check box
            _view.CustomDrawCell += (_, e) =>
            {
                if (e.Column.FieldName != nameof(Row.Selected) || _view.GetRow(e.RowHandle) is not Row { Item.Action: ItemAction.None }) return;
                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                e.Handled = true;
            };
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.RowAutoHeight = true;
            _view.OptionsBehavior.AutoExpandAllGroups = true;
            _view.GroupFormat = "{1} {2}";
            _view.GroupSummary.Add(DevExpress.Data.SummaryItemType.Count, nameof(Row.Name), null, "({0})");
            var wrap = new RepositoryItemMemoEdit();
            _view.Columns[nameof(Row.Name)].ColumnEdit = _view.Columns[nameof(Row.Note)].ColumnEdit = wrap;
            _view.ShowingEditor += (_, e) => e.Cancel = _updating || _view.GetFocusedRow() is not Row { Item.Action: not ItemAction.None };
            // Ticks count at once, without leaving the cell
            _view.CellValueChanging += (_, e) =>
            {
                if (e.Column.FieldName != nameof(Row.Selected) || _view.GetRow(e.RowHandle) is not Row row) return;
                row.Selected = e.Value is true;
                ShowSelection();
            };
            _view.RowCellStyle += (_, e) =>
            {
                if (e.Column.FieldName != nameof(Row.State) || _view.GetRow(e.RowHandle) is not Row row) return;
                e.Appearance.ForeColor = row.Item.State switch
                {
                    ItemState.Outdated => Color.FromArgb(178, 84, 0), ItemState.Problem => Color.FromArgb(190, 30, 30),
                    ItemState.Unknown => Color.FromArgb(95, 95, 95), _ => Color.FromArgb(20, 115, 50),
                };
            };

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
            bar.Controls.AddRange(new Control[] { _check, _update, _all, _status });
            Controls.AddRange(new Control[] { _grid, _steps, _comment, bar });

            _check.Click += async (_, _) => await CheckAsync();
            _update.Click += async (_, _) => await UpdateAsync();
            _all.CheckedChanged += (_, _) => ShowRows();
            FormClosing += (_, e) =>
            {
                if (_updating && XtraMessageBox.Show(this, "Güncelleme sürüyor. Pencereyi kapatırsanız sonucunu göremezsiniz. Kapatılsın mı?", "Bakım Ajanı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    e.Cancel = true;
            };
            FormClosed += (_, _) => _closing.Cancel();
        }

        private async Task CheckAsync()
        {
            Busy(true);
            _steps.Items.Clear();
            _stepTools.Clear();
            _rows = new();
            ShowRows();
            _comment.Text = "Ajan çalışıyor, buldukları listeye ekleniyor. Windows Update araması iki dakikayı bulabilir.";
            try
            {
                var problem = await AiChatService.CheckAsync();
                using var client = problem == null ? AiChatService.CreateBaseClient(invokeTools: false) : null;
                var token = _closing.Token;
                var progress = new Progress<AgentStep>(ShowStep);
                var result = await Task.Run(() => MaintenanceAgent.RunAsync(client, Environment.ProcessPath!, progress, token), token);
                if (IsDisposed) return;
                ShowResult(result, problem);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _comment.Text = "Denetim tamamlanamadı.";
                XtraMessageBox.Show(this, $"Bilgisayar denetlenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) Busy(false);
            }
        }

        private void ShowStep(AgentStep step)
        {
            if (IsDisposed) return;
            var i = _stepTools.IndexOf(step.Tool);
            var text = (step.Found != null ? "✓ " : "… ") + step.Text;
            if (i < 0) { _stepTools.Add(step.Tool); _steps.Items.Add(text); }
            else _steps.Items[i] = text;
            if (step.Found is not { Count: > 0 }) return;
            _rows.AddRange(step.Found.Select(x => new Row(x, false)));
            ShowRows();
        }

        private void ShowResult(MaintenanceResult result, string? problem)
        {
            _rows = result.Items.Select(i => new Row(i, result.First.Contains(i))).ToList();
            int Count(ItemState s) => result.Items.Count(i => i.State == s);
            _comment.Text = $"Güncel olmayan: {Count(ItemState.Outdated)}   Sorunlu: {Count(ItemState.Problem)}   Denetlenemeyen: {Count(ItemState.Unknown)}"
                + (result.First.Count > 0 ? $"\nÖnce şunları güncelleyin: {string.Join(", ", result.First.Select(i => i.Name))}." : "\nGüncellenmesi gereken bir şey bulunamadı.")
                + (result.UsedAi ? "" : $"\n{problem ?? "Yapay zeka cevap vermedi."} Denetimler sabit sırayla yapıldı.");
            ShowRows();
        }

        private void ShowRows()
        {
            _grid.DataSource = _rows.Where(r => _all.Checked || r.Item.State != ItemState.Current).ToList();
            _view.ExpandAllGroups();
            ShowSelection();
        }

        private void ShowSelection()
        {
            var count = _rows.Count(r => r.Selected);
            _update.Enabled = count > 0 && _check.Enabled;
            _status.Text = count > 0 ? $"{count} seçili" : "";
        }

        private void Busy(bool busy)
        {
            _check.Enabled = !busy;
            ShowSelection();
        }

        private async Task UpdateAsync()
        {
            var items = _rows.Where(r => r.Selected).Select(r => r.Item).ToList();
            var install = items.Where(MaintenanceInstaller.Installs).ToList();
            var open = items.Except(install).ToList();
            static string List(IEnumerable<MaintenanceItem> xs) => string.Join("\n", xs.Select(i => $"  • {i.Name}"));
            var text = (install.Count > 0 ? $"Kurulacak:\n{List(install)}\n\n" : "") + (open.Count > 0 ? $"Sayfası açılacak, güncellemeyi siz tamamlayacaksınız:\n{List(open)}\n\n" : "") + "Onaylıyor musunuz?";
            if (XtraMessageBox.Show(this, text, "Güncelleme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            _updating = true;
            Busy(true);
            try
            {
                var log = await MaintenanceInstaller.RunAsync(items, new Progress<string>(s => { if (!IsDisposed) _status.Text = s; }));
                if (IsDisposed) return;
                foreach (var row in _rows) row.Selected = false;
                XtraMessageBox.Show(this, string.Join("\n", log) + "\n\nSon durumu görmek için bilgisayarı yeniden denetleyin.", "Güncelleme sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                _updating = false;
                if (!IsDisposed) { Busy(false); ShowRows(); }
            }
        }
    }
}
