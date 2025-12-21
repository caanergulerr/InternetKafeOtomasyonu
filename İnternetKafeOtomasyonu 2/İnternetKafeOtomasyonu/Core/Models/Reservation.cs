using System;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int ComputerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Computer Computer { get; set; }
    }
}
