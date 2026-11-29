using System;

namespace Stock_Forgeeee.Models
{
    public class InventoryTransaction
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string TransactionType { get; set; }
        public int Quantity { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Joined display metadata
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public string CreatedByName { get; set; }
    }
}
