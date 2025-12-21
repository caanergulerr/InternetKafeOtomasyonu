using System;
using System.Collections.Generic;
using System.Linq;
using İnternetKafeOtomasyonu.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace İnternetKafeOtomasyonu.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // 1. Seed Games if empty
            if (!context.Games.Any())
            {
                var games = new List<Game>
                {
                    new Game { Name = "League of Legends", Category = "MOBA" },
                    new Game { Name = "Valorant", Category = "FPS" },
                    new Game { Name = "CS: 2", Category = "FPS" },
                    new Game { Name = "GTA V", Category = "Open World" },
                    new Game { Name = "FIFA 24", Category = "Sports" },
                    new Game { Name = "Minecraft", Category = "Sandbox" },
                    new Game { Name = "PUBG", Category = "Battle Royale" },
                    new Game { Name = "Dota 2", Category = "MOBA" },
                    new Game { Name = "Call of Duty: Warzone", Category = "FPS" },
                    new Game { Name = "Red Dead Redemption 2", Category = "Adventure" }
                };
                context.Games.AddRange(games);
                context.SaveChanges();
            }

            // 2. Seed Computers if empty (or enrich existing)
            // For this user request, we want to ensure *existing* computers also have specs.
            // But let's check if we have computers first.
            if (!context.Computers.Any())
            {
                var computers = new List<Computer>();
                for (int i = 1; i <= 20; i++)
                {
                    computers.Add(CreateRandomComputer(i));
                }
                context.Computers.AddRange(computers);
                context.SaveChanges();
            }
            else
            {
                // Update existing computers with specs if missing
                var existing = context.Computers.ToList();
                foreach (var pc in existing)
                {
                    if (string.IsNullOrEmpty(pc.Cpu))
                    {
                        var specs = CreateRandomSpecs();
                        pc.Cpu = specs.Cpu;
                        pc.Gpu = specs.Gpu;
                        pc.Ram = specs.Ram;
                        pc.Monitor = specs.Monitor;
                        pc.MouseKeyboard = specs.MouseKeyboard;
                        context.Computers.Update(pc);
                    }
                }
                context.SaveChanges();
            }

            // 3. Assign Games to Computers (Randomly)
            if (!context.ComputerGames.Any())
            {
                var allComputers = context.Computers.ToList();
                var allGames = context.Games.ToList();
                var random = new Random();

                foreach (var pc in allComputers)
                {
                    // Assign 3-7 random games
                    int gameCount = random.Next(3, 8);
                    
                    // Shuffle games and take N
                    var assignedGames = allGames.OrderBy(x => random.Next()).Take(gameCount).ToList();

                    foreach (var game in assignedGames)
                    {
                        context.ComputerGames.Add(new ComputerGame
                        {
                            ComputerId = pc.Id,
                            GameId = game.Id
                        });
                    }
                }
                context.SaveChanges();
            }
        }

        private static Computer CreateRandomComputer(int number)
        {
            var specs = CreateRandomSpecs();
            return new Computer
            {
                Name = $"Masa-{number}",
                IpAddress = $"192.168.1.{100 + number}",
                Status = ComputerStatus.Available,
                Cpu = specs.Cpu,
                Gpu = specs.Gpu,
                Ram = specs.Ram,
                Monitor = specs.Monitor,
                MouseKeyboard = specs.MouseKeyboard
            };
        }

        private static (string Cpu, string Gpu, string Ram, string Monitor, string MouseKeyboard) CreateRandomSpecs()
        {
            var random = new Random();
            
            string[] cpus = { "Intel i5 12400F", "Intel i7 13700K", "Intel i9 14900K", "AMD Ryzen 5 5600", "AMD Ryzen 7 7800X3D" };
            string[] gpus = { "RTX 3060", "RTX 4060 Ti", "RTX 4070", "RTX 4090", "RX 6600" };
            string[] rams = { "16GB DDR4", "32GB DDR4", "32GB DDR5", "64GB DDR5" };
            string[] monitors = { "24' 144Hz", "27' 165Hz", "27' 240Hz Curved", "32' 4K" };
            string[] gears = { "Logitech G Set", "Razer Set", "SteelSeries Set", "Rampage Set" };

            return (
                cpus[random.Next(cpus.Length)],
                gpus[random.Next(gpus.Length)],
                rams[random.Next(rams.Length)],
                monitors[random.Next(monitors.Length)],
                gears[random.Next(gears.Length)]
            );
        }
    }
}
