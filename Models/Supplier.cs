using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class Supplier : ISoftDeletable
    {
        public int SupplierId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string SupplierType { get; set; }
        public string Gstin { get; set; }
        public string PaymentTerms { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Aggregated summary fields
        public int ProductsSuppliedCount { get; set; }
        public int PurchaseOrderCount { get; set; }
        public decimal TotalPurchaseValue { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal OutstandingPayable { get; set; }
    }

    public class SupplierPayableSummary
    {
        public int SupplierId { get; set; }
        public int ProductsSuppliedCount { get; set; }
        public int PurchaseOrderCount { get; set; }
        public int OpenPurchaseOrderCount { get; set; }
        public decimal TotalBilled { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal CreditLimit { get; set; }

        public decimal RemainingCredit
        {
            get { return CreditLimit > 0m ? CreditLimit - OutstandingBalance : 0m; }
        }
    }
}
