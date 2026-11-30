using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class PurchaseSqlEntityMapper : ISqlEntityMapper<Purchase>
    {
        internal const string SelectJoinedBase =
            @"SELECT p.PurchaseId, p.PurchaseOrderNumber, p.SupplierId, p.OrderDate, p.ExpectedDeliveryDate,
                     p.Status, p.PaymentStatus, p.SubTotal, p.TaxAmount, p.DiscountAmount, p.TotalAmount,
                     p.DeliveryAddress, p.ShippingMethod, p.Notes, p.CreatedBy, p.ApprovedBy,
                     p.CreatedAt, p.UpdatedAt,
                     s.SupplierName,
                     cu.FullName AS CreatedByName,
                     au.FullName AS ApprovedByName,
                     ISNULL(ic.ItemCount, 0) AS ItemCount,
                     ISNULL(ic.TotalUnitsOrdered, 0) AS TotalUnitsOrdered,
                     ISNULL(ic.RejectedQuantity, 0) AS RejectedQuantity,
                     ISNULL(pay.PaidAmount, 0) AS PaidAmount
              FROM dbo.Purchases p
              INNER JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
              LEFT JOIN dbo.Users cu ON cu.UserId = p.CreatedBy
              LEFT JOIN dbo.Users au ON au.UserId = p.ApprovedBy
              OUTER APPLY (
                  SELECT COUNT(*) AS ItemCount,
                         ISNULL(SUM(pi.Quantity), 0) AS TotalUnitsOrdered,
                         ISNULL(SUM(pi.RejectedQuantity), 0) AS RejectedQuantity
                  FROM dbo.PurchaseItems pi
                  WHERE pi.PurchaseId = p.PurchaseId
              ) ic
              OUTER APPLY (
                  SELECT ISNULL(SUM(pp.AmountPaid), 0) AS PaidAmount
                  FROM dbo.PurchasePayments pp
                  WHERE pp.PurchaseId = p.PurchaseId AND pp.Status = N'Success'
              ) pay";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY p.OrderDate DESC, p.PurchaseId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE p.PurchaseId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Purchases
                         (PurchaseOrderNumber, SupplierId, OrderDate, ExpectedDeliveryDate, Status, PaymentStatus,
                          SubTotal, TaxAmount, DiscountAmount, TotalAmount, DeliveryAddress, ShippingMethod,
                          Notes, CreatedBy, ApprovedBy)
                         VALUES
                         (@PurchaseOrderNumber, @SupplierId, @OrderDate, @ExpectedDeliveryDate, @Status, @PaymentStatus,
                          @SubTotal, @TaxAmount, @DiscountAmount, @TotalAmount, @DeliveryAddress, @ShippingMethod,
                          @Notes, @CreatedBy, @ApprovedBy);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Purchases
                         SET PurchaseOrderNumber = @PurchaseOrderNumber,
                             SupplierId = @SupplierId,
                             OrderDate = @OrderDate,
                             ExpectedDeliveryDate = @ExpectedDeliveryDate,
                             Status = @Status,
                             PaymentStatus = @PaymentStatus,
                             SubTotal = @SubTotal,
                             TaxAmount = @TaxAmount,
                             DiscountAmount = @DiscountAmount,
                             TotalAmount = @TotalAmount,
                             DeliveryAddress = @DeliveryAddress,
                             ShippingMethod = @ShippingMethod,
                             Notes = @Notes,
                             ApprovedBy = @ApprovedBy,
                             UpdatedAt = GETDATE()
                         WHERE PurchaseId = @PurchaseId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Purchases SET Status = N'Cancelled', UpdatedAt = GETDATE() WHERE PurchaseId = @Id;"; }
        }

        public Purchase Map(IDataRecord record)
        {
            return new Purchase
            {
                PurchaseId = record.GetInt32Value("PurchaseId"),
                PurchaseOrderNumber = record.GetStringValue("PurchaseOrderNumber"),
                SupplierId = record.GetInt32Value("SupplierId"),
                OrderDate = record.GetDateTimeValue("OrderDate"),
                ExpectedDeliveryDate = record.GetNullableDateTime("ExpectedDeliveryDate"),
                Status = record.GetStringValue("Status") ?? "Pending",
                PaymentStatus = record.GetStringValue("PaymentStatus") ?? "Unpaid",
                SubTotal = record.GetDecimalValue("SubTotal"),
                TaxAmount = record.GetDecimalValue("TaxAmount"),
                DiscountAmount = record.GetDecimalValue("DiscountAmount"),
                TotalAmount = record.GetDecimalValue("TotalAmount"),
                DeliveryAddress = record.GetStringValue("DeliveryAddress"),
                ShippingMethod = record.GetStringValue("ShippingMethod"),
                Notes = record.GetStringValue("Notes"),
                CreatedBy = record.GetNullableInt32("CreatedBy"),
                ApprovedBy = record.GetNullableInt32("ApprovedBy"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt"),
                SupplierName = record.GetOptionalString("SupplierName"),
                CreatedByName = record.GetOptionalString("CreatedByName"),
                ApprovedByName = record.GetOptionalString("ApprovedByName"),
                ItemCount = record.HasColumn("ItemCount") ? record.GetInt32Value("ItemCount") : 0,
                TotalUnitsOrdered = record.HasColumn("TotalUnitsOrdered") ? record.GetInt32Value("TotalUnitsOrdered") : 0,
                RejectedQuantity = record.HasColumn("RejectedQuantity") ? record.GetInt32Value("RejectedQuantity") : 0,
                PaidAmount = record.HasColumn("PaidAmount") ? record.GetDecimalValue("PaidAmount") : 0m
            };
        }

        public void AddInsertParameters(SqlCommand command, Purchase entity)
        {
            command.Parameters.Add("@PurchaseOrderNumber", SqlDbType.NVarChar, 50).Value = (entity.PurchaseOrderNumber ?? string.Empty).Trim();
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = entity.SupplierId;
            command.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value =
                entity.OrderDate == DateTime.MinValue ? DateTime.Now : entity.OrderDate;
            command.Parameters.Add("@ExpectedDeliveryDate", SqlDbType.DateTime2).Value =
                entity.ExpectedDeliveryDate.HasValue ? (object)entity.ExpectedDeliveryDate.Value : DBNull.Value;
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.Status) ? "Pending" : entity.Status.Trim();
            command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.PaymentStatus) ? "Unpaid" : entity.PaymentStatus.Trim();
            command.AddDecimalParameter("@SubTotal", entity.SubTotal);
            command.AddDecimalParameter("@TaxAmount", entity.TaxAmount);
            command.AddDecimalParameter("@DiscountAmount", entity.DiscountAmount);
            command.AddDecimalParameter("@TotalAmount", entity.TotalAmount);
            command.AddNullableStringParameter("@DeliveryAddress", 255, entity.DeliveryAddress);
            command.AddNullableStringParameter("@ShippingMethod", 50, entity.ShippingMethod);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.AddNullableIntParameter("@CreatedBy", entity.CreatedBy);
            command.AddNullableIntParameter("@ApprovedBy", entity.ApprovedBy);
        }

        public void AddUpdateParameters(SqlCommand command, Purchase entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = entity.PurchaseId;
        }
    }

    public sealed class PurchaseRepository : GenericRepository<Purchase>
    {
        public PurchaseRepository() : base(new PurchaseSqlEntityMapper()) { }
        public PurchaseRepository(DatabaseService db) : base(db, new PurchaseSqlEntityMapper()) { }

        public override IList<Purchase> GetAll()
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return base.GetAll();
        }

        public override Purchase GetById(int id, SqlConnection connection, SqlTransaction transaction)
        {
            if (connection == null) ProcurementSchemaHelper.EnsureSchema(Db);
            return base.GetById(id, connection, transaction);
        }

        public Purchase GetByPoNumber(string poNumber)
        {
            if (string.IsNullOrWhiteSpace(poNumber)) return null;
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteSingle(
                PurchaseSqlEntityMapper.SelectJoinedBase +
                " WHERE LOWER(p.PurchaseOrderNumber) = LOWER(@PONumber);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@PONumber", SqlDbType.NVarChar, 50).Value = poNumber.Trim(),
                operationName: "PurchaseRepository.GetByPoNumber");
        }

        public bool ExistsByPoNumber(string poNumber, int? excludePurchaseId = null)
        {
            if (string.IsNullOrWhiteSpace(poNumber)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Purchases WHERE LOWER(PurchaseOrderNumber) = LOWER(@PONumber) " +
                "AND (@ExcludeId IS NULL OR PurchaseId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@PONumber", SqlDbType.NVarChar, 50).Value = poNumber.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludePurchaseId);
                },
                operationName: "PurchaseRepository.ExistsByPoNumber");
            return Convert.ToInt32(count) > 0;
        }

        public string GenerateNextPoNumber()
        {
            object nextId = Db.ExecuteScalar(
                "SELECT ISNULL(MAX(PurchaseId), 0) + 1 FROM dbo.Purchases;",
                operationName: "PurchaseRepository.GenerateNextPoNumber");
            int seq = Convert.ToInt32(nextId);
            return "PO-" + DateTime.Now.Year + "-" + seq.ToString("D4");
        }

        public IList<Purchase> GetBySupplierId(int supplierId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchaseSqlEntityMapper.SelectJoinedBase +
                " WHERE p.SupplierId = @SupplierId ORDER BY p.OrderDate DESC, p.PurchaseId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId,
                operationName: "PurchaseRepository.GetBySupplierId");
        }

        public override bool Update(Purchase entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (connection == null) ProcurementSchemaHelper.EnsureSchema(Db);
            Purchase existing = GetById(entity.PurchaseId, connection, transaction);
            if (existing != null &&
                (string.Equals(existing.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.Status, "Returned", StringComparison.OrdinalIgnoreCase)))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "A final purchase order cannot be edited.");
            }

            return base.Update(entity, connection, transaction);
        }

        public IList<Purchase> Search(string query = null, string status = null, int? supplierId = null)
        {
            return GetFiltered(query, supplierId, status, null, null, null);
        }

        public IList<Purchase> GetFiltered(
            string query = null,
            int? supplierId = null,
            string status = null,
            string paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchaseSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@Status IS NULL OR p.Status = @Status)
                    AND (@PaymentStatus IS NULL OR p.PaymentStatus = @PaymentStatus)
                    AND (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                    AND (@FromDate IS NULL OR p.OrderDate >= @FromDate)
                    AND (@ToDate IS NULL OR p.OrderDate <= @ToDate)
                    AND (@Pattern IS NULL
                         OR p.PurchaseOrderNumber LIKE @Pattern
                         OR s.SupplierName LIKE @Pattern)
                  ORDER BY p.OrderDate DESC, p.PurchaseId DESC;",
                Mapper.Map,
                cmd => BindPurchaseFilters(cmd, query, supplierId, status, paymentStatus, fromDate, toDate),
                operationName: "PurchaseRepository.GetFiltered");
        }

        public PurchaseSearchResult GetFilteredPaged(
            string query = null,
            int? supplierId = null,
            string status = null,
            string paymentStatus = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            int offset = (pageNumber - 1) * pageSize;

            ProcurementSchemaHelper.EnsureSchema(Db);
            var result = new PurchaseSearchResult();

            const string whereClause = @"
                WHERE (@Status IS NULL OR p.Status = @Status)
                  AND (@PaymentStatus IS NULL OR p.PaymentStatus = @PaymentStatus)
                  AND (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                  AND (@FromDate IS NULL OR p.OrderDate >= @FromDate)
                  AND (@ToDate IS NULL OR p.OrderDate <= @ToDate)
                  AND (@Pattern IS NULL
                       OR p.PurchaseOrderNumber LIKE @Pattern
                       OR s.SupplierName LIKE @Pattern)";

            using (SqlConnection conn = Db.OpenConnection())
            {
                using (var cmd = new SqlCommand(
                    @"SELECT
                          COUNT(*) AS TotalOrders,
                          ISNULL(SUM(CASE WHEN p.Status NOT IN (N'Cancelled', N'Returned') THEN p.TotalAmount ELSE 0 END), 0) AS TotalValue,
                          SUM(CASE WHEN p.Status IN (N'Pending', N'Approved', N'Partially Received') THEN 1 ELSE 0 END) AS PendingCount,
                          SUM(CASE WHEN p.Status = N'Received' THEN 1 ELSE 0 END) AS CompletedCount,
                          ISNULL(SUM(CASE WHEN p.Status NOT IN (N'Cancelled', N'Returned')
                                               AND p.TotalAmount > ISNULL(pay.PaidAmount, 0)
                                          THEN p.TotalAmount - ISNULL(pay.PaidAmount, 0) ELSE 0 END), 0) AS OutstandingPayable
                      FROM dbo.Purchases p
                      INNER JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
                      OUTER APPLY (
                          SELECT ISNULL(SUM(pp.AmountPaid), 0) AS PaidAmount
                          FROM dbo.PurchasePayments pp
                          WHERE pp.PurchaseId = p.PurchaseId AND pp.Status = N'Success'
                      ) pay
                      " + whereClause + ";",
                    conn))
                {
                    BindPurchaseFilters(cmd, query, supplierId, status, paymentStatus, fromDate, toDate);
                    using (SqlDataReader r = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            result.TotalCount = r.GetInt32Value("TotalOrders");
                            result.TotalValue = r.GetDecimalValue("TotalValue");
                            result.PendingCount = r.GetInt32Value("PendingCount");
                            result.CompletedCount = r.GetInt32Value("CompletedCount");
                            result.TotalOutstandingPayable = r.GetDecimalValue("OutstandingPayable");
                        }
                    }
                }

                result.Items = Db.ExecuteReader(
                    PurchaseSqlEntityMapper.SelectJoinedBase + " " + whereClause + @"
                      ORDER BY p.OrderDate DESC, p.PurchaseId DESC
                      OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
                    Mapper.Map,
                    cmd =>
                    {
                        BindPurchaseFilters(cmd, query, supplierId, status, paymentStatus, fromDate, toDate);
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    },
                    existingConnection: conn,
                    operationName: "PurchaseRepository.GetFilteredPaged");
            }

            return result;
        }

        private static void BindPurchaseFilters(
            SqlCommand cmd,
            string query,
            int? supplierId,
            string status,
            string paymentStatus,
            DateTime? fromDate,
            DateTime? toDate)
        {
            cmd.AddNullableStringParameter("@Status", 30, status);
            cmd.AddNullableStringParameter("@PaymentStatus", 30, paymentStatus);
            cmd.AddNullableIntParameter("@SupplierId", supplierId);
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value =
                fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value =
                toDate.HasValue ? (object)toDate.Value.Date.AddDays(1).AddTicks(-1) : DBNull.Value;
            string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
            cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
        }

        public int CreatePurchaseWithItems(Purchase purchase, IList<PurchaseItem> items)
        {
            if (purchase == null) throw new ArgumentNullException("purchase");
            if (string.IsNullOrWhiteSpace(purchase.PurchaseOrderNumber))
                purchase.PurchaseOrderNumber = GenerateNextPoNumber();

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                if (items != null && items.Count > 0)
                {
                    var productIds = new List<int>();
                    foreach (PurchaseItem item in items)
                        productIds.Add(item.ProductId);

                    if (!new ProductRepository(Db).AreAllProductsActive(productIds, conn, tx))
                    {
                        throw new DataAccessException(
                            DataAccessErrorKind.Validation,
                            "Inactive or deleted products cannot be added to a purchase order.");
                    }
                }

                int purchaseId = base.Add(purchase, conn, tx);
                var itemRepo = new PurchaseItemRepository(Db);

                if (items != null)
                {
                    foreach (PurchaseItem item in items)
                    {
                        item.PurchaseId = purchaseId;
                        itemRepo.Add(item, conn, tx);
                    }
                }

                return purchaseId;
            }, "PurchaseRepository.CreatePurchaseWithItems");
        }

        public bool UpdatePurchaseWithItems(Purchase purchase, IList<PurchaseItem> items)
        {
            if (purchase == null) throw new ArgumentNullException("purchase");

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Purchase existing = GetById(purchase.PurchaseId, conn, tx);
                if (existing != null &&
                    (string.Equals(existing.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(existing.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(existing.Status, "Returned", StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "A final purchase order cannot be edited.");
                }

                if (items != null && items.Count > 0)
                {
                    var productIds = new List<int>();
                    foreach (PurchaseItem item in items)
                        productIds.Add(item.ProductId);

                    if (!new ProductRepository(Db).AreAllProductsActive(productIds, conn, tx))
                    {
                        throw new DataAccessException(
                            DataAccessErrorKind.Validation,
                            "Inactive or deleted products cannot be included in a purchase order.");
                    }
                }

                bool updated = base.Update(purchase, conn, tx);
                if (!updated) return false;

                if (items != null)
                {
                    Db.ExecuteNonQuery(
                        "DELETE FROM dbo.PurchaseItems WHERE PurchaseId = @PurchaseId;",
                        cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchase.PurchaseId,
                        conn,
                        tx,
                        "PurchaseRepository.UpdatePurchaseWithItems.ClearItems");

                    var itemRepo = new PurchaseItemRepository(Db);
                    foreach (PurchaseItem item in items)
                    {
                        item.PurchaseId = purchase.PurchaseId;
                        itemRepo.Add(item, conn, tx);
                    }
                }

                return true;
            }, "PurchaseRepository.UpdatePurchaseWithItems");
        }

        public bool UpdateStatus(int purchaseId, string status, int? approvedBy = null)
        {
            Purchase existing = GetById(purchaseId);
            if (existing != null &&
                (string.Equals(existing.Status, "Received", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.Status, "Returned", StringComparison.OrdinalIgnoreCase)))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "A final purchase status cannot be changed.");
            }

            int affected = Db.ExecuteNonQuery(
                @"UPDATE dbo.Purchases
                  SET Status = @Status,
                      ApprovedBy = COALESCE(@ApprovedBy, ApprovedBy),
                      UpdatedAt = GETDATE()
                  WHERE PurchaseId = @PurchaseId;",
                cmd =>
                {
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                    cmd.AddNullableIntParameter("@ApprovedBy", approvedBy);
                    cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchaseId;
                },
                operationName: "PurchaseRepository.UpdateStatus");
            return affected > 0;
        }
    }

    public sealed class PurchaseSearchResult
    {
        public int TotalCount { get; set; }
        public decimal TotalValue { get; set; }
        public int PendingCount { get; set; }
        public int CompletedCount { get; set; }
        public decimal TotalOutstandingPayable { get; set; }
        public IList<Purchase> Items { get; set; } = new List<Purchase>();
    }
}
