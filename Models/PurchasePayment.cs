using System;

namespace Stock_Forgeeee.Models
{
    public class PurchasePayment
    {
        public int PaymentId { get; set; }
        public int PurchaseId { get; set; }
        public int SupplierId { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionReference { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Joined display fields
        public string PurchaseOrderNumber { get; set; }
        public string SupplierName { get; set; }
        public string CreatedByName { get; set; }
    }
}
