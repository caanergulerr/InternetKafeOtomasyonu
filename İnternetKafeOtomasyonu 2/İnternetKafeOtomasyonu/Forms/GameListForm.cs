using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class GameListForm : DevExpress.XtraEditors.XtraForm
    {
        private BindingList<Game> _games;

        public GameListForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                var list = db.Games.ToList();
                _games = new BindingList<Game>(list);
                gridControlGames.DataSource = _games;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                // Simple approach: reload to track changes properly or just save specific items.
                // Since this is a simple list, we can attach all items.
                
                // Get all IDs currently in DB
                var dbIds = db.Games.Select(g => g.Id).ToList();
                
                // Current UI list
                var uiList = _games.ToList();
                
                // 1. Add New / Update Existing
                foreach (var game in uiList)
                {
                    if (game.Id == 0)
                    {
                        db.Games.Add(game);
                    }
                    else
                    {
                        db.Games.Update(game);
                    }
                }
                
                // 2. Delete Removed
                // Find IDs in DB that are NOT in UI list anymore
                var uiIds = uiList.Select(x => x.Id).Where(id => id != 0).ToList();
                var toDelete = dbIds.Except(uiIds).ToList();
                
                foreach (var id in toDelete)
                {
                    var g = db.Games.Find(id);
                    if (g != null) db.Games.Remove(g);
                }

                db.SaveChanges();
                XtraMessageBox.Show("Oyun listesi kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
