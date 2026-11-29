namespace Stock_Forgeeee.Models
{
    public class PurchaseItem
    {
        public int PurchaseItemId { get; set; }
        public int PurchaseId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public int ReceivedQuantity { get; set; }

        // Joined display fields
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public string UnitOfMeasure { get; set; }
    }
}
