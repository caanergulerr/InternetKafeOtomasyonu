using System.ComponentModel.DataAnnotations.Schema;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Computer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public ComputerStatus Status { get; set; }

        public string? Cpu { get; set; }
        public string? Gpu { get; set; }
        public string? Ram { get; set; }
        public string? Monitor { get; set; }
        public string? MouseKeyboard { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<ComputerGame> ComputerGames { get; set; } = new List<ComputerGame>();
    }
    
    public enum ComputerStatus
    {
        Available,
        Occupied,
        Off,
        Maintenance,
        Reserved
    }
}
