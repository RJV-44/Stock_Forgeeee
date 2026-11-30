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
                     au.FullName AS ApprovedByName
              FROM dbo.Purchases p
              INNER JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
              LEFT JOIN dbo.Users cu ON cu.UserId = p.CreatedBy
              LEFT JOIN dbo.Users au ON au.UserId = p.ApprovedBy";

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
                ApprovedByName = record.GetOptionalString("ApprovedByName")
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

        public Purchase GetByPoNumber(string poNumber)
        {
            if (string.IsNullOrWhiteSpace(poNumber)) return null;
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
            return Db.ExecuteReader(
                PurchaseSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@Status IS NULL OR p.Status = @Status)
                    AND (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                    AND (@Pattern IS NULL
                         OR p.PurchaseOrderNumber LIKE @Pattern
                         OR s.SupplierName LIKE @Pattern)
                  ORDER BY p.OrderDate DESC, p.PurchaseId DESC;",
                Mapper.Map,
                cmd =>
                {
                    cmd.AddNullableStringParameter("@Status", 30, status);
                    cmd.AddNullableIntParameter("@SupplierId", supplierId);
                    string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                },
                operationName: "PurchaseRepository.Search");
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
}
