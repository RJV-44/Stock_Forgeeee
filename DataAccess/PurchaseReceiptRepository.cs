using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class PurchaseReceiptSqlEntityMapper : ISqlEntityMapper<PurchaseReceipt>
    {
        internal const string SelectJoinedBase =
            @"SELECT r.ReceiptId, r.PurchaseId, r.ReceiptNumber, r.ReceiptDate, r.ReceivedBy,
                     r.Notes, r.TotalReceivedQty, r.GoodQuantity, r.DamagedQuantity, r.CreatedAt,
                     p.PurchaseOrderNumber
              FROM dbo.PurchaseReceipts r
              INNER JOIN dbo.Purchases p ON p.PurchaseId = r.PurchaseId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY r.ReceiptDate DESC, r.ReceiptId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE r.ReceiptId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.PurchaseReceipts
                         (PurchaseId, ReceiptNumber, ReceiptDate, ReceivedBy, Notes, TotalReceivedQty, GoodQuantity, DamagedQuantity)
                         VALUES
                         (@PurchaseId, @ReceiptNumber, @ReceiptDate, @ReceivedBy, @Notes, @TotalReceivedQty, @GoodQuantity, @DamagedQuantity);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.PurchaseReceipts
                         SET ReceiptDate = @ReceiptDate,
                             ReceivedBy = @ReceivedBy,
                             Notes = @Notes
                         WHERE ReceiptId = @ReceiptId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.PurchaseReceipts WHERE ReceiptId = @Id;"; }
        }

        public PurchaseReceipt Map(IDataRecord record)
        {
            return new PurchaseReceipt
            {
                ReceiptId = record.GetInt32Value("ReceiptId"),
                PurchaseId = record.GetInt32Value("PurchaseId"),
                ReceiptNumber = record.GetStringValue("ReceiptNumber"),
                ReceiptDate = record.GetDateTimeValue("ReceiptDate"),
                ReceivedBy = record.GetStringValue("ReceivedBy"),
                Notes = record.GetStringValue("Notes"),
                TotalReceivedQty = record.GetInt32Value("TotalReceivedQty"),
                GoodQuantity = record.GetInt32Value("GoodQuantity"),
                DamagedQuantity = record.GetInt32Value("DamagedQuantity"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                PurchaseOrderNumber = record.GetOptionalString("PurchaseOrderNumber")
            };
        }

        public void AddInsertParameters(SqlCommand command, PurchaseReceipt entity)
        {
            command.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = entity.PurchaseId;
            command.Parameters.Add("@ReceiptNumber", SqlDbType.NVarChar, 50).Value = (entity.ReceiptNumber ?? string.Empty).Trim();
            command.Parameters.Add("@ReceiptDate", SqlDbType.DateTime2).Value =
                entity.ReceiptDate == DateTime.MinValue ? DateTime.Now : entity.ReceiptDate;
            command.AddNullableStringParameter("@ReceivedBy", 100, entity.ReceivedBy);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.Parameters.Add("@TotalReceivedQty", SqlDbType.Int).Value = entity.TotalReceivedQty;
            command.Parameters.Add("@GoodQuantity", SqlDbType.Int).Value = entity.GoodQuantity;
            command.Parameters.Add("@DamagedQuantity", SqlDbType.Int).Value = entity.DamagedQuantity;
        }

        public void AddUpdateParameters(SqlCommand command, PurchaseReceipt entity)
        {
            command.Parameters.Add("@ReceiptDate", SqlDbType.DateTime2).Value =
                entity.ReceiptDate == DateTime.MinValue ? DateTime.Now : entity.ReceiptDate;
            command.AddNullableStringParameter("@ReceivedBy", 100, entity.ReceivedBy);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.Parameters.Add("@ReceiptId", SqlDbType.Int).Value = entity.ReceiptId;
        }
    }

    public sealed class PurchaseReceiptRepository : GenericRepository<PurchaseReceipt>
    {
        public PurchaseReceiptRepository() : base(new PurchaseReceiptSqlEntityMapper()) { }
        public PurchaseReceiptRepository(DatabaseService db) : base(db, new PurchaseReceiptSqlEntityMapper()) { }

        public IList<PurchaseReceipt> GetByPurchaseId(int purchaseId)
        {
            return Db.ExecuteReader(
                PurchaseReceiptSqlEntityMapper.SelectJoinedBase +
                " WHERE r.PurchaseId = @PurchaseId ORDER BY r.ReceiptDate DESC, r.ReceiptId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchaseId,
                operationName: "PurchaseReceiptRepository.GetByPurchaseId");
        }

        public IList<PurchaseReceiptItem> GetItemsByReceiptId(int receiptId)
        {
            return Db.ExecuteReader(
                @"SELECT ri.ReceiptItemId, ri.ReceiptId, ri.PurchaseItemId, ri.ProductId,
                         ri.QuantityReceived, ri.Condition, p.SKU, p.ProductName
                  FROM dbo.PurchaseReceiptItems ri
                  INNER JOIN dbo.Products p ON p.ProductId = ri.ProductId
                  WHERE ri.ReceiptId = @ReceiptId
                  ORDER BY ri.ReceiptItemId;",
                record => new PurchaseReceiptItem
                {
                    ReceiptItemId = record.GetInt32Value("ReceiptItemId"),
                    ReceiptId = record.GetInt32Value("ReceiptId"),
                    PurchaseItemId = record.GetInt32Value("PurchaseItemId"),
                    ProductId = record.GetInt32Value("ProductId"),
                    QuantityReceived = record.GetInt32Value("QuantityReceived"),
                    Condition = record.GetStringValue("Condition") ?? "Good",
                    Sku = record.GetOptionalString("SKU"),
                    ProductName = record.GetOptionalString("ProductName")
                },
                cmd => cmd.Parameters.Add("@ReceiptId", SqlDbType.Int).Value = receiptId,
                operationName: "PurchaseReceiptRepository.GetItemsByReceiptId");
        }

        public string GenerateNextReceiptNumber()
        {
            object nextId = Db.ExecuteScalar(
                "SELECT ISNULL(MAX(ReceiptId), 0) + 1 FROM dbo.PurchaseReceipts;",
                operationName: "PurchaseReceiptRepository.GenerateNextReceiptNumber");
            return "GRN-" + DateTime.Now.Year + "-" + Convert.ToInt32(nextId).ToString("D4");
        }

        /// <summary>
        /// Records a goods receipt note (GRN), receipt line items, updates PurchaseItems.ReceivedQuantity,
        /// updates Purchase status, and increases sellable inventory ONLY for items in Good condition
        /// within a single database transaction.
        /// </summary>
        public int RecordGoodsReceipt(PurchaseReceipt receipt, IList<PurchaseReceiptItem> items, int? userId)
        {
            if (receipt == null) throw new ArgumentNullException("receipt");
            if (string.IsNullOrWhiteSpace(receipt.ReceiptNumber))
                receipt.ReceiptNumber = GenerateNextReceiptNumber();

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                int totalQty = 0;
                int goodQty = 0;
                int damagedQty = 0;

                if (items != null)
                {
                    foreach (PurchaseReceiptItem item in items)
                    {
                        if (item.QuantityReceived <= 0) continue;
                        totalQty += item.QuantityReceived;
                        if (string.Equals(item.Condition, "Good", StringComparison.OrdinalIgnoreCase))
                            goodQty += item.QuantityReceived;
                        else
                            damagedQty += item.QuantityReceived;
                    }
                }

                receipt.TotalReceivedQty = totalQty;
                receipt.GoodQuantity = goodQty;
                receipt.DamagedQuantity = damagedQty;

                int receiptId = base.Add(receipt, conn, tx);
                var inventoryRepo = new InventoryRepository(Db);

                if (items != null)
                {
                    foreach (PurchaseReceiptItem item in items)
                    {
                        if (item.QuantityReceived <= 0) continue;

                        PurchaseItem purchaseItem = new PurchaseItemRepository(Db).GetById(item.PurchaseItemId, conn, tx);
                        if (purchaseItem == null || purchaseItem.PurchaseId != receipt.PurchaseId)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "A receipt line is not associated with this purchase order.");
                        }
                        if (purchaseItem.ProductId != item.ProductId)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "A receipt line does not match the purchase-order product.");
                        }
                        int remaining = purchaseItem.Quantity - purchaseItem.ReceivedQuantity;
                        if (item.QuantityReceived > remaining)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "Received quantity exceeds the open quantity for " + (purchaseItem.ProductName ?? "the product") + ".");
                        }

                        string condition = string.IsNullOrWhiteSpace(item.Condition) ? "Good" : item.Condition.Trim();

                        Db.ExecuteNonQuery(
                            @"INSERT INTO dbo.PurchaseReceiptItems
                              (ReceiptId, PurchaseItemId, ProductId, QuantityReceived, Condition)
                              VALUES (@ReceiptId, @PurchaseItemId, @ProductId, @QuantityReceived, @Condition);",
                            cmd =>
                            {
                                cmd.Parameters.Add("@ReceiptId", SqlDbType.Int).Value = receiptId;
                                cmd.Parameters.Add("@PurchaseItemId", SqlDbType.Int).Value = item.PurchaseItemId;
                                cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                cmd.Parameters.Add("@QuantityReceived", SqlDbType.Int).Value = item.QuantityReceived;
                                cmd.Parameters.Add("@Condition", SqlDbType.NVarChar, 30).Value = condition;
                            },
                            conn,
                            tx,
                            "PurchaseReceiptRepository.RecordGoodsReceipt.InsertItem");

                        Db.ExecuteNonQuery(
                            @"UPDATE dbo.PurchaseItems
                              SET ReceivedQuantity = ReceivedQuantity + @Qty
                              WHERE PurchaseItemId = @PurchaseItemId;",
                            cmd =>
                            {
                                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = item.QuantityReceived;
                                cmd.Parameters.Add("@PurchaseItemId", SqlDbType.Int).Value = item.PurchaseItemId;
                            },
                            conn,
                            tx,
                            "PurchaseReceiptRepository.RecordGoodsReceipt.UpdatePurchaseItem");

                        if (string.Equals(condition, "Good", StringComparison.OrdinalIgnoreCase))
                        {
                            inventoryRepo.AdjustStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                item.QuantityReceived,
                                "PURCHASE RECV",
                                receipt.ReceiptNumber,
                                "Goods received via " + receipt.ReceiptNumber,
                                userId);
                        }
                    }
                }

                // Determine whether PO is fully received or partially received
                object openCountObj = Db.ExecuteScalar(
                    @"SELECT COUNT(*) FROM dbo.PurchaseItems
                      WHERE PurchaseId = @PurchaseId AND ReceivedQuantity < Quantity;",
                    cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = receipt.PurchaseId,
                    conn,
                    tx,
                    "PurchaseReceiptRepository.RecordGoodsReceipt.CheckOpenItems");

                int openItems = Convert.ToInt32(openCountObj);
                string newStatus = openItems == 0 ? "Received" : "Partially Received";

                Db.ExecuteNonQuery(
                    @"UPDATE dbo.Purchases SET Status = @Status, UpdatedAt = GETDATE() WHERE PurchaseId = @PurchaseId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = newStatus;
                        cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = receipt.PurchaseId;
                    },
                    conn,
                    tx,
                    "PurchaseReceiptRepository.RecordGoodsReceipt.UpdatePurchaseStatus");

                return receiptId;
            }, "PurchaseReceiptRepository.RecordGoodsReceipt");
        }
    }
}
