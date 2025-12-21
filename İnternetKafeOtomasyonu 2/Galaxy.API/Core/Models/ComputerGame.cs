using System;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class ComputerGame
    {
        public int ComputerId { get; set; }
        public Computer Computer { get; set; } = null!;

        public int GameId { get; set; }
        public Game Game { get; set; } = null!;
    }
}
