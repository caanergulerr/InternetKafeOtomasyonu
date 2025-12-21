using System;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int ComputerId { get; set; }
        public int? CustomerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal BasePrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Computer Computer { get; set; }
        public virtual Customer? Customer { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
