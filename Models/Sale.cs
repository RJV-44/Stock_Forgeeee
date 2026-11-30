using System;
using System.Collections.Generic;

namespace Stock_Forgeeee.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public int CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderStatus { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; }
        public string Notes { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Joined display fields
        public string CustomerName { get; set; }
        public string CreatedByName { get; set; }
        public int ItemCount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue
        {
            get { return TotalAmount > PaidAmount ? TotalAmount - PaidAmount : 0m; }
        }
        public IList<SaleItem> Items { get; set; } = new List<SaleItem>();
        public IList<InvoicePayment> Payments { get; set; } = new List<InvoicePayment>();
    }
}
