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
        public int? CustomerId { get; set; } // Set when the reservation is made from a customer account

        public virtual Computer Computer { get; set; }
    }
}
