using System;

namespace Stock_Forgeeee.Models
{
    public class InvoicePayment
    {
        public int PaymentId { get; set; }
        public int SaleId { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionReference { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; }

        // Joined display fields
        public string InvoiceNumber { get; set; }
    }
}
