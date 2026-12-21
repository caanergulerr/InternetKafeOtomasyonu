using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

// Define minimal entities to avoid dependency complexity
public class AppDbContext : DbContext
{
    public DbSet<Computer> Computers { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<ComputerGame> ComputerGames { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=InternetKafeDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
         modelBuilder.Entity<ComputerGame>().HasKey(cg => new { cg.ComputerId, cg.GameId });
    }
}

public class Computer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Cpu { get; set; }
    public string? Gpu { get; set; }
    public string? Ram { get; set; }
    public string? Monitor { get; set; }
    public string? MouseKeyboard { get; set; }
}

public class Game
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } = "Genel";
    public string? ImagePath { get; set; }
}

public class ComputerGame
{
    public int ComputerId { get; set; }
    public int GameId { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        Console.WriteLine("Updating Data...");

        // 1. Ensure Games
        var games = new List<string> { "GTA 5", "Valorant", "League of Legends", "CS 2", "FIFA 24", "Red Dead Redemption 2", "Minecraft", "Fortnite" };
        foreach (var gName in games)
        {
            if (!context.Games.Any(g => g.Name == gName))
            {
                context.Games.Add(new Game { Name = gName, Category = "Action" });
            }
        }
        context.SaveChanges();
        var allGames = context.Games.ToList();

        // 2. Update Computers
        var computers = context.Computers.ToList();
        var rnd = new Random();

        var cpus = new[] { "Intel i5 12400F", "Intel i7 13700K", "Intel i9 14900K", "AMD Ryzen 5 5600", "AMD Ryzen 7 7800X3D" };
        var gpus = new[] { "NVIDIA RTX 3060", "NVIDIA RTX 3070 ti", "NVIDIA RTX 4060", "NVIDIA RTX 4070", "NVIDIA RTX 4090" };
        var rams = new[] { "16 GB", "32 GB", "64 GB" };
        var monitors = new[] { "24' 144Hz", "27' 165Hz", "27' 240Hz", "32' 4K 144Hz" };

        foreach (var c in computers)
        {
            c.Cpu = cpus[rnd.Next(cpus.Length)];
            c.Gpu = gpus[rnd.Next(gpus.Length)];
            c.Ram = rams[rnd.Next(rams.Length)];
            c.Monitor = monitors[rnd.Next(monitors.Length)];
            c.MouseKeyboard = "Razer Set";

            // 3. Assign Random Games (3-6 games per computer)
            var existingCgs = context.ComputerGames.Where(cg => cg.ComputerId == c.Id).ToList();
            context.ComputerGames.RemoveRange(existingCgs); // Clear existing

            int gameCount = rnd.Next(3, 7);
            var selectedGames = allGames.OrderBy(x => rnd.Next()).Take(gameCount).ToList();

            foreach (var g in selectedGames)
            {
                context.ComputerGames.Add(new ComputerGame { ComputerId = c.Id, GameId = g.Id });
            }
        }

        context.SaveChanges();
        Console.WriteLine("Data Updated Successfully!");
    }
}
