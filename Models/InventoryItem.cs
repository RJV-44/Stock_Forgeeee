using System;

namespace Stock_Forgeeee.Models
{
    public class InventoryItem
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int QuantityInStock { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime? LastStockTakeDate { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Joined product metadata
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string UnitOfMeasure { get; set; }
        public int ReorderLevel { get; set; }
        public int MaxStock { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal CostPrice { get; set; }
        public bool ProductIsActive { get; set; }
    }
}
