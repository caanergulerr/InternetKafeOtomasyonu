using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace İnternetKafeOtomasyonu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // The maintenance agent starts this program again as its tool server or as the elevated installer
            if (args.FirstOrDefault() == Services.Maintenance.MaintenanceServer.Argument)
            {
                Services.Maintenance.MaintenanceServer.RunAsync().GetAwaiter().GetResult();
                return;
            }
            if (args.FirstOrDefault() == Services.Maintenance.MaintenanceInstaller.Argument)
            {
                Environment.ExitCode = Services.Maintenance.MaintenanceInstaller.InstallWindowsUpdates(args.Skip(1).ToArray());
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Handle global exceptions to prevent silent crashes
            Application.ThreadException += (s, e) => MessageBox.Show($"Beklenmedik bir hata oluştu: {e.Exception.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => MessageBox.Show($"Kritik hata: {(e.ExceptionObject as Exception)?.Message}", "Kritik", MessageBoxButtons.OK, MessageBoxIcon.Error);

            try
            {
                // Initialize Database before UI
                using (var context = new İnternetKafeOtomasyonu.Data.AppDbContext())
                {
                    context.EnsureDatabase(); // Create the database or add missing columns
                    InitalizeSeedData(context); // Legacy seeder
                    Data.DbSeeder.Seed(context); // New seeder for Games/Hardware
                }

                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Başlatma sırasında hata: {ex.Message}\n\nDetay: {ex.InnerException?.Message}", "Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void InitalizeSeedData(İnternetKafeOtomasyonu.Data.AppDbContext _context)
        {
             // Seed Computers
            if (!_context.Computers.Any())
            {
                var computers = new List<İnternetKafeOtomasyonu.Core.Models.Computer>();
                for (int i = 1; i <= 20; i++)
                {
                    computers.Add(new İnternetKafeOtomasyonu.Core.Models.Computer
                    {
                        Name = $"Masa {i}",
                        IpAddress = $"192.168.1.{100 + i}",
                        Status = İnternetKafeOtomasyonu.Core.Models.ComputerStatus.Available
                    });
                }
                _context.Computers.AddRange(computers);
                _context.SaveChanges();
            }

            // Seed Products
            if (!_context.Products.Any())
            {
                _context.Products.AddRange(
                    new İnternetKafeOtomasyonu.Core.Models.Product { Name = "Çay", Price = 15, Category = "İçecek", StockQuantity = 100 },
                    new İnternetKafeOtomasyonu.Core.Models.Product { Name = "Kahve", Price = 40, Category = "İçecek", StockQuantity = 100 },
                    new İnternetKafeOtomasyonu.Core.Models.Product { Name = "Tost", Price = 60, Category = "Yiyecek", StockQuantity = 50 },
                    new İnternetKafeOtomasyonu.Core.Models.Product { Name = "Kola", Price = 35, Category = "İçecek", StockQuantity = 100 }
                );
                _context.SaveChanges();
            }

            // Seed Settings
            if (!_context.AppSettings.Any())
            {
                _context.AppSettings.Add(new İnternetKafeOtomasyonu.Core.Models.AppSetting { Key = "HourlyRate", Value = "30" });
                _context.SaveChanges();
            }
        }
    }
}