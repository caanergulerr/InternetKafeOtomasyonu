using System;
using System.Collections.Generic;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? ImagePath { get; set; } // For game icon/poster

        // Navigation
        public ICollection<ComputerGame> ComputerGames { get; set; } = new List<ComputerGame>();
    }
}
