using System;

namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Session Session { get; set; }
        public virtual Product Product { get; set; }
    }
}
