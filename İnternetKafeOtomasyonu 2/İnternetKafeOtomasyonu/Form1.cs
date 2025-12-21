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

        public Form1()
        {
            InitializeComponent();


            _context = new AppDbContext();
            
            InitializeContextMenu();

            LoadComputers();

            // Load Games for Filter
            LoadGameFilter();
            LoadComputers();

            // Subscribe to DoubleClick event
            galleryControl1.DoubleClick += GalleryControl1_DoubleClick;
            // Subscribe to MouseUp for Right Click
            galleryControl1.MouseUp += GalleryControl1_MouseUp;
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
            var pc = _context.Computers.Find(_selectedComputerIdForMenu);
            if (pc != null)
            {
                // Can only shutdown if not occupied or force shutdown
                if (pc.Status == ComputerStatus.Occupied)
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
            var pc = _context.Computers.Find(_selectedComputerIdForMenu);
            if (pc != null)
            {
                pc.Status = ComputerStatus.Off;
                _context.SaveChanges();
                LoadComputers();
                
                // Simulate restart delay
                await Task.Delay(2000);

                pc.Status = ComputerStatus.Available;
                _context.SaveChanges();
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

            // Filter Logic
            var query = _context.Computers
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

                // Note: We need to trust the session table or computer.Status for Occupied/Off/Maintenance.
                // But for Reserved, we check the time.
                
                // Check for active reservation (NOW)
                var activeReservation = computer.Reservations
                    .FirstOrDefault(r => r.IsActive && now >= r.StartTime && now < r.EndTime);

                // Check for future reservation within 24 hours
                var upcomingReservation = computer.Reservations
                    .Where(r => r.IsActive && r.StartTime > now && r.StartTime < now.AddHours(24))
                    .OrderBy(r => r.StartTime)
                    .FirstOrDefault();

                if (computer.Status != ComputerStatus.Off && computer.Status != ComputerStatus.Maintenance && computer.Status != ComputerStatus.Occupied)
                {
                    if (activeReservation != null)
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
                     var start = activeReservation.StartTime.ToLocalTime();
                     var end = activeReservation.EndTime.ToLocalTime();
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

        private void HandleComputerInteraction(int computerId)
        {
            var computer = _context.Computers.FirstOrDefault(c => c.Id == computerId);
            if (computer == null) return;

            if (computer.Status == ComputerStatus.Available || computer.Status == ComputerStatus.Reserved)
            {
                var now = DateTime.Now;
                // Check for ANY upcoming reservation today to warn Admin
                var upcomingReservation = computer.Reservations
                    .Where(r => r.IsActive && r.StartTime > now && r.StartTime.Date == now.Date)
                    .OrderBy(r => r.StartTime)
                    .FirstOrDefault();

                var currentReservation = computer.Reservations
                    .FirstOrDefault(r => r.IsActive && now >= r.StartTime && now < r.EndTime);

                // Warning if currently reserved
                if (currentReservation != null)
                {
                    string timeInfo = $" ({currentReservation.StartTime:HH:mm} - {currentReservation.EndTime:HH:mm})";
                        
                    if (MessageBox.Show($"Bu masa şu an {currentReservation.CustomerName} adına{timeInfo} rezerve edilmiş. Oturumu yine de başlatmak istiyor musunuz?", "Aktif Rezervasyon", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    {
                        return;
                    }
                }
                if (upcomingReservation != null)
                {
                    // Check time until reservation
                    double minutesUntil = (upcomingReservation.StartTime - now).TotalMinutes;
                    if (minutesUntil < 0) minutesUntil = 0; // Should be handled by 'active rule' but safe guard

                    // If less than 120 minutes (2 hours), restrict session
                    // Actually, restrict to whatever time remains
                    // User said: "süresiz oturum ve 2 saatten fazla süreli oturum açtırmamamız gerekiyor"
                    // If minutesUntil is e.g. 120, max session is 120.
                    
                    int maxDuration = (int)minutesUntil;
                    
                     if (MessageBox.Show($"Bu masa saat {upcomingReservation.StartTime:HH:mm} itibariyle rezervedir ({maxDuration} dk kaldı). Oturum açmak istiyor musunuz?", "Gelecek Rezervasyon", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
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

                using (var frm = new MasaDetayForm(session.Id))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        // Close Session Logic
                        computer.Status = ComputerStatus.Available;
                        
                        session.EndTime = DateTime.Now;
                        session.IsActive = false;
                        
                        // Recalculate Final PC Cost
                        double durationMinutes = (session.EndTime.Value - session.StartTime).TotalMinutes;
                        decimal computerCost = (decimal)(durationMinutes * (double)session.BasePrice / 60.0);
                        
                        // Add Orders Cost
                        decimal ordersCost = _context.Orders.Where(o => o.SessionId == session.Id).Sum(o => o.TotalPrice);
                        
                        session.TotalPrice = computerCost + ordersCost;
                        
                        _context.SaveChanges();
                        
                        MessageBox.Show($"Oturum Kapatıldı.\nToplam Tutar: {session.TotalPrice:C2}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadComputers();
                    }
                }
            }
        }

        private void StartSession(Computer computer, bool isLimited, int durationMinutes)
        {


             computer.Status = ComputerStatus.Occupied;
                        
             var session = new Session
             {
                 ComputerId = computer.Id,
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
             var pc = _context.Computers
                .Include(c => c.Reservations)
                .FirstOrDefault(c => c.Id == _selectedComputerIdForMenu);

            if (pc != null)
            {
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
                         StartSession(pc, true, duration);
                         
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
    }
}
