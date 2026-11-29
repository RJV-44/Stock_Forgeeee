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

        /// <summary>
        /// Creates a sale header, line items, optional initial payment, and deducts inventory
        /// (when OrderStatus is Confirmed/Completed) within one atomic SQL transaction.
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
                int saleId = base.Add(sale, conn, tx);
                var saleItemRepo = new SaleItemRepository(Db);
                var inventoryRepo = new InventoryRepository(Db);

                bool deductStock = !string.Equals(sale.OrderStatus, "Draft", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(sale.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase);

                if (items != null)
                {
                    foreach (SaleItem item in items)
                    {
                        item.SaleId = saleId;
                        saleItemRepo.Add(item, conn, tx);

                        if (deductStock && item.Quantity > 0)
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

        public bool CancelOrRefundSale(int saleId, string newStatus, int? userId)
        {
            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Sale existing = GetById(saleId, conn, tx);
                if (existing == null) return false;

                bool wasActiveOrder =
                    !string.Equals(existing.OrderStatus, "Draft", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(existing.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(existing.OrderStatus, "Refunded", StringComparison.OrdinalIgnoreCase);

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

                if (wasActiveOrder)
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
                        if (item.Quantity > 0)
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
    }
}
