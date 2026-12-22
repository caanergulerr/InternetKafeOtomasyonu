using DevExpress.XtraBars.Ribbon;
using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Forms;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace İnternetKafeOtomasyonu
{
    public partial class Form1 : Form
    {
        private AppDbContext _context;
        private ContextMenuStrip _contextMenuComputer;
        private System.Windows.Forms.Timer _refreshTimer;
        private readonly DevExpress.XtraBars.Alerter.AlertControl _alerts = new() { AutoFormDelay = 15000 };
        private int _openSessionId = -1; // Session shown in the detail dialog; not auto-closed meanwhile

        public Form1()
        {
            InitializeComponent();

            AddAiButtons();

            _context = new AppDbContext();

            InitializeContextMenu();

            // Load Games for Filter
            LoadGameFilter();
            LoadComputers();

            // Auto-refresh computers every 5 seconds so web reservations reflect automatically
            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 5000;
            _refreshTimer.Tick += (s, e) =>
            {
                CloseExpiredSessions();
                string currentFilter = barEditItemGameFilter.EditValue?.ToString();
                LoadComputers(currentFilter);
            };
            _refreshTimer.Start();

            // Subscribe to DoubleClick event
            galleryControl1.DoubleClick += GalleryControl1_DoubleClick;
            // Subscribe to MouseUp for Right Click
            galleryControl1.MouseUp += GalleryControl1_MouseUp;
        }

        private void AddAiButtons()
        {
            ribbonPageGroup1.Text = "Yönetim";
            var group = new RibbonPageGroup("Yapay Zeka");
            void Add(string caption, string svg, Func<Form> create)
            {
                var item = new DevExpress.XtraBars.BarButtonItem { Caption = caption, RibbonStyle = RibbonItemStyles.Large };
                using (var stream = new System.IO.MemoryStream(Encoding.UTF8.GetBytes(svg)))
                    item.ImageOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromStream(stream);
                item.ItemAppearance.Normal.Font = barButtonItem1.ItemAppearance.Normal.Font;
                item.ItemAppearance.Normal.Options.UseFont = true;
                item.ItemClick += (s, e) =>
                {
                    using var form = create();
                    form.ShowDialog(this);
                };
                ribbonControl1.Items.Add(item);
                group.ItemLinks.Add(item);
            }
            Add("Dijital Asistan",
                "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><path fill='#5c4aa8' d='M4 4h24v18H15l-7 6v-6H4z'/><path fill='#ffffff' d='M9 10h14v2H9zM9 15h9v2H9z'/></svg>",
                () => new AssistantForm());
            Add("Yönetici Raporu",
                "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><path fill='#5c4aa8' d='M6 2h14l6 6v22H6z'/><path fill='#ffffff' d='M10 18h3v8h-3zM15 14h3v12h-3zM20 20h2v6h-2z'/></svg>",
                () => new ManagerReportForm());
            Add("Bakım Ajanı",
                "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><path fill='#5c4aa8' d='M3 4h26v18H19v4h4v2H9v-2h4v-4H3z'/><path fill='#ffffff' d='M14.500 16.500 9.500 11.500 11.500 9.500 14.500 12.500 20.500 6.500 22.500 8.500z'/></svg>",
                () => new MaintenanceForm());
            ribbonPage1.Groups.Add(group);

            var customers = new DevExpress.XtraBars.BarButtonItem { Caption = "Müşteriler", RibbonStyle = RibbonItemStyles.Large };
            using (var stream = new System.IO.MemoryStream(Encoding.UTF8.GetBytes(
                "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'><circle fill='#c0792f' cx='16' cy='10' r='6'/><path fill='#c0792f' d='M5 28c0-6 5-10 11-10s11 4 11 10z'/></svg>")))
                customers.ImageOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromStream(stream);
            customers.ItemAppearance.Normal.Font = barButtonItem1.ItemAppearance.Normal.Font;
            customers.ItemAppearance.Normal.Options.UseFont = true;
            customers.ItemClick += (s, e) =>
            {
                using var form = new CustomerListForm();
                form.ShowDialog(this);
            };
            ribbonControl1.Items.Add(customers);
            ribbonPageGroup1.ItemLinks.Insert(ribbonPageGroup1.ItemLinks.IndexOf(barButtonItem2.Links[0]) + 1, customers);
        }

        private void InitializeContextMenu()
        {
            _contextMenuComputer = new ContextMenuStrip();
            var itemShutdown = new ToolStripMenuItem("Bilgisayarı Kapat");
            itemShutdown.Click += ItemShutdown_Click;

            var itemTurnOn = new ToolStripMenuItem("Bilgisayarı Aç");
            itemTurnOn.Click += ItemTurnOn_Click;

            var itemRestart = new ToolStripMenuItem("Yeniden Başlat");
            itemRestart.Click += ItemRestart_Click;

            _contextMenuComputer.Items.Add(itemShutdown);
            _contextMenuComputer.Items.Add(itemTurnOn);
            _contextMenuComputer.Items.Add(new ToolStripSeparator());

            var itemStartRes = new ToolStripMenuItem("Rezervasyon Başlat (Müşteri Geldi)");
            itemStartRes.Click += ItemStartReservation_Click;
            _contextMenuComputer.Items.Add(itemStartRes);

            _contextMenuComputer.Items.Add(new ToolStripSeparator());
            var itemCancelRes = new ToolStripMenuItem("Rezervasyonu İptal Et");
            itemCancelRes.Click += ItemCancelReservation_Click;
            _contextMenuComputer.Items.Add(itemCancelRes);

            _contextMenuComputer.Items.Add(new ToolStripSeparator());
            _contextMenuComputer.Items.Add(itemRestart);
        }

        private int _selectedComputerIdForMenu = -1;

        private void GalleryControl1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var point = galleryControl1.PointToClient(Control.MousePosition);
                var hitInfo = galleryControl1.CalcHitInfo(point);

                if (hitInfo.InGalleryItem && hitInfo.GalleryItem != null)
                {
                    if (hitInfo.GalleryItem.Tag is int id)
                    {
                        _selectedComputerIdForMenu = id;
                        _contextMenuComputer.Show(galleryControl1, e.Location);
                    }
                }
            }
        }

        private void ItemShutdown_Click(object sender, EventArgs e)
        {
            if (_selectedComputerIdForMenu == -1) return;
            _context.ChangeTracker.Clear(); // Read current data, not cached entities
            var pc = _context.Computers.Find(_selectedComputerIdForMenu);
            if (pc != null)
            {
                // Can only shutdown if not occupied or force shutdown
                if (HasActiveSession(pc.Id))
                {
                    if (MessageBox.Show("Bu bilgisayarda açık oturum var! Yine de kapatmak istiyor musunuz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;
                }

                pc.Status = ComputerStatus.Off;
                _context.SaveChanges();
                LoadComputers();
                MessageBox.Show($"{pc.Name} kapatıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ItemTurnOn_Click(object sender, EventArgs e)
        {
            if (_selectedComputerIdForMenu == -1) return;
            _context.ChangeTracker.Clear(); // Read current data, not cached entities
            var pc = _context.Computers.Find(_selectedComputerIdForMenu);
            if (pc != null)
            {
                pc.Status = ComputerStatus.Available;
                _context.SaveChanges();
                LoadComputers();
            }
        }

        private async void ItemRestart_Click(object sender, EventArgs e)
        {
            if (_selectedComputerIdForMenu == -1) return;
            using var db = new AppDbContext(); // Own context: other actions may run during the delay
            var pc = db.Computers.Find(_selectedComputerIdForMenu);
            if (pc != null)
            {
                pc.Status = ComputerStatus.Off;
                db.SaveChanges();
                LoadComputers();

                // Simulate restart delay
                await Task.Delay(2000);

                pc.Status = ComputerStatus.Available;
                db.SaveChanges();
                LoadComputers();
            }
        }

        private void LoadGameFilter()
        {
            var games = _context.Games.Select(g => g.Name).OrderBy(n => n).ToList();
            repositoryItemComboBoxGames.Items.Clear();
            repositoryItemComboBoxGames.Items.Add("Hepsi");
            repositoryItemComboBoxGames.Items.AddRange(games);
        }

        private void LoadComputers(string gameFilter = null)
        {
            // Gallery settings
            galleryControl1.Gallery.Groups.Clear();
            galleryControl1.Gallery.ImageSize = new Size(128, 128);
            galleryControl1.Gallery.ItemImageLocation = DevExpress.Utils.Locations.Top;
            galleryControl1.Gallery.ShowItemText = true;
            galleryControl1.Gallery.ShowGroupCaption = true;
            galleryControl1.Gallery.ItemCheckMode = DevExpress.XtraBars.Ribbon.Gallery.ItemCheckMode.SingleCheck;

            var group = new GalleryItemGroup { Caption = "Bilgisayarlar", CaptionAlignment = DevExpress.XtraBars.Ribbon.GalleryItemGroupCaptionAlignment.Stretch };
            galleryControl1.Gallery.Groups.Add(group);

            // Use a separate read-only context: the refresh timer also runs while dialogs are open,
            // so it must not touch entities that are being edited through _context.
            using var db = new AppDbContext();
            var occupiedIds = db.Sessions.Where(s => s.IsActive).Select(s => s.ComputerId).ToHashSet();

            // Filter Logic
            var query = db.Computers
                .AsNoTracking()
                .Include(c => c.ComputerGames)
                .ThenInclude(cg => cg.Game)
                .Include(c => c.Reservations)
                .AsQueryable();

            if (!string.IsNullOrEmpty(gameFilter) && gameFilter != "Hepsi")
            {
                query = query.Where(c => c.ComputerGames.Any(cg => cg.Game.Name == gameFilter));
            }

            var computers = query.ToList();

            var now = DateTime.UtcNow; // Match API's UTC logic

            foreach (var computer in computers)
            {
                // Determine Status dynamically based on Collections
                // 1. Is there an active Session? -> Occupied
                // 2. Is there an active Reservation NOW? -> Reserved
                // 3. Else -> Check manual status (Off/Maintenance) or Available

                // Check for active reservation (NOW)
                var activeReservation = computer.Reservations
                    .FirstOrDefault(r => r.IsActive && now >= r.StartTime && now < r.EndTime);

                // Check for future reservation within 24 hours
                var upcomingReservation = computer.Reservations
                    .Where(r => r.IsActive && r.StartTime > now && r.StartTime < now.AddHours(24))
                    .OrderBy(r => r.StartTime)
                    .FirstOrDefault();

                if (computer.Status != ComputerStatus.Off && computer.Status != ComputerStatus.Maintenance)
                {
                    if (occupiedIds.Contains(computer.Id))
                    {
                        computer.Status = ComputerStatus.Occupied;
                    }
                    else if (activeReservation != null)
                    {
                        computer.Status = ComputerStatus.Reserved;
                    }
                    else if (upcomingReservation != null)
                    {
                        computer.Status = ComputerStatus.Reserved;
                        // Treat upcoming as the primary reservation to show
                        activeReservation = upcomingReservation;
                    }
                    else
                    {
                        computer.Status = ComputerStatus.Available;
                    }
                }

                var item = new GalleryItem();
                item.Caption = computer.Name;

                string statusText = computer.Status == ComputerStatus.Available ? "Müsait" :
                                   computer.Status == ComputerStatus.Occupied ? "Dolu" :
                                   computer.Status == ComputerStatus.Off ? "KAPALI" :
                                   computer.Status == ComputerStatus.Reserved ? "REZERVE" : "Bakımda";

                item.Description = statusText;

                // Fixed Height Description Logic (3 Lines max)
                if (activeReservation != null && computer.Status == ComputerStatus.Reserved)
                {
                    var start = DateTime.SpecifyKind(activeReservation.StartTime, DateTimeKind.Utc).ToLocalTime();
                    var end = DateTime.SpecifyKind(activeReservation.EndTime, DateTimeKind.Utc).ToLocalTime();
                    // Line 1: Status, Line 2: Name, Line 3: Time
                    item.Description = $"{statusText}\n{activeReservation.CustomerName}\n{start:HH:mm} - {end:HH:mm}";
                }
                else
                {
                    // Padding to maintain alignment
                    item.Description = $"{statusText}\n\n";
                }

                item.ImageOptions.Image = CreateStatusImage(computer.Status);
                item.Tag = computer.Id;

                group.Items.Add(item);
            }
        }

        private void barEditItemGameFilter_EditValueChanged(object sender, EventArgs e)
        {
            if (barEditItemGameFilter.EditValue != null)
            {
                LoadComputers(barEditItemGameFilter.EditValue.ToString());
            }
        }

        // ... CreateStatusImage ...
        private Image CreateStatusImage(ComputerStatus status)
        {
            // High quality visual creation
            int size = 128;
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Monitor Frame
                Rectangle screenRect = new Rectangle(10, 10, size - 20, size - 40);
                g.FillRectangle(Brushes.DarkGray, screenRect);
                g.DrawRectangle(new Pen(Color.Black, 3), screenRect);

                // Screen Content (Color based on status)
                Color statusColor = Color.LightGray; // Default
                switch (status)
                {
                    case ComputerStatus.Available: statusColor = Color.LightGreen; break;
                    case ComputerStatus.Occupied: statusColor = Color.LightBlue; break;
                    case ComputerStatus.Off: statusColor = Color.Red; break;
                    case ComputerStatus.Maintenance: statusColor = Color.Orange; break;
                    case ComputerStatus.Reserved: statusColor = Color.Yellow; break;
                }

                Rectangle contentRect = new Rectangle(15, 15, size - 30, size - 50);
                g.FillRectangle(new SolidBrush(statusColor), contentRect);

                // Stand
                g.FillRectangle(Brushes.Black, new Rectangle(size / 2 - 10, size - 30, 20, 10));
                g.FillRectangle(Brushes.Black, new Rectangle(size / 2 - 25, size - 20, 50, 5));

                // Text
                StringAlignment align = StringAlignment.Center;
                g.DrawString("PC", new Font("Segoe UI", 24, FontStyle.Bold), Brushes.White,
                    new RectangleF(0, 30, size, size), new StringFormat { Alignment = align });
            }
            return bmp;
        }


        private void GalleryControl1_DoubleClick(object sender, EventArgs e)
        {
            var point = galleryControl1.PointToClient(Control.MousePosition);
            var hitInfo = galleryControl1.CalcHitInfo(point);

            if (hitInfo.InGalleryItem && hitInfo.GalleryItem != null)
            {
                var item = hitInfo.GalleryItem;
                if (item.Tag is int computerId)
                {
                    HandleComputerInteraction(computerId);
                }
            }
        }

        private bool HasActiveSession(int computerId) =>
            _context.Sessions.Any(s => s.ComputerId == computerId && s.IsActive);

        private void HandleComputerInteraction(int computerId)
        {
            _context.ChangeTracker.Clear(); // Read current data, not cached entities
            var computer = _context.Computers
                .Include(c => c.Reservations)
                .FirstOrDefault(c => c.Id == computerId);
            if (computer == null) return;

            var nowUtc = DateTime.UtcNow;
            var hasActiveOrUpcomingRes = computer.Reservations.Any(r => r.IsActive && r.EndTime > nowUtc && r.StartTime < nowUtc.AddHours(24));
            bool isUsable = computer.Status != ComputerStatus.Off && computer.Status != ComputerStatus.Maintenance;

            if (!HasActiveSession(computer.Id) && (isUsable || hasActiveOrUpcomingRes))
            {
                // Check for ANY upcoming reservation within 24h to warn Admin
                var upcomingReservation = computer.Reservations
                    .Where(r => r.IsActive && r.StartTime > nowUtc && r.StartTime < nowUtc.AddHours(24))
                    .OrderBy(r => r.StartTime)
                    .FirstOrDefault();

                var currentReservation = computer.Reservations
                    .FirstOrDefault(r => r.IsActive && nowUtc >= r.StartTime && nowUtc < r.EndTime);

                // Warning if currently reserved
                if (currentReservation != null)
                {
                    var localStart = DateTime.SpecifyKind(currentReservation.StartTime, DateTimeKind.Utc).ToLocalTime();
                    var localEnd = DateTime.SpecifyKind(currentReservation.EndTime, DateTimeKind.Utc).ToLocalTime();
                    string timeInfo = $" ({localStart:HH:mm} - {localEnd:HH:mm})";

                    if (MessageBox.Show($"Bu masa şu an {currentReservation.CustomerName} adına{timeInfo} rezerve edilmiş. Oturumu yine de başlatmak istiyor musunuz?", "Aktif Rezervasyon", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    {
                        return;
                    }
                }
                if (upcomingReservation != null)
                {
                    // Check time until reservation
                    double minutesUntil = (upcomingReservation.StartTime - nowUtc).TotalMinutes;
                    if (minutesUntil < 0) minutesUntil = 0;

                    int maxDuration = (int)minutesUntil;
                    var localStart = DateTime.SpecifyKind(upcomingReservation.StartTime, DateTimeKind.Utc).ToLocalTime();

                    if (MessageBox.Show($"Bu masa saat {localStart:HH:mm} itibariyle rezervedir ({maxDuration} dk kaldı). Oturum açmak istiyor musunuz?", "Gelecek Rezervasyon", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                    {
                        return;
                    }

                    using (var frm = new OturumBaslatForm())
                    {
                        frm.SetMaxDuration(maxDuration);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            StartSession(computer, frm.IsLimited, frm.DurationMinutes);
                        }
                    }
                    return;
                }

                // Normal Open
                using (var frm = new OturumBaslatForm())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        StartSession(computer, frm.IsLimited, frm.DurationMinutes);
                    }
                }
            }
            else
            {
                // Occupied -> Detail Form
                var session = _context.Sessions.FirstOrDefault(s => s.ComputerId == computer.Id && s.IsActive);
                if (session == null) return;

                _openSessionId = session.Id;
                try
                {
                    using (var frm = new MasaDetayForm(session.Id))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            computer.Status = ComputerStatus.Available;
                            FinishSession(_context, session);
                            _context.SaveChanges();

                            MessageBox.Show($"Oturum Kapatıldı.\nToplam Tutar: {session.TotalPrice:C2}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadComputers();
                        }
                    }
                }
                finally
                {
                    _openSessionId = -1;
                }
            }
        }

        // Ends the session now, or at its planned end if that has already passed, and calculates the price.
        private static void FinishSession(AppDbContext db, Session session)
        {
            var now = DateTime.Now;
            if (session.EndTime == null || session.EndTime > now) session.EndTime = now;
            session.IsActive = false;

            double durationMinutes = (session.EndTime.Value - session.StartTime).TotalMinutes;
            decimal computerCost = (decimal)(durationMinutes * (double)session.BasePrice / 60.0);
            decimal ordersCost = db.Orders.Where(o => o.SessionId == session.Id).Sum(o => o.TotalPrice);
            session.TotalPrice = computerCost + ordersCost;
        }

        private void CloseExpiredSessions()
        {
            using var db = new AppDbContext();
            var now = DateTime.Now;
            var expired = db.Sessions
                .Include(s => s.Computer)
                .Where(s => s.IsActive && s.EndTime != null && s.EndTime <= now && s.Id != _openSessionId)
                .ToList();
            if (expired.Count == 0) return;

            foreach (var session in expired)
            {
                FinishSession(db, session);
                if (session.Computer.Status == ComputerStatus.Occupied)
                    session.Computer.Status = ComputerStatus.Available;
            }
            db.SaveChanges();

            // Non-blocking notice so the payment is not missed
            _alerts.Show(this, "Süresi dolan oturum kapatıldı",
                string.Join("\n", expired.Select(s => $"{s.Computer.Name}: {s.TotalPrice:C2}")));
        }

        private void StartSession(Computer computer, bool isLimited, int durationMinutes, int? customerId = null)
        {


            computer.Status = ComputerStatus.Occupied;

            var session = new Session
            {
                ComputerId = computer.Id,
                CustomerId = customerId,
                StartTime = DateTime.Now,
                IsActive = true,
                BasePrice = GetHourlyRate()
            };

            if (isLimited && durationMinutes > 0)
            {
                session.EndTime = session.StartTime.AddMinutes(durationMinutes);
            }

            _context.Sessions.Add(session);
            _context.SaveChanges();
            LoadComputers();
        }

        private void ItemStartReservation_Click(object sender, EventArgs e)
        {
            if (_selectedComputerIdForMenu == -1) return;
            _context.ChangeTracker.Clear(); // Read current data, not cached entities
            var pc = _context.Computers
               .Include(c => c.Reservations)
               .FirstOrDefault(c => c.Id == _selectedComputerIdForMenu);

            if (pc != null)
            {
                if (HasActiveSession(pc.Id))
                {
                    MessageBox.Show("Bu masada zaten açık bir oturum var.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var now = DateTime.UtcNow;
                // Find active or immediate upcoming reservation
                var res = pc.Reservations
                    .Where(r => r.IsActive)
                    .OrderBy(r => Math.Abs((r.StartTime - now).TotalMinutes)) // Closest to now
                    .FirstOrDefault();

                if (res != null)
                {
                    // Calculate duration
                    int duration = (int)(res.EndTime - res.StartTime).TotalMinutes;
                    if (duration < 30) duration = 30; // Min 30 mins

                    if (MessageBox.Show($"'{res.CustomerName}' için rezervasyonu başlatmak istiyor musunuz?\nSüre: {duration} dk", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Start Timed Session
                        StartSession(pc, true, duration, res.CustomerId);

                        // Mark reservation as completed (inactive) so it doesn't show as reserved anymore
                        res.IsActive = false;
                        _context.SaveChanges();

                        MessageBox.Show("Rezervasyon başlatıldı, oturum açıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Aktif bir rezervasyon bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new ReportForm())
            {
                frm.ShowDialog();
            }
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new InventoryForm())
            {
                frm.ShowDialog();
            }
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new GameListForm())
            {
                frm.ShowDialog();
            }
        }



        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadComputers();
        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new ComputerListForm())
            {
                frm.ShowDialog();
                LoadComputers();
            }
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new SessionHistoryForm())
            {
                frm.ShowDialog();
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var frm = new PricingForm())
            {
                frm.ShowDialog();
            }
        }

        private decimal GetHourlyRate()
        {
            var setting = _context.AppSettings.FirstOrDefault(x => x.Key == "HourlyRate");
            if (setting != null && decimal.TryParse(setting.Value, out decimal rate))
            {
                return rate;
            }
            return 30; // Default
        }
        private void ItemCancelReservation_Click(object sender, EventArgs e)
        {
            if (_selectedComputerIdForMenu == -1) return;
            _context.ChangeTracker.Clear(); // Read current data, not cached entities
            var pc = _context.Computers
                .Include(c => c.Reservations)
                .FirstOrDefault(c => c.Id == _selectedComputerIdForMenu);

            if (pc != null)
            {
                var now = DateTime.UtcNow;
                var activeReservation = pc.Reservations
                    .FirstOrDefault(r => r.IsActive && r.EndTime > now);

                if (activeReservation != null)
                {
                    if (MessageBox.Show($"'{activeReservation.CustomerName}' adına olan rezervasyonu iptal etmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        activeReservation.IsActive = false;
                        _context.SaveChanges();
                        LoadComputers();
                        MessageBox.Show("Rezervasyon iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Bu bilgisayarda aktif bir rezervasyon bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
