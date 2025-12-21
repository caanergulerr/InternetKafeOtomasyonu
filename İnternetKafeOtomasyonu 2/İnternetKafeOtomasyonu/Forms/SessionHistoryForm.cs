using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class SessionHistoryForm : DevExpress.XtraEditors.XtraForm
    {
        public SessionHistoryForm()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            using (var db = new AppDbContext())
            {
                // Load closed sessions
                var sessions = db.Sessions
                    .Include(s => s.Computer)
                    .Where(s => !s.IsActive) // Only closed sessions
                    .OrderByDescending(s => s.EndTime)
                    .ToList()
                    .Select(s => new 
                    {
                        s.Id,
                        ComputerName = s.Computer != null ? s.Computer.Name : "Silinmiş Masa",
                        s.StartTime,
                        EndTime = s.EndTime ?? DateTime.Now,
                        s.TotalPrice
                    })
                    .ToList();

                gridControlSessions.DataSource = sessions;
            }
        }

        private void gridViewSessions_DoubleClick(object sender, EventArgs e)
        {
            var view = sender as DevExpress.XtraGrid.Views.Grid.GridView;
            if (view == null) return;

            var row = view.GetFocusedRow();
            if (row == null) return;

            // Use reflection or dynamic to get Id, since we used anonymous type
            int sessionId = (int)row.GetType().GetProperty("Id").GetValue(row, null);

            // Open Detail Form
            using (var frm = new SessionDetailForm(sessionId)) 
            { 
                frm.ShowDialog(); 
            }
        }
    }
}
