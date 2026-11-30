using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class Customer : ISoftDeletable
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CompanyName { get; set; }
        public string CustomerType { get; set; }
        public string ContactPhone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Gstin { get; set; }
        public string PaymentTerms { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Aggregated summary fields
        public int TotalSalesCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? LastPurchaseDate { get; set; }
    }

    public class CustomerFinancialSummary
    {
        public int CustomerId { get; set; }
        public int TotalSalesCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? LastPurchaseDate { get; set; }
    }
}
