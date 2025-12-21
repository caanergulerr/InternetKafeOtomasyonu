using Microsoft.EntityFrameworkCore;
using İnternetKafeOtomasyonu.Core.Models;

namespace İnternetKafeOtomasyonu.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Computer> Computers { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ComputerGame> ComputerGames { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=InternetKafeDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ComputerGame>()
                .HasKey(cg => new { cg.ComputerId, cg.GameId });

            modelBuilder.Entity<ComputerGame>()
                .HasOne(cg => cg.Computer)
                .WithMany(c => c.ComputerGames)
                .HasForeignKey(cg => cg.ComputerId);

            modelBuilder.Entity<ComputerGame>()
                .HasOne(cg => cg.Game)
                .WithMany(g => g.ComputerGames)
                .HasForeignKey(cg => cg.GameId);
        }
    }
}
