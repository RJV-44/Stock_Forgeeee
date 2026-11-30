using System;
using System.Collections.Generic;

namespace Stock_Forgeeee.Models
{
    public class PurchaseReceipt
    {
        public int ReceiptId { get; set; }
        public int PurchaseId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string ReceivedBy { get; set; }
        public string Notes { get; set; }
        public int TotalReceivedQty { get; set; }
        public int GoodQuantity { get; set; }
        public int DamagedQuantity { get; set; }
        public int RejectedQuantity { get; set; }
        public DateTime CreatedAt { get; set; }

        // Joined display fields
        public string PurchaseOrderNumber { get; set; }
        public IList<PurchaseReceiptItem> Items { get; set; } = new List<PurchaseReceiptItem>();
    }

    public class PurchaseReceiptItem
    {
        public int ReceiptItemId { get; set; }
        public int ReceiptId { get; set; }
        public int PurchaseItemId { get; set; }
        public int ProductId { get; set; }
        public int QuantityReceived { get; set; }
        public string Condition { get; set; }
        public string RejectionReason { get; set; }

        // Joined display fields
        public string Sku { get; set; }
        public string ProductName { get; set; }
    }
}
