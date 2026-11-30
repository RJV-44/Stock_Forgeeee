using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class SaleSqlEntityMapper : ISqlEntityMapper<Sale>
    {
        internal const string SelectJoinedBase =
            @"SELECT s.SaleId, s.InvoiceNumber, s.CustomerId, s.SaleDate, s.PaymentMethod,
                     s.PaymentStatus, s.OrderStatus, s.SubTotal, s.TaxAmount, s.DiscountAmount,
                     s.TotalAmount, s.DeliveryAddress, s.Notes, s.CreatedBy, s.CreatedAt, s.UpdatedAt,
                     c.CustomerName,
                     u.FullName AS CreatedByName
              FROM dbo.Sales s
              INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
              LEFT JOIN dbo.Users u ON u.UserId = s.CreatedBy";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY s.SaleDate DESC, s.SaleId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE s.SaleId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Sales
                         (InvoiceNumber, CustomerId, SaleDate, PaymentMethod, PaymentStatus, OrderStatus,
                          SubTotal, TaxAmount, DiscountAmount, TotalAmount, DeliveryAddress, Notes, CreatedBy)
                         VALUES
                         (@InvoiceNumber, @CustomerId, @SaleDate, @PaymentMethod, @PaymentStatus, @OrderStatus,
                          @SubTotal, @TaxAmount, @DiscountAmount, @TotalAmount, @DeliveryAddress, @Notes, @CreatedBy);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Sales
                         SET InvoiceNumber = @InvoiceNumber,
                             CustomerId = @CustomerId,
                             SaleDate = @SaleDate,
                             PaymentMethod = @PaymentMethod,
                             PaymentStatus = @PaymentStatus,
                             OrderStatus = @OrderStatus,
                             SubTotal = @SubTotal,
                             TaxAmount = @TaxAmount,
                             DiscountAmount = @DiscountAmount,
                             TotalAmount = @TotalAmount,
                             DeliveryAddress = @DeliveryAddress,
                             Notes = @Notes,
                             UpdatedAt = GETDATE()
                         WHERE SaleId = @SaleId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Sales SET OrderStatus = N'Cancelled', UpdatedAt = GETDATE() WHERE SaleId = @Id;"; }
        }

        public Sale Map(IDataRecord record)
        {
            return new Sale
            {
                SaleId = record.GetInt32Value("SaleId"),
                InvoiceNumber = record.GetStringValue("InvoiceNumber"),
                CustomerId = record.GetInt32Value("CustomerId"),
                SaleDate = record.GetDateTimeValue("SaleDate"),
                PaymentMethod = record.GetStringValue("PaymentMethod") ?? "Cash",
                PaymentStatus = record.GetStringValue("PaymentStatus") ?? "Paid",
                OrderStatus = record.GetStringValue("OrderStatus") ?? "Completed",
                SubTotal = record.GetDecimalValue("SubTotal"),
                TaxAmount = record.GetDecimalValue("TaxAmount"),
                DiscountAmount = record.GetDecimalValue("DiscountAmount"),
                TotalAmount = record.GetDecimalValue("TotalAmount"),
                DeliveryAddress = record.GetStringValue("DeliveryAddress"),
                Notes = record.GetStringValue("Notes"),
                CreatedBy = record.GetNullableInt32("CreatedBy"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt"),
                CustomerName = record.GetOptionalString("CustomerName"),
                CreatedByName = record.GetOptionalString("CreatedByName")
            };
        }

        public void AddInsertParameters(SqlCommand command, Sale entity)
        {
            command.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar, 50).Value = (entity.InvoiceNumber ?? string.Empty).Trim();
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = entity.CustomerId;
            command.Parameters.Add("@SaleDate", SqlDbType.DateTime2).Value =
                entity.SaleDate == DateTime.MinValue ? DateTime.Now : entity.SaleDate;
            command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(entity.PaymentMethod) ? "Cash" : entity.PaymentMethod.Trim();
            command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.PaymentStatus) ? "Paid" : entity.PaymentStatus.Trim();
            command.Parameters.Add("@OrderStatus", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.OrderStatus) ? "Completed" : entity.OrderStatus.Trim();
            command.AddDecimalParameter("@SubTotal", entity.SubTotal);
            command.AddDecimalParameter("@TaxAmount", entity.TaxAmount);
            command.AddDecimalParameter("@DiscountAmount", entity.DiscountAmount);
            command.AddDecimalParameter("@TotalAmount", entity.TotalAmount);
            command.AddNullableStringParameter("@DeliveryAddress", 255, entity.DeliveryAddress);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.AddNullableIntParameter("@CreatedBy", entity.CreatedBy);
        }

        public void AddUpdateParameters(SqlCommand command, Sale entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@SaleId", SqlDbType.Int).Value = entity.SaleId;
        }
    }

    public sealed class SaleRepository : GenericRepository<Sale>
    {
        public SaleRepository() : base(new SaleSqlEntityMapper()) { }
        public SaleRepository(DatabaseService db) : base(db, new SaleSqlEntityMapper()) { }

        public Sale GetByInvoiceNumber(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber)) return null;
            return Db.ExecuteSingle(
                SaleSqlEntityMapper.SelectJoinedBase + " WHERE LOWER(s.InvoiceNumber) = LOWER(@InvoiceNumber);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar, 50).Value = invoiceNumber.Trim(),
                operationName: "SaleRepository.GetByInvoiceNumber");
        }

        public bool ExistsByInvoiceNumber(string invoiceNumber, int? excludeSaleId = null)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Sales WHERE LOWER(InvoiceNumber) = LOWER(@InvoiceNumber) " +
                "AND (@ExcludeId IS NULL OR SaleId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar, 50).Value = invoiceNumber.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeSaleId);
                },
                operationName: "SaleRepository.ExistsByInvoiceNumber");
            return Convert.ToInt32(count) > 0;
        }

        public string GenerateNextInvoiceNumber()
        {
            object nextId = Db.ExecuteScalar(
                "SELECT ISNULL(MAX(SaleId), 0) + 1 FROM dbo.Sales;",
                operationName: "SaleRepository.GenerateNextInvoiceNumber");
            return "SO-" + DateTime.Now.Year + "-" + Convert.ToInt32(nextId).ToString("D4");
        }

        public IList<Sale> GetByCustomerId(int customerId)
        {
            return Db.ExecuteReader(
                SaleSqlEntityMapper.SelectJoinedBase +
                " WHERE s.CustomerId = @CustomerId ORDER BY s.SaleDate DESC, s.SaleId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId,
                operationName: "SaleRepository.GetByCustomerId");
        }

        public override bool Update(Sale entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            Sale existing = GetById(entity.SaleId, connection, transaction);
            if (existing != null &&
                (string.Equals(existing.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase)))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "A cancelled or refunded sale cannot be edited.");
            }

            return base.Update(entity, connection, transaction);
        }

        public IList<Sale> Search(string query = null, string orderStatus = null, string paymentStatus = null)
        {
            return Db.ExecuteReader(
                SaleSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@OrderStatus IS NULL OR s.OrderStatus = @OrderStatus)
                    AND (@PaymentStatus IS NULL OR s.PaymentStatus = @PaymentStatus)
                    AND (@Pattern IS NULL
                         OR s.InvoiceNumber LIKE @Pattern
                         OR c.CustomerName LIKE @Pattern)
                  ORDER BY s.SaleDate DESC, s.SaleId DESC;",
                Mapper.Map,
                cmd =>
                {
                    cmd.AddNullableStringParameter("@OrderStatus", 30, orderStatus);
                    cmd.AddNullableStringParameter("@PaymentStatus", 30, paymentStatus);
                    string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                },
                operationName: "SaleRepository.Search");
        }

        public static bool IsPendingReservationStatus(string orderStatus)
        {
            return string.Equals(orderStatus, "Pending", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(orderStatus, "Reserved", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(orderStatus, "Processing", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsFulfilledSaleStatus(string orderStatus)
        {
            return string.Equals(orderStatus, "Completed", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(orderStatus, "Confirmed", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(orderStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Creates a sale header, line items, optional initial payment, and either reserves inventory
        /// (when OrderStatus is Pending/Reserved/Processing) or deducts inventory
        /// (when OrderStatus is Confirmed/Completed/Delivered) within one atomic SQL transaction.
        /// </summary>
        public int CreateSaleWithItemsAndPayment(
            Sale sale,
            IList<SaleItem> items,
            InvoicePayment initialPayment = null)
        {
            if (sale == null) throw new ArgumentNullException("sale");
            if (string.IsNullOrWhiteSpace(sale.InvoiceNumber))
                sale.InvoiceNumber = GenerateNextInvoiceNumber();

            if (ExistsByInvoiceNumber(sale.InvoiceNumber))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A sale with this invoice number already exists.");
            }

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                if (items != null && items.Count > 0)
                {
                    var productIds = new List<int>();
                    foreach (SaleItem item in items)
                        productIds.Add(item.ProductId);

                    if (!new ProductRepository(Db).AreAllProductsActive(productIds, conn, tx))
                    {
                        throw new DataAccessException(
                            DataAccessErrorKind.Validation,
                            "Inactive or deleted products cannot be added to a sale.");
                    }
                }

                int saleId = base.Add(sale, conn, tx);
                var saleItemRepo = new SaleItemRepository(Db);
                var inventoryRepo = new InventoryRepository(Db);

                bool reserveOnly = IsPendingReservationStatus(sale.OrderStatus);
                bool deductStock = IsFulfilledSaleStatus(sale.OrderStatus);

                if (items != null)
                {
                    foreach (SaleItem item in items)
                    {
                        if (item.Quantity <= 0)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "Sale line quantity must be greater than zero.");
                        }
                        if (item.UnitPrice < 0 || item.DiscountAmount < 0)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "Sale line price and discount cannot be negative.");
                        }
                        item.SaleId = saleId;
                        saleItemRepo.Add(item, conn, tx);

                        if (reserveOnly)
                        {
                            inventoryRepo.ReserveStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                item.Quantity,
                                sale.InvoiceNumber,
                                "Reserved for pending sale " + sale.InvoiceNumber,
                                sale.CreatedBy);
                        }
                        else if (deductStock)
                        {
                            inventoryRepo.AdjustStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                -item.Quantity,
                                "SALE",
                                sale.InvoiceNumber,
                                "Sale invoice " + sale.InvoiceNumber,
                                sale.CreatedBy);
                        }
                    }
                }

                if (initialPayment != null && initialPayment.AmountPaid > 0)
                {
                    initialPayment.SaleId = saleId;
                    new InvoicePaymentRepository(Db).Add(initialPayment, conn, tx);
                }

                return saleId;
            }, "SaleRepository.CreateSaleWithItemsAndPayment");
        }

        public int AddSaleItemWithStockSync(int saleId, SaleItem item, int? userId)
        {
            if (item == null) throw new ArgumentNullException("item");
            if (item.Quantity <= 0)
                throw new DataAccessException(DataAccessErrorKind.Validation, "Sale quantity must be greater than zero.");
            if (item.UnitPrice < 0 || item.DiscountAmount < 0)
                throw new DataAccessException(DataAccessErrorKind.Validation, "Price and discount cannot be negative.");

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Sale sale = GetById(saleId, conn, tx);
                if (sale == null)
                    throw new DataAccessException(DataAccessErrorKind.NotFound, "Sale record not found.");

                if (string.Equals(sale.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(sale.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                {
                    throw new DataAccessException(DataAccessErrorKind.Validation, "Cannot add items to a cancelled or refunded sale.");
                }

                if (!new ProductRepository(Db).AreAllProductsActive(new[] { item.ProductId }, conn, tx))
                {
                    throw new DataAccessException(DataAccessErrorKind.Validation, "Inactive or deleted products cannot be added to a sale.");
                }

                item.SaleId = saleId;
                int saleItemId = new SaleItemRepository(Db).Add(item, conn, tx);
                var inventoryRepo = new InventoryRepository(Db);

                if (IsPendingReservationStatus(sale.OrderStatus))
                {
                    inventoryRepo.ReserveStockInTransaction(
                        conn, tx, item.ProductId, item.Quantity,
                        sale.InvoiceNumber, "Reserved for pending sale " + sale.InvoiceNumber, userId);
                }
                else if (IsFulfilledSaleStatus(sale.OrderStatus))
                {
                    inventoryRepo.AdjustStockInTransaction(
                        conn, tx, item.ProductId, -item.Quantity,
                        "SALE", sale.InvoiceNumber, "Sale invoice " + sale.InvoiceNumber, userId);
                }

                RecalculateSaleTotalsInTransaction(conn, tx, saleId);
                return saleItemId;
            }, "SaleRepository.AddSaleItemWithStockSync");
        }

        public bool RemoveSaleItemWithStockSync(int saleItemId, int? userId)
        {
            return Db.ExecuteInTransaction((conn, tx) =>
            {
                var itemRepo = new SaleItemRepository(Db);
                SaleItem item = itemRepo.GetById(saleItemId, conn, tx);
                if (item == null) return false;

                Sale sale = GetById(item.SaleId, conn, tx);
                if (sale == null) return false;

                if (string.Equals(sale.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(sale.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                {
                    throw new DataAccessException(DataAccessErrorKind.Validation, "Cannot modify a cancelled or refunded sale.");
                }

                var inventoryRepo = new InventoryRepository(Db);
                if (IsPendingReservationStatus(sale.OrderStatus) && item.Quantity > 0)
                {
                    inventoryRepo.ReleaseReservedStockInTransaction(
                        conn, tx, item.ProductId, item.Quantity,
                        sale.InvoiceNumber, "Released reservation for removed item on " + sale.InvoiceNumber, userId);
                }
                else if (IsFulfilledSaleStatus(sale.OrderStatus) && item.Quantity > 0)
                {
                    inventoryRepo.AdjustStockInTransaction(
                        conn, tx, item.ProductId, item.Quantity,
                        "RETURN", sale.InvoiceNumber, "Item removed from sale " + sale.InvoiceNumber, userId);
                }

                itemRepo.Delete(saleItemId, conn, tx);
                RecalculateSaleTotalsInTransaction(conn, tx, sale.SaleId);
                return true;
            }, "SaleRepository.RemoveSaleItemWithStockSync");
        }

        public bool UpdateOrderStatusWithStockSync(int saleId, string newStatus, int? userId)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new DataAccessException(DataAccessErrorKind.Validation, "Target order status is required.");

            string targetStatus = newStatus.Trim();
            if (string.Equals(targetStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(targetStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
            {
                return CancelOrRefundSale(saleId, targetStatus, userId);
            }

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Sale existing = GetById(saleId, conn, tx);
                if (existing == null) return false;

                if (string.Equals(existing.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existing.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                {
                    throw new DataAccessException(DataAccessErrorKind.Validation, "A cancelled or refunded sale cannot be reopened.");
                }

                if (string.Equals(existing.OrderStatus, targetStatus, StringComparison.OrdinalIgnoreCase))
                    return true;

                IList<SaleItem> items = Db.ExecuteReader(
                    SaleItemSqlEntityMapper.SelectJoinedBase + " WHERE si.SaleId = @SaleId;",
                    new SaleItemSqlEntityMapper().Map,
                    cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                    existingConnection: conn,
                    existingTransaction: tx,
                    operationName: "SaleRepository.UpdateOrderStatusWithStockSync.LoadItems");

                var inventoryRepo = new InventoryRepository(Db);
                bool wasPending = IsPendingReservationStatus(existing.OrderStatus);
                bool wasFulfilled = IsFulfilledSaleStatus(existing.OrderStatus);
                bool willReserve = IsPendingReservationStatus(targetStatus);
                bool willFulfill = IsFulfilledSaleStatus(targetStatus);

                foreach (SaleItem item in items)
                {
                    if (item.Quantity <= 0) continue;

                    if (!wasPending && !wasFulfilled && willReserve)
                    {
                        inventoryRepo.ReserveStockInTransaction(
                            conn, tx, item.ProductId, item.Quantity,
                            existing.InvoiceNumber, "Reserved for pending sale " + existing.InvoiceNumber, userId);
                    }
                    else if (!wasPending && !wasFulfilled && willFulfill)
                    {
                        inventoryRepo.AdjustStockInTransaction(
                            conn, tx, item.ProductId, -item.Quantity,
                            "SALE", existing.InvoiceNumber, "Sale completed " + existing.InvoiceNumber, userId);
                    }
                    else if (wasPending && willFulfill)
                    {
                        inventoryRepo.CommitReservedStockInTransaction(
                            conn, tx, item.ProductId, item.Quantity,
                            existing.InvoiceNumber, "Fulfilled reserved sale " + existing.InvoiceNumber, userId);
                    }
                    else if (wasPending && !willReserve && !willFulfill)
                    {
                        inventoryRepo.ReleaseReservedStockInTransaction(
                            conn, tx, item.ProductId, item.Quantity,
                            existing.InvoiceNumber, "Moved to " + targetStatus + " on " + existing.InvoiceNumber, userId);
                    }
                    else if (wasFulfilled && willReserve)
                    {
                        inventoryRepo.AdjustStockInTransaction(
                            conn, tx, item.ProductId, item.Quantity,
                            "RETURN", existing.InvoiceNumber, "Moved back to pending on " + existing.InvoiceNumber, userId);
                        inventoryRepo.ReserveStockInTransaction(
                            conn, tx, item.ProductId, item.Quantity,
                            existing.InvoiceNumber, "Reserved on status change " + existing.InvoiceNumber, userId);
                    }
                }

                Db.ExecuteNonQuery(
                    "UPDATE dbo.Sales SET OrderStatus = @Status, UpdatedAt = GETDATE() WHERE SaleId = @SaleId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = targetStatus;
                        cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId;
                    },
                    conn,
                    tx,
                    "SaleRepository.UpdateOrderStatusWithStockSync.UpdateStatus");

                return true;
            }, "SaleRepository.UpdateOrderStatusWithStockSync");
        }

        public bool CancelOrRefundSale(int saleId, string newStatus, int? userId)
        {
            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Sale existing = GetById(saleId, conn, tx);
                if (existing == null) return false;

                bool wasReservedOrder = IsPendingReservationStatus(existing.OrderStatus);
                bool wasFulfilledOrder = IsFulfilledSaleStatus(existing.OrderStatus);

                Db.ExecuteNonQuery(
                    "UPDATE dbo.Sales SET OrderStatus = @Status, UpdatedAt = GETDATE() WHERE SaleId = @SaleId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = newStatus;
                        cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId;
                    },
                    conn,
                    tx,
                    "SaleRepository.CancelOrRefundSale.UpdateStatus");

                if (wasReservedOrder || wasFulfilledOrder)
                {
                    IList<SaleItem> items = Db.ExecuteReader(
                        SaleItemSqlEntityMapper.SelectJoinedBase + " WHERE si.SaleId = @SaleId;",
                        new SaleItemSqlEntityMapper().Map,
                        cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                        existingConnection: conn,
                        existingTransaction: tx,
                        operationName: "SaleRepository.CancelOrRefundSale.LoadItems");

                    var inventoryRepo = new InventoryRepository(Db);
                    foreach (SaleItem item in items)
                    {
                        if (item.Quantity <= 0) continue;

                        if (wasReservedOrder)
                        {
                            inventoryRepo.ReleaseReservedStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                item.Quantity,
                                existing.InvoiceNumber,
                                "Reservation released due to " + newStatus + " on " + existing.InvoiceNumber,
                                userId);
                        }
                        else
                        {
                            inventoryRepo.AdjustStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                item.Quantity,
                                "RETURN",
                                existing.InvoiceNumber,
                                "Stock restored due to " + newStatus + " on " + existing.InvoiceNumber,
                                userId);
                        }
                    }
                }

                return true;
            }, "SaleRepository.CancelOrRefundSale");
        }

        private void RecalculateSaleTotalsInTransaction(SqlConnection conn, SqlTransaction tx, int saleId)
        {
            Db.ExecuteNonQuery(
                @"UPDATE s
                  SET SubTotal = ISNULL(agg.SubTotal, 0),
                      DiscountAmount = ISNULL(agg.DiscountAmount, 0),
                      TaxAmount = ISNULL(agg.TaxAmount, 0),
                      TotalAmount = ISNULL(agg.SubTotal - agg.DiscountAmount + agg.TaxAmount, 0),
                      UpdatedAt = GETDATE()
                  FROM dbo.Sales s
                  OUTER APPLY (
                      SELECT
                          SUM(CAST(si.Quantity AS DECIMAL(18,2)) * si.UnitPrice) AS SubTotal,
                          SUM(si.DiscountAmount) AS DiscountAmount,
                          SUM(CASE WHEN (CAST(si.Quantity AS DECIMAL(18,2)) * si.UnitPrice - si.DiscountAmount) > 0
                                   THEN ((CAST(si.Quantity AS DECIMAL(18,2)) * si.UnitPrice - si.DiscountAmount) * si.TaxRate / 100.0)
                                   ELSE 0 END) AS TaxAmount
                      FROM dbo.SalesItems si
                      WHERE si.SaleId = s.SaleId
                  ) agg
                  WHERE s.SaleId = @SaleId;",
                cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                conn,
                tx,
                "SaleRepository.RecalculateSaleTotals");
        }

        public SalesSearchResult GetPagedSummaries(
            string query,
            string orderStatus,
            string paymentStatus,
            string dateFilter,
            int? customerId,
            int pageNumber,
            int pageSize)
        {
            var result = new SalesSearchResult();
            int offset = Math.Max(0, (pageNumber - 1) * pageSize);

            using (SqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                object totalSalesObj = Db.ExecuteScalar(
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE OrderStatus NOT IN (N'Cancelled', N'Refunded');",
                    null, conn, null, "SaleRepository.GetPagedSummaries.TotalSales");
                result.TotalSalesRevenue = Convert.ToDecimal(totalSalesObj);

                object todaySalesObj = Db.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales 
                      WHERE OrderStatus NOT IN (N'Cancelled', N'Refunded')
                        AND CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE);",
                    null, conn, null, "SaleRepository.GetPagedSummaries.TodaySales");
                result.TodaySalesRevenue = Convert.ToDecimal(todaySalesObj);

                object pendingOrdersObj = Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Sales WHERE OrderStatus IN (N'Pending', N'Draft', N'Processing');",
                    null, conn, null, "SaleRepository.GetPagedSummaries.PendingOrders");
                result.PendingOrdersCount = Convert.ToInt32(pendingOrdersObj);

                object completed30dObj = Db.ExecuteScalar(
                    @"SELECT COUNT(*) FROM dbo.Sales 
                      WHERE OrderStatus = N'Completed' 
                        AND SaleDate >= DATEADD(DAY, -30, GETDATE());",
                    null, conn, null, "SaleRepository.GetPagedSummaries.Completed30d");
                result.Completed30dCount = Convert.ToInt32(completed30dObj);

                DateTime? dateFrom = null;
                if (!string.IsNullOrWhiteSpace(dateFilter))
                {
                    int days;
                    if (int.TryParse(dateFilter, out days) && days > 0)
                    {
                        dateFrom = DateTime.Today.AddDays(-days);
                    }
                }

                const string summaryCte = @"
                    WITH SalesAgg AS (
                        SELECT
                            s.SaleId, s.InvoiceNumber, s.CustomerId, s.SaleDate, s.PaymentMethod,
                            s.PaymentStatus, s.OrderStatus, s.SubTotal, s.TaxAmount, s.DiscountAmount,
                            s.TotalAmount, s.DeliveryAddress, s.Notes, s.CreatedBy, s.CreatedAt, s.UpdatedAt,
                            c.CustomerName,
                            u.FullName AS CreatedByName,
                            ISNULL(items.ItemCount, 0) AS ItemCount,
                            ISNULL(pay.TotalPaid, 0) AS PaidAmount
                        FROM dbo.Sales s
                        INNER JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
                        LEFT JOIN dbo.Users u ON u.UserId = s.CreatedBy
                        OUTER APPLY (
                            SELECT COUNT(*) AS ItemCount
                            FROM dbo.SalesItems si
                            WHERE si.SaleId = s.SaleId
                        ) items
                        OUTER APPLY (
                            SELECT SUM(p.AmountPaid) AS TotalPaid
                            FROM dbo.InvoicePayments p
                            WHERE p.SaleId = s.SaleId AND p.Status = N'Success'
                        ) pay
                    )";

                string whereSql = @"
                    WHERE (@CustomerId IS NULL OR s.CustomerId = @CustomerId)
                      AND (@OrderStatus IS NULL OR s.OrderStatus = @OrderStatus)
                      AND (@PaymentStatus IS NULL OR s.PaymentStatus = @PaymentStatus)
                      AND (@DateFrom IS NULL OR s.SaleDate >= @DateFrom)
                      AND (@Pattern IS NULL
                           OR s.InvoiceNumber LIKE @Pattern
                           OR s.CustomerName LIKE @Pattern
                           OR EXISTS (
                               SELECT 1 FROM dbo.SalesItems si2
                               INNER JOIN dbo.Products pr ON pr.ProductId = si2.ProductId
                               WHERE si2.SaleId = s.SaleId AND (pr.ProductName LIKE @Pattern OR pr.Sku LIKE @Pattern)
                           ))";

                result.FilteredCount = Convert.ToInt32(Db.ExecuteScalar(
                    summaryCte + " SELECT COUNT(*) FROM SalesAgg s " + whereSql + ";",
                    cmd => BindSalesFilterParams(cmd, query, orderStatus, paymentStatus, dateFrom, customerId),
                    conn,
                    null,
                    "SaleRepository.GetPagedSummaries.Count"));

                result.Items = Db.ExecuteReader(
                    summaryCte + @"
                    SELECT s.*
                    FROM SalesAgg s " + whereSql + @"
                    ORDER BY s.SaleDate DESC, s.SaleId DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
                    record =>
                    {
                        Sale sale = Mapper.Map(record);
                        sale.ItemCount = record.GetInt32Value("ItemCount");
                        sale.PaidAmount = record.GetDecimalValue("PaidAmount");
                        return sale;
                    },
                    cmd =>
                    {
                        BindSalesFilterParams(cmd, query, orderStatus, paymentStatus, dateFrom, customerId);
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    },
                    existingConnection: conn,
                    operationName: "SaleRepository.GetPagedSummaries.List");
            }

            return result;
        }

        private static void BindSalesFilterParams(
            SqlCommand cmd,
            string query,
            string orderStatus,
            string paymentStatus,
            DateTime? dateFrom,
            int? customerId)
        {
            cmd.AddNullableIntParameter("@CustomerId", customerId);
            cmd.AddNullableStringParameter("@OrderStatus", 30, string.IsNullOrWhiteSpace(orderStatus) ? null : orderStatus.Trim());
            cmd.AddNullableStringParameter("@PaymentStatus", 30, string.IsNullOrWhiteSpace(paymentStatus) ? null : paymentStatus.Trim());
            if (dateFrom.HasValue)
                cmd.Parameters.Add("@DateFrom", SqlDbType.DateTime2).Value = dateFrom.Value;
            else
                cmd.Parameters.Add("@DateFrom", SqlDbType.DateTime2).Value = DBNull.Value;

            string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
            cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
        }
    }

    public sealed class SalesSearchResult
    {
        public decimal TotalSalesRevenue { get; set; }
        public decimal TodaySalesRevenue { get; set; }
        public int PendingOrdersCount { get; set; }
        public int Completed30dCount { get; set; }
        public int FilteredCount { get; set; }
        public IList<Sale> Items { get; set; } = new List<Sale>();
    }
}
