using System;
using System.Collections.Generic;

namespace Stock_Forgeeee.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int SupplierId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; }
        public string ShippingMethod { get; set; }
        public string Notes { get; set; }
        public int? CreatedBy { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Joined display fields
        public string SupplierName { get; set; }
        public string CreatedByName { get; set; }
        public string ApprovedByName { get; set; }
        public IList<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
    }
}
