using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Forms
{
    public partial class ComputerEditorForm : DevExpress.XtraEditors.XtraForm
    {
        public Computer ComputerData { get; private set; }
        private List<Game> _allGames;

        public ComputerEditorForm(Computer computer = null)
        {
            InitializeComponent();
            LoadGames(); // Load games first to populate checklist

            if (computer != null)
            {
                // Re-fetch computer with included games relations
                using (var db = new AppDbContext())
                {
                    ComputerData = db.Computers
                        .Include(c => c.ComputerGames)
                        .FirstOrDefault(c => c.Id == computer.Id);
                }

                if (ComputerData == null) ComputerData = computer; // Fallback if new

                txtName.Text = ComputerData.Name;
                txtIp.Text = ComputerData.IpAddress;
                txtCpu.Text = ComputerData.Cpu;
                txtGpu.Text = ComputerData.Gpu;
                txtRam.Text = ComputerData.Ram;
                txtMonitor.Text = ComputerData.Monitor;
                txtMouseKb.Text = ComputerData.MouseKeyboard;

                // Check installed games
                for (int i = 0; i < chkListGames.ItemCount; i++)
                {
                    var item = chkListGames.GetItem(i) as CheckedListBoxItem;
                    if (item != null && item.Value is int gameId)
                    {
                        if (ComputerData.ComputerGames.Any(cg => cg.GameId == gameId))
                        {
                            item.CheckState = CheckState.Checked;
                        }
                    }
                }
            }
            else
            {
                ComputerData = new Computer { Status = ComputerStatus.Available };
            }
        }

        private void LoadGames()
        {
            using (var db = new AppDbContext())
            {
                _allGames = db.Games.ToList();
                foreach (var game in _allGames)
                {
                    chkListGames.Items.Add(new CheckedListBoxItem(game.Id, $"{game.Name} ({game.Category})"));
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                XtraMessageBox.Show("Masa adı boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ComputerData.Name = txtName.Text;
            ComputerData.IpAddress = txtIp.Text;
            ComputerData.Cpu = txtCpu.Text;
            ComputerData.Gpu = txtGpu.Text;
            ComputerData.Ram = txtRam.Text;
            ComputerData.Monitor = txtMonitor.Text;
            ComputerData.MouseKeyboard = txtMouseKb.Text;

            // Handle Games logic in the caller or here? 
            // Better to handle saving games here if we have context, 
            // but normally we need an attached context.
            // Since we return DialogResult.OK, the caller might save ComputerData.
            // However, ComputerGames is a collection.
            
            // NOTE: The caller (ComputerListForm) calls Update/Add.
            // We need to ensure the caller handles the relation or we save it here.
            
            // Let's modify the ComputerData's collection so the caller saves it.
            // But we need to be careful about tracking.
            
            ComputerData.ComputerGames.Clear();
            foreach (CheckedListBoxItem item in chkListGames.CheckedItems)
            {
                if (item.Value is int gameId)
                {
                    ComputerData.ComputerGames.Add(new ComputerGame { GameId = gameId, ComputerId = ComputerData.Id });
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        private void btnManageGames_Click(object sender, EventArgs e)
        {
            using (var frm = new GameListForm())
            {
                frm.ShowDialog();
                // Reload games list after closing to reflect changes
                chkListGames.Items.Clear();
                LoadGames();
            }
        }

    }
}
