namespace TovarAccounting.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public DateTime SaleDate { get; set; }
        public decimal SalePrice { get; set; }
        public decimal Profit { get; set; }
    }
}
