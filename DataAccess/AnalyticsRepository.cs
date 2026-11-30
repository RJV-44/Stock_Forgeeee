using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Parameterized, SQL-aggregated repository for Dashboard KPIs, Charts, Recent Activity,
    /// and filtered Inventory, Purchase, Sales, and Stock Valuation reports.
    /// Guarantees consistent calculations across Dashboard and Reports with no negative stock
    /// or duplicate join totals.
    /// </summary>
    public sealed class AnalyticsRepository
    {
        private readonly DatabaseService _db;

        public AnalyticsRepository()
            : this(new DatabaseService())
        {
        }

        public AnalyticsRepository(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException("db");
        }

        public DashboardSummary GetDashboardSummary(int? userId = null)
        {
            var summary = new DashboardSummary();

            DateTime todayStart = DateTime.Today;
            DateTime tomorrowStart = todayStart.AddDays(1);
            DateTime monthStart = new DateTime(todayStart.Year, todayStart.Month, 1);
            DateTime nextMonthStart = monthStart.AddMonths(1);
            DateTime yearStart = new DateTime(todayStart.Year, 1, 1);
            DateTime nextYearStart = yearStart.AddYears(1);
            DateTime weekAgo = todayStart.AddDays(-7);

            using (SqlConnection conn = _db.OpenConnection())
            {
                // 1. Products & Inventory totals
                using (var cmd = new SqlCommand(
                    @"SELECT
                          COUNT(*) AS TotalProducts,
                          SUM(CASE WHEN p.IsActive = 1 THEN 1 ELSE 0 END) AS ActiveProducts,
                          SUM(CASE WHEN p.IsActive = 1 AND p.CreatedAt >= @WeekAgo THEN 1 ELSE 0 END) AS NewThisWeek,
                          ISNULL(SUM(CASE WHEN p.IsActive = 1 THEN CASE WHEN ISNULL(i.QuantityInStock, 0) < 0 THEN 0 ELSE ISNULL(i.QuantityInStock, 0) END ELSE 0 END), 0) AS TotalUnits,
                          ISNULL(SUM(CASE WHEN p.IsActive = 1 THEN CAST(CASE WHEN ISNULL(i.QuantityInStock, 0) < 0 THEN 0 ELSE ISNULL(i.QuantityInStock, 0) END AS DECIMAL(18,2)) * p.CostPrice ELSE 0 END), 0) AS TotalValue,
                          SUM(CASE WHEN p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) > p.ReorderLevel THEN 1 ELSE 0 END) AS HealthyCount,
                          SUM(CASE WHEN p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) > 0 AND ISNULL(i.QuantityInStock, 0) <= p.ReorderLevel THEN 1 ELSE 0 END) AS LowCount,
                          SUM(CASE WHEN p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) <= 0 THEN 1 ELSE 0 END) AS OutCount
                      FROM dbo.Products p
                      LEFT JOIN dbo.Inventory i ON i.ProductId = p.ProductId;",
                    conn))
                {
                    cmd.Parameters.Add("@WeekAgo", SqlDbType.DateTime2).Value = weekAgo;
                    using (SqlDataReader r = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            summary.TotalProducts = r.GetInt32Value("TotalProducts");
                            summary.ActiveProducts = r.GetInt32Value("ActiveProducts");
                            summary.NewProductsThisWeek = r.GetInt32Value("NewThisWeek");
                            summary.TotalStockUnits = r.GetInt32Value("TotalUnits");
                            summary.TotalInventoryValue = r.GetDecimalValue("TotalValue");
                            summary.HealthyStockCount = r.GetInt32Value("HealthyCount");
                            summary.LowStockCount = r.GetInt32Value("LowCount");
                            summary.OutOfStockCount = r.GetInt32Value("OutCount");
                        }
                    }
                }

                // 2. Sales totals (daily, monthly, yearly) and outstanding customer balances
                using (var cmd = new SqlCommand(
                    @"SELECT
                          ISNULL(SUM(CASE WHEN s.SaleDate >= @TodayStart AND s.SaleDate < @TomorrowStart THEN s.TotalAmount ELSE 0 END), 0) AS DailySales,
                          ISNULL(SUM(CASE WHEN s.SaleDate >= @MonthStart AND s.SaleDate < @NextMonthStart THEN s.TotalAmount ELSE 0 END), 0) AS MonthlySales,
                          ISNULL(SUM(CASE WHEN s.SaleDate >= @YearStart AND s.SaleDate < @NextYearStart THEN s.TotalAmount ELSE 0 END), 0) AS YearlySales,
                          ISNULL(SUM(CASE WHEN s.TotalAmount > ISNULL(p.PaidAmount, 0) THEN s.TotalAmount - ISNULL(p.PaidAmount, 0) ELSE 0 END), 0) AS OutstandingBalance
                      FROM dbo.Sales s
                      LEFT JOIN (
                          SELECT SaleId, SUM(AmountPaid) AS PaidAmount
                          FROM dbo.InvoicePayments
                          WHERE Status = N'Success'
                          GROUP BY SaleId
                      ) p ON p.SaleId = s.SaleId
                      WHERE s.OrderStatus NOT IN (N'Cancelled', N'Refunded', N'Draft');",
                    conn))
                {
                    cmd.Parameters.Add("@TodayStart", SqlDbType.DateTime2).Value = todayStart;
                    cmd.Parameters.Add("@TomorrowStart", SqlDbType.DateTime2).Value = tomorrowStart;
                    cmd.Parameters.Add("@MonthStart", SqlDbType.DateTime2).Value = monthStart;
                    cmd.Parameters.Add("@NextMonthStart", SqlDbType.DateTime2).Value = nextMonthStart;
                    cmd.Parameters.Add("@YearStart", SqlDbType.DateTime2).Value = yearStart;
                    cmd.Parameters.Add("@NextYearStart", SqlDbType.DateTime2).Value = nextYearStart;

                    using (SqlDataReader r = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            summary.DailySalesTotal = r.GetDecimalValue("DailySales");
                            summary.MonthlySalesTotal = r.GetDecimalValue("MonthlySales");
                            summary.YearlySalesTotal = r.GetDecimalValue("YearlySales");
                            summary.OutstandingCustomerBalances = r.GetDecimalValue("OutstandingBalance");
                        }
                    }
                }

                // 3. Purchase totals & pending/overdue counts
                using (var cmd = new SqlCommand(
                    @"SELECT
                          ISNULL(SUM(CASE WHEN OrderDate >= @MonthStart AND OrderDate < @NextMonthStart THEN TotalAmount ELSE 0 END), 0) AS MonthlyPurchases,
                          ISNULL(SUM(TotalAmount), 0) AS TotalPurchases,
                          SUM(CASE WHEN Status IN (N'Pending', N'Approved', N'Partially Received') THEN 1 ELSE 0 END) AS PendingCount,
                          SUM(CASE WHEN Status IN (N'Pending', N'Approved', N'Partially Received')
                                        AND ExpectedDeliveryDate IS NOT NULL
                                        AND ExpectedDeliveryDate < @TodayStart THEN 1 ELSE 0 END) AS OverdueCount
                      FROM dbo.Purchases
                      WHERE Status NOT IN (N'Cancelled', N'Returned');",
                    conn))
                {
                    cmd.Parameters.Add("@MonthStart", SqlDbType.DateTime2).Value = monthStart;
                    cmd.Parameters.Add("@NextMonthStart", SqlDbType.DateTime2).Value = nextMonthStart;
                    cmd.Parameters.Add("@TodayStart", SqlDbType.DateTime2).Value = todayStart;

                    using (SqlDataReader r = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            summary.MonthlyPurchasesTotal = r.GetDecimalValue("MonthlyPurchases");
                            summary.TotalPurchasesAmount = r.GetDecimalValue("TotalPurchases");
                            summary.PendingPurchasesCount = r.GetInt32Value("PendingCount");
                            summary.OverduePurchasesCount = r.GetInt32Value("OverdueCount");
                        }
                    }
                }

                // 4. Live unread notification count
                summary.UnreadNotificationsCount = new NotificationRepository(_db).GetUnreadCount(userId);
            }

            return summary;
        }

        public IList<DashboardLowStockItem> GetLowStockItems(int top = 8)
        {
            return _db.ExecuteReader(
                @"SELECT TOP (@Top)
                         p.ProductId, p.ProductName, p.SKU,
                         CASE WHEN ISNULL(i.QuantityInStock, 0) < 0 THEN 0 ELSE ISNULL(i.QuantityInStock, 0) END AS CurrentStock,
                         p.ReorderLevel,
                         CASE
                             WHEN ISNULL(i.QuantityInStock, 0) <= 0 THEN N'Out of Stock'
                             ELSE N'Low Stock'
                         END AS StockStatus
                  FROM dbo.Products p
                  LEFT JOIN dbo.Inventory i ON i.ProductId = p.ProductId
                  WHERE p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) <= p.ReorderLevel
                  ORDER BY ISNULL(i.QuantityInStock, 0) ASC, p.ProductName;",
                r => new DashboardLowStockItem
                {
                    ProductId = r.GetInt32Value("ProductId"),
                    ProductName = r.GetStringValue("ProductName"),
                    Sku = r.GetStringValue("SKU"),
                    CurrentStock = r.GetInt32Value("CurrentStock"),
                    ReorderLevel = r.GetInt32Value("ReorderLevel"),
                    StockStatus = r.GetStringValue("StockStatus")
                },
                cmd => cmd.Parameters.Add("@Top", SqlDbType.Int).Value = top > 0 ? top : 8,
                operationName: "AnalyticsRepository.GetLowStockItems");
        }

        public IList<DashboardActivityItem> GetRecentActivity(bool includePurchases, int top = 6)
        {
            string sql = includePurchases
                ? @"SELECT TOP (@Top) ActivityType, Title, Subtitle, Actor, OccurredAt, ActionUrl
                    FROM (
                        SELECT N'Sale' AS ActivityType,
                               N'Sale ' + s.InvoiceNumber AS Title,
                               c.CustomerName + N' (' + s.OrderStatus + N')' AS Subtitle,
                               ISNULL(u.FullName, N'System') AS Actor,
                               s.SaleDate AS OccurredAt,
                               N'~/Sales/SaleDetails.aspx?id=' + CAST(s.SaleId AS NVARCHAR(20)) AS ActionUrl
                        FROM dbo.Sales s
                        INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
                        LEFT JOIN dbo.Users u ON u.UserId = s.CreatedBy

                        UNION ALL

                        SELECT N'Purchase' AS ActivityType,
                               N'Purchase ' + p.PurchaseOrderNumber AS Title,
                               sup.SupplierName + N' (' + p.Status + N')' AS Subtitle,
                               ISNULL(u.FullName, N'System') AS Actor,
                               p.OrderDate AS OccurredAt,
                               N'~/Purchases/PurchaseOrderDetails.aspx?id=' + CAST(p.PurchaseId AS NVARCHAR(20)) AS ActionUrl
                        FROM dbo.Purchases p
                        INNER JOIN dbo.Suppliers sup ON sup.SupplierId = p.SupplierId
                        LEFT JOIN dbo.Users u ON u.UserId = p.CreatedBy

                        UNION ALL

                        SELECT N'Inventory' AS ActivityType,
                               t.TransactionType + N': ' + pr.ProductName AS Title,
                               N'Qty ' + CASE WHEN t.Quantity >= 0 THEN N'+' ELSE N'' END + CAST(t.Quantity AS NVARCHAR(20)) + ISNULL(N' • ' + t.ReferenceNumber, N'') AS Subtitle,
                               ISNULL(u.FullName, N'System') AS Actor,
                               t.CreatedAt AS OccurredAt,
                               N'~/Inventory/StockMovementHistory.aspx' AS ActionUrl
                        FROM dbo.InventoryTransactions t
                        INNER JOIN dbo.Products pr ON pr.ProductId = t.ProductId
                        LEFT JOIN dbo.Users u ON u.UserId = t.CreatedBy
                    ) AS Combined
                    ORDER BY OccurredAt DESC;"
                : @"SELECT TOP (@Top) ActivityType, Title, Subtitle, Actor, OccurredAt, ActionUrl
                    FROM (
                        SELECT N'Sale' AS ActivityType,
                               N'Sale ' + s.InvoiceNumber AS Title,
                               c.CustomerName + N' (' + s.OrderStatus + N')' AS Subtitle,
                               ISNULL(u.FullName, N'System') AS Actor,
                               s.SaleDate AS OccurredAt,
                               N'~/Sales/SaleDetails.aspx?id=' + CAST(s.SaleId AS NVARCHAR(20)) AS ActionUrl
                        FROM dbo.Sales s
                        INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
                        LEFT JOIN dbo.Users u ON u.UserId = s.CreatedBy

                        UNION ALL

                        SELECT N'Inventory' AS ActivityType,
                               t.TransactionType + N': ' + pr.ProductName AS Title,
                               N'Qty ' + CASE WHEN t.Quantity >= 0 THEN N'+' ELSE N'' END + CAST(t.Quantity AS NVARCHAR(20)) + ISNULL(N' • ' + t.ReferenceNumber, N'') AS Subtitle,
                               ISNULL(u.FullName, N'System') AS Actor,
                               t.CreatedAt AS OccurredAt,
                               N'~/Inventory/StockMovementHistory.aspx' AS ActionUrl
                        FROM dbo.InventoryTransactions t
                        INNER JOIN dbo.Products pr ON pr.ProductId = t.ProductId
                        LEFT JOIN dbo.Users u ON u.UserId = t.CreatedBy
                    ) AS Combined
                    ORDER BY OccurredAt DESC;";

            return _db.ExecuteReader(
                sql,
                r => new DashboardActivityItem
                {
                    ActivityType = r.GetStringValue("ActivityType"),
                    Title = r.GetStringValue("Title"),
                    Subtitle = r.GetStringValue("Subtitle"),
                    Actor = r.GetStringValue("Actor"),
                    OccurredAt = r.GetDateTimeValue("OccurredAt"),
                    ActionUrl = r.GetStringValue("ActionUrl")
                },
                cmd => cmd.Parameters.Add("@Top", SqlDbType.Int).Value = top > 0 ? top : 6,
                operationName: "AnalyticsRepository.GetRecentActivity");
        }

        public InventoryReportResult GetInventoryReport(
            int? categoryId = null,
            int? supplierId = null,
            string stockStatus = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            DateTime? fromBound = dateFrom.HasValue ? dateFrom.Value.Date : (DateTime?)null;
            DateTime? toExclusive = dateTo.HasValue ? dateTo.Value.Date.AddDays(1) : (DateTime?)null;

            IList<InventoryReportRow> rows = _db.ExecuteReader(
                @"SELECT
                      p.ProductId, p.ProductName, p.SKU,
                      ISNULL(c.CategoryName, N'Uncategorized') AS CategoryName,
                      ISNULL(s.SupplierName, N'Unassigned') AS SupplierName,
                      CASE WHEN ISNULL(i.QuantityInStock, 0) < 0 THEN 0 ELSE ISNULL(i.QuantityInStock, 0) END AS QuantityInStock,
                      p.ReorderLevel,
                      p.CostPrice,
                      p.UnitPrice,
                      CAST(CASE WHEN ISNULL(i.QuantityInStock, 0) < 0 THEN 0 ELSE ISNULL(i.QuantityInStock, 0) END AS DECIMAL(18,2)) * p.CostPrice AS StockValue,
                      CASE
                          WHEN ISNULL(i.QuantityInStock, 0) <= 0 THEN N'Out of Stock'
                          WHEN ISNULL(i.QuantityInStock, 0) <= p.ReorderLevel THEN N'Low Stock'
                          ELSE N'In Stock'
                      END AS StockStatus,
                      ISNULL(i.UpdatedAt, ISNULL(p.UpdatedAt, p.CreatedAt)) AS LastUpdated
                  FROM dbo.Products p
                  LEFT JOIN dbo.Inventory i ON i.ProductId = p.ProductId
                  LEFT JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
                  LEFT JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
                  WHERE p.IsActive = 1
                    AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                    AND (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                    AND (@StockStatus IS NULL
                         OR (@StockStatus = N'In Stock' AND ISNULL(i.QuantityInStock, 0) > p.ReorderLevel)
                         OR (@StockStatus = N'Low Stock' AND ISNULL(i.QuantityInStock, 0) > 0 AND ISNULL(i.QuantityInStock, 0) <= p.ReorderLevel)
                         OR (@StockStatus = N'Out of Stock' AND ISNULL(i.QuantityInStock, 0) <= 0))
                    AND (@FromBound IS NULL OR ISNULL(i.UpdatedAt, ISNULL(p.UpdatedAt, p.CreatedAt)) >= @FromBound)
                    AND (@ToExclusive IS NULL OR ISNULL(i.UpdatedAt, ISNULL(p.UpdatedAt, p.CreatedAt)) < @ToExclusive)
                  ORDER BY StockValue DESC, p.ProductName;",
                r => new InventoryReportRow
                {
                    ProductId = r.GetInt32Value("ProductId"),
                    ProductName = r.GetStringValue("ProductName"),
                    Sku = r.GetStringValue("SKU"),
                    CategoryName = r.GetStringValue("CategoryName"),
                    SupplierName = r.GetStringValue("SupplierName"),
                    QuantityInStock = r.GetInt32Value("QuantityInStock"),
                    ReorderLevel = r.GetInt32Value("ReorderLevel"),
                    UnitCost = r.GetDecimalValue("CostPrice"),
                    UnitPrice = r.GetDecimalValue("UnitPrice"),
                    StockValue = r.GetDecimalValue("StockValue"),
                    StockStatus = r.GetStringValue("StockStatus"),
                    LastUpdated = r.GetDateTimeValue("LastUpdated")
                },
                cmd =>
                {
                    cmd.AddNullableIntParameter("@CategoryId", categoryId);
                    cmd.AddNullableIntParameter("@SupplierId", supplierId);
                    cmd.AddNullableStringParameter("@StockStatus", 30, stockStatus);
                    cmd.Parameters.Add("@FromBound", SqlDbType.DateTime2).Value =
                        fromBound.HasValue ? (object)fromBound.Value : DBNull.Value;
                    cmd.Parameters.Add("@ToExclusive", SqlDbType.DateTime2).Value =
                        toExclusive.HasValue ? (object)toExclusive.Value : DBNull.Value;
                },
                operationName: "AnalyticsRepository.GetInventoryReport");

            var result = new InventoryReportResult { Rows = rows };
            var categoryTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (InventoryReportRow row in rows)
            {
                result.TotalProducts++;
                result.TotalUnits += row.QuantityInStock;
                result.TotalStockValue += row.StockValue;

                if (row.StockStatus == "In Stock") result.InStockCount++;
                else if (row.StockStatus == "Low Stock") result.LowStockCount++;
                else result.OutOfStockCount++;

                if (!categoryTotals.ContainsKey(row.CategoryName))
                    categoryTotals[row.CategoryName] = 0m;
                categoryTotals[row.CategoryName] += row.StockValue;

                if (result.TopProductsByValue.Count < 5)
                    result.TopProductsByValue.Add(row);
            }

            result.CategoryBreakdown = BuildBreakdownList(categoryTotals, result.TotalStockValue);
            return result;
        }

        public PurchaseReportResult GetPurchaseReport(
            int? supplierId = null,
            int? productId = null,
            string status = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            DateTime? fromBound = dateFrom.HasValue ? dateFrom.Value.Date : (DateTime?)null;
            DateTime? toExclusive = dateTo.HasValue ? dateTo.Value.Date.AddDays(1) : (DateTime?)null;
            DateTime todayStart = DateTime.Today;

            IList<PurchaseReportRow> rows = _db.ExecuteReader(
                @"SELECT
                      p.PurchaseId, p.PurchaseOrderNumber, s.SupplierName, p.OrderDate, p.ExpectedDeliveryDate,
                      ISNULL(items.ItemCount, 0) AS ItemCount,
                      p.TotalAmount, p.Status, p.PaymentStatus,
                      CAST(CASE WHEN p.Status IN (N'Pending', N'Approved', N'Partially Received')
                                     AND p.ExpectedDeliveryDate IS NOT NULL
                                     AND p.ExpectedDeliveryDate < @TodayStart
                                THEN 1 ELSE 0 END AS BIT) AS IsOverdue
                  FROM dbo.Purchases p
                  INNER JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
                  LEFT JOIN (
                      SELECT PurchaseId, COUNT(*) AS ItemCount
                      FROM dbo.PurchaseItems
                      GROUP BY PurchaseId
                  ) items ON items.PurchaseId = p.PurchaseId
                  WHERE (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                    AND (@ProductId IS NULL OR EXISTS (
                        SELECT 1 FROM dbo.PurchaseItems pi
                        WHERE pi.PurchaseId = p.PurchaseId AND pi.ProductId = @ProductId
                    ))
                    AND (@Status IS NULL OR p.Status = @Status)
                    AND (@FromBound IS NULL OR p.OrderDate >= @FromBound)
                    AND (@ToExclusive IS NULL OR p.OrderDate < @ToExclusive)
                  ORDER BY p.OrderDate DESC, p.PurchaseId DESC;",
                r => new PurchaseReportRow
                {
                    PurchaseId = r.GetInt32Value("PurchaseId"),
                    PurchaseOrderNumber = r.GetStringValue("PurchaseOrderNumber"),
                    SupplierName = r.GetStringValue("SupplierName"),
                    OrderDate = r.GetDateTimeValue("OrderDate"),
                    ExpectedDeliveryDate = r.GetNullableDateTime("ExpectedDeliveryDate"),
                    ItemCount = r.GetInt32Value("ItemCount"),
                    TotalAmount = r.GetDecimalValue("TotalAmount"),
                    Status = r.GetStringValue("Status"),
                    PaymentStatus = r.GetStringValue("PaymentStatus"),
                    IsOverdue = r.GetBooleanValue("IsOverdue")
                },
                cmd =>
                {
                    cmd.Parameters.Add("@TodayStart", SqlDbType.DateTime2).Value = todayStart;
                    cmd.AddNullableIntParameter("@SupplierId", supplierId);
                    cmd.AddNullableIntParameter("@ProductId", productId);
                    cmd.AddNullableStringParameter("@Status", 30, status);
                    cmd.Parameters.Add("@FromBound", SqlDbType.DateTime2).Value =
                        fromBound.HasValue ? (object)fromBound.Value : DBNull.Value;
                    cmd.Parameters.Add("@ToExclusive", SqlDbType.DateTime2).Value =
                        toExclusive.HasValue ? (object)toExclusive.Value : DBNull.Value;
                },
                operationName: "AnalyticsRepository.GetPurchaseReport");

            var result = new PurchaseReportResult { Rows = rows };
            var supplierTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (PurchaseReportRow row in rows)
            {
                bool activeOrder = !string.Equals(row.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(row.Status, "Returned", StringComparison.OrdinalIgnoreCase);
                if (activeOrder)
                {
                    result.TotalPurchases += row.TotalAmount;
                    result.TotalOrders++;
                    if (!supplierTotals.ContainsKey(row.SupplierName))
                        supplierTotals[row.SupplierName] = 0m;
                    supplierTotals[row.SupplierName] += row.TotalAmount;
                }

                if (string.Equals(row.Status, "Pending", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(row.Status, "Approved", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(row.Status, "Partially Received", StringComparison.OrdinalIgnoreCase))
                {
                    result.PendingOrders++;
                }

                if (row.IsOverdue)
                    result.OverdueOrders++;
            }

            result.AverageOrder = result.TotalOrders > 0
                ? Math.Round(result.TotalPurchases / result.TotalOrders, 2)
                : 0m;

            result.Breakdown = BuildBreakdownList(supplierTotals, result.TotalPurchases);
            result.Trend = BuildPurchaseTrend(rows);
            return result;
        }

        public SalesReportResult GetSalesReport(
            int? customerId = null,
            int? productId = null,
            string paymentStatus = null,
            string orderStatus = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            DateTime? fromBound = dateFrom.HasValue ? dateFrom.Value.Date : (DateTime?)null;
            DateTime? toExclusive = dateTo.HasValue ? dateTo.Value.Date.AddDays(1) : (DateTime?)null;

            IList<SalesReportRow> rows = _db.ExecuteReader(
                @"SELECT
                      s.SaleId, s.InvoiceNumber, c.CustomerName, s.SaleDate,
                      ISNULL(items.ItemCount, 0) AS ItemCount,
                      s.TotalAmount,
                      ISNULL(pay.PaidAmount, 0) AS PaidAmount,
                      CASE WHEN s.TotalAmount > ISNULL(pay.PaidAmount, 0)
                           THEN s.TotalAmount - ISNULL(pay.PaidAmount, 0)
                           ELSE 0 END AS BalanceDue,
                      s.PaymentStatus, s.OrderStatus
                  FROM dbo.Sales s
                  INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
                  LEFT JOIN (
                      SELECT SaleId, COUNT(*) AS ItemCount
                      FROM dbo.SalesItems
                      GROUP BY SaleId
                  ) items ON items.SaleId = s.SaleId
                  LEFT JOIN (
                      SELECT SaleId, SUM(AmountPaid) AS PaidAmount
                      FROM dbo.InvoicePayments
                      WHERE Status = N'Success'
                      GROUP BY SaleId
                  ) pay ON pay.SaleId = s.SaleId
                  WHERE (@CustomerId IS NULL OR s.CustomerId = @CustomerId)
                    AND (@ProductId IS NULL OR EXISTS (
                        SELECT 1 FROM dbo.SalesItems si
                        WHERE si.SaleId = s.SaleId AND si.ProductId = @ProductId
                    ))
                    AND (@PaymentStatus IS NULL OR s.PaymentStatus = @PaymentStatus)
                    AND (@OrderStatus IS NULL OR s.OrderStatus = @OrderStatus)
                    AND (@FromBound IS NULL OR s.SaleDate >= @FromBound)
                    AND (@ToExclusive IS NULL OR s.SaleDate < @ToExclusive)
                  ORDER BY s.SaleDate DESC, s.SaleId DESC;",
                r => new SalesReportRow
                {
                    SaleId = r.GetInt32Value("SaleId"),
                    InvoiceNumber = r.GetStringValue("InvoiceNumber"),
                    CustomerName = r.GetStringValue("CustomerName"),
                    SaleDate = r.GetDateTimeValue("SaleDate"),
                    ItemCount = r.GetInt32Value("ItemCount"),
                    TotalAmount = r.GetDecimalValue("TotalAmount"),
                    PaidAmount = r.GetDecimalValue("PaidAmount"),
                    BalanceDue = r.GetDecimalValue("BalanceDue"),
                    PaymentStatus = r.GetStringValue("PaymentStatus"),
                    OrderStatus = r.GetStringValue("OrderStatus")
                },
                cmd =>
                {
                    cmd.AddNullableIntParameter("@CustomerId", customerId);
                    cmd.AddNullableIntParameter("@ProductId", productId);
                    cmd.AddNullableStringParameter("@PaymentStatus", 30, paymentStatus);
                    cmd.AddNullableStringParameter("@OrderStatus", 30, orderStatus);
                    cmd.Parameters.Add("@FromBound", SqlDbType.DateTime2).Value =
                        fromBound.HasValue ? (object)fromBound.Value : DBNull.Value;
                    cmd.Parameters.Add("@ToExclusive", SqlDbType.DateTime2).Value =
                        toExclusive.HasValue ? (object)toExclusive.Value : DBNull.Value;
                },
                operationName: "AnalyticsRepository.GetSalesReport");

            var result = new SalesReportResult { Rows = rows };
            var customerTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            DateTime today = DateTime.Today;
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);
            DateTime yearStart = new DateTime(today.Year, 1, 1);

            foreach (SalesReportRow row in rows)
            {
                bool activeOrder = !string.Equals(row.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(row.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(row.OrderStatus, "Draft", StringComparison.OrdinalIgnoreCase);
                if (!activeOrder) continue;

                result.TotalSales += row.TotalAmount;
                result.TotalOrders++;
                result.OutstandingBalance += row.BalanceDue;

                if (row.SaleDate.Date == today) result.DailyTotal += row.TotalAmount;
                if (row.SaleDate >= monthStart && row.SaleDate < monthStart.AddMonths(1)) result.MonthlyTotal += row.TotalAmount;
                if (row.SaleDate >= yearStart && row.SaleDate < yearStart.AddYears(1)) result.YearlyTotal += row.TotalAmount;

                if (!customerTotals.ContainsKey(row.CustomerName))
                    customerTotals[row.CustomerName] = 0m;
                customerTotals[row.CustomerName] += row.TotalAmount;
            }

            result.AverageSale = result.TotalOrders > 0
                ? Math.Round(result.TotalSales / result.TotalOrders, 2)
                : 0m;

            result.Breakdown = BuildBreakdownList(customerTotals, result.TotalSales);
            result.Trend = BuildSalesTrend(rows);
            return result;
        }

        private static IList<BreakdownItem> BuildBreakdownList(
            IDictionary<string, decimal> totals,
            decimal grandTotal,
            int maxItems = 5)
        {
            var list = new List<BreakdownItem>();
            foreach (KeyValuePair<string, decimal> kv in totals)
            {
                int pct = grandTotal > 0 ? (int)Math.Round(kv.Value * 100m / grandTotal) : 0;
                list.Add(new BreakdownItem { Name = kv.Key, Value = kv.Value, Percent = pct });
            }
            list.Sort((a, b) => b.Value.CompareTo(a.Value));
            if (list.Count > maxItems)
                return list.GetRange(0, maxItems);
            return list;
        }

        private static IList<TrendPoint> BuildPurchaseTrend(IList<PurchaseReportRow> rows)
        {
            var buckets = new SortedDictionary<DateTime, decimal>();
            foreach (PurchaseReportRow row in rows)
            {
                if (string.Equals(row.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)) continue;
                DateTime day = row.OrderDate.Date;
                if (!buckets.ContainsKey(day)) buckets[day] = 0m;
                buckets[day] += row.TotalAmount;
            }
            return ToTrendPoints(buckets);
        }

        private static IList<TrendPoint> BuildSalesTrend(IList<SalesReportRow> rows)
        {
            var buckets = new SortedDictionary<DateTime, decimal>();
            foreach (SalesReportRow row in rows)
            {
                if (string.Equals(row.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(row.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                    continue;
                DateTime day = row.SaleDate.Date;
                if (!buckets.ContainsKey(day)) buckets[day] = 0m;
                buckets[day] += row.TotalAmount;
            }
            return ToTrendPoints(buckets);
        }

        private static IList<TrendPoint> ToTrendPoints(SortedDictionary<DateTime, decimal> buckets)
        {
            var points = new List<TrendPoint>();
            decimal maxVal = 0m;
            foreach (decimal val in buckets.Values)
            {
                if (val > maxVal) maxVal = val;
            }

            foreach (KeyValuePair<DateTime, decimal> kv in buckets)
            {
                int pct = maxVal > 0m ? Math.Max(8, (int)Math.Round(kv.Value * 100m / maxVal)) : 0;
                points.Add(new TrendPoint
                {
                    Label = kv.Key.ToString("dd MMM"),
                    Value = kv.Value,
                    HeightPercent = pct
                });
            }

            if (points.Count > 7)
                return points.GetRange(points.Count - 7, 7);
            return points;
        }
    }
}
