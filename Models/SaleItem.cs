namespace Stock_Forgeeee.Models
{
    public class SaleItem
    {
        public int SaleItemId { get; set; }
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TaxRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string HsnSacCode { get; set; }

        // Joined display fields
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }
    }
}
