using System;
using System.Collections.Generic;

namespace Stock_Forgeeee.Models
{
    public sealed class DashboardSummary
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int NewProductsThisWeek { get; set; }
        public int TotalStockUnits { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int HealthyStockCount { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }

        public decimal DailySalesTotal { get; set; }
        public decimal MonthlySalesTotal { get; set; }
        public decimal YearlySalesTotal { get; set; }
        public decimal MonthlyPurchasesTotal { get; set; }
        public decimal TotalPurchasesAmount { get; set; }
        public decimal OutstandingCustomerBalances { get; set; }
        public int PendingPurchasesCount { get; set; }
        public int OverduePurchasesCount { get; set; }
        public int UnreadNotificationsCount { get; set; }

        public int HealthyPercentage
        {
            get
            {
                if (ActiveProducts <= 0) return 0;
                return (int)Math.Round((decimal)HealthyStockCount * 100m / ActiveProducts);
            }
        }
    }

    public sealed class DashboardLowStockItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Sku { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public string StockStatus { get; set; }
    }

    public sealed class DashboardActivityItem
    {
        public string ActivityType { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Actor { get; set; }
        public DateTime OccurredAt { get; set; }
        public string ActionUrl { get; set; }
    }

    public sealed class TrendPoint
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public int HeightPercent { get; set; }
    }

    public sealed class BreakdownItem
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
        public int Percent { get; set; }
    }

    public sealed class InventoryReportRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Sku { get; set; }
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }
        public int QuantityInStock { get; set; }
        public int ReorderLevel { get; set; }
        public decimal UnitCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal StockValue { get; set; }
        public string StockStatus { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public sealed class InventoryReportResult
    {
        public int TotalProducts { get; set; }
        public int TotalUnits { get; set; }
        public decimal TotalStockValue { get; set; }
        public int InStockCount { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public IList<InventoryReportRow> Rows { get; set; } = new List<InventoryReportRow>();
        public IList<BreakdownItem> CategoryBreakdown { get; set; } = new List<BreakdownItem>();
        public IList<InventoryReportRow> TopProductsByValue { get; set; } = new List<InventoryReportRow>();
    }

    public sealed class PurchaseReportRow
    {
        public int PurchaseId { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public string SupplierName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public bool IsOverdue { get; set; }
    }

    public sealed class PurchaseReportResult
    {
        public decimal TotalPurchases { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrder { get; set; }
        public int PendingOrders { get; set; }
        public int OverdueOrders { get; set; }
        public IList<PurchaseReportRow> Rows { get; set; } = new List<PurchaseReportRow>();
        public IList<BreakdownItem> Breakdown { get; set; } = new List<BreakdownItem>();
        public IList<TrendPoint> Trend { get; set; } = new List<TrendPoint>();
    }

    public sealed class SalesReportRow
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime SaleDate { get; set; }
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceDue { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderStatus { get; set; }
    }

    public sealed class SalesReportResult
    {
        public decimal TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageSale { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal DailyTotal { get; set; }
        public decimal MonthlyTotal { get; set; }
        public decimal YearlyTotal { get; set; }
        public IList<SalesReportRow> Rows { get; set; } = new List<SalesReportRow>();
        public IList<BreakdownItem> Breakdown { get; set; } = new List<BreakdownItem>();
        public IList<TrendPoint> Trend { get; set; } = new List<TrendPoint>();
    }
}
