namespace TovarAccounting.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Category { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Flavor { get; set; } = "";
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal WholesalePrice { get; set; }
    }
}
