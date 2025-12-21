namespace İnternetKafeOtomasyonu.Core.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = "Genel";
        public int StockQuantity { get; set; }
    }
}
