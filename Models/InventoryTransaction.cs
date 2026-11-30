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
        public int? VoidedByTransactionId { get; set; }

        public bool IsVoided
        {
            get { return VoidedByTransactionId.HasValue; }
        }

        public bool IsReservationEvent
        {
            get
            {
                return string.Equals(TransactionType, "RESERVE", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(TransactionType, "RELEASE", StringComparison.OrdinalIgnoreCase);
            }
        }

        public bool IsAdjustableMovement
        {
            get
            {
                if (IsVoided) return false;
                return string.Equals(TransactionType, "ADJUSTMENT", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(TransactionType, "DAMAGED", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(TransactionType, "ADJUSTMENT CORR", StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
