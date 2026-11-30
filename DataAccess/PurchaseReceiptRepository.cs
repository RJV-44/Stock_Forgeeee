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
                     r.Notes, r.TotalReceivedQty, r.GoodQuantity, r.DamagedQuantity, r.RejectedQuantity, r.CreatedAt,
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
                         (PurchaseId, ReceiptNumber, ReceiptDate, ReceivedBy, Notes, TotalReceivedQty, GoodQuantity, DamagedQuantity, RejectedQuantity)
                         VALUES
                         (@PurchaseId, @ReceiptNumber, @ReceiptDate, @ReceivedBy, @Notes, @TotalReceivedQty, @GoodQuantity, @DamagedQuantity, @RejectedQuantity);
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
                RejectedQuantity = record.HasColumn("RejectedQuantity") ? record.GetInt32Value("RejectedQuantity") : 0,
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
            command.Parameters.Add("@RejectedQuantity", SqlDbType.Int).Value = entity.RejectedQuantity;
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
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchaseReceiptSqlEntityMapper.SelectJoinedBase +
                " WHERE r.PurchaseId = @PurchaseId ORDER BY r.ReceiptDate DESC, r.ReceiptId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchaseId,
                operationName: "PurchaseReceiptRepository.GetByPurchaseId");
        }

        public IList<PurchaseReceiptItem> GetItemsByReceiptId(int receiptId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                @"SELECT ri.ReceiptItemId, ri.ReceiptId, ri.PurchaseItemId, ri.ProductId,
                         ri.QuantityReceived, ri.Condition, ri.RejectionReason, p.SKU, p.ProductName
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
                    RejectionReason = record.GetOptionalString("RejectionReason"),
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
        /// Records a goods receipt note (GRN), separates Good, Damaged, and Rejected line quantities,
        /// updates PurchaseItems.ReceivedQuantity (Good + Damaged) and PurchaseItems.RejectedQuantity (Rejected),
        /// updates Purchase status, and increases sellable inventory ONLY for items in Good condition
        /// within a single database transaction.
        /// </summary>
        public int RecordGoodsReceipt(PurchaseReceipt receipt, IList<PurchaseReceiptItem> items, int? userId)
        {
            if (receipt == null) throw new ArgumentNullException("receipt");
            ProcurementSchemaHelper.EnsureSchema(Db);
            if (string.IsNullOrWhiteSpace(receipt.ReceiptNumber))
                receipt.ReceiptNumber = GenerateNextReceiptNumber();

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                int totalQty = 0;
                int goodQty = 0;
                int damagedQty = 0;
                int rejectedQty = 0;
                var totalAttemptedPerItem = new Dictionary<int, int>();

                if (items != null)
                {
                    foreach (PurchaseReceiptItem item in items)
                    {
                        if (item.QuantityReceived <= 0) continue;
                        totalQty += item.QuantityReceived;
                        string cond = string.IsNullOrWhiteSpace(item.Condition) ? "Good" : item.Condition.Trim();
                        if (string.Equals(cond, "Good", StringComparison.OrdinalIgnoreCase))
                            goodQty += item.QuantityReceived;
                        else if (string.Equals(cond, "Rejected", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(cond, "Defective", StringComparison.OrdinalIgnoreCase))
                            rejectedQty += item.QuantityReceived;
                        else
                            damagedQty += item.QuantityReceived;

                        int prevSum;
                        totalAttemptedPerItem.TryGetValue(item.PurchaseItemId, out prevSum);
                        totalAttemptedPerItem[item.PurchaseItemId] = prevSum + item.QuantityReceived;
                    }
                }

                if (totalQty <= 0)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Please enter at least one received, damaged, or rejected quantity greater than zero.");
                }

                receipt.TotalReceivedQty = totalQty;
                receipt.GoodQuantity = goodQty;
                receipt.DamagedQuantity = damagedQty;
                receipt.RejectedQuantity = rejectedQty;

                int receiptId = base.Add(receipt, conn, tx);
                var inventoryRepo = new InventoryRepository(Db);
                var purchaseItemRepo = new PurchaseItemRepository(Db);

                foreach (KeyValuePair<int, int> pair in totalAttemptedPerItem)
                {
                    PurchaseItem poLine = purchaseItemRepo.GetById(pair.Key, conn, tx);
                    if (poLine == null || poLine.PurchaseId != receipt.PurchaseId)
                    {
                        throw new DataAccessException(
                            DataAccessErrorKind.Validation,
                            "A receipt line is not associated with this purchase order.");
                    }

                    int remaining = poLine.Quantity - poLine.ReceivedQuantity;
                    if (pair.Value > remaining)
                    {
                        throw new DataAccessException(
                            DataAccessErrorKind.Validation,
                            "Combined good, damaged, and rejected quantity (" + pair.Value +
                            ") exceeds the open quantity (" + remaining + ") for " +
                            (poLine.ProductName ?? "the product") + ".");
                    }
                }

                if (items != null)
                {
                    foreach (PurchaseReceiptItem item in items)
                    {
                        if (item.QuantityReceived <= 0) continue;

                        PurchaseItem purchaseItem = purchaseItemRepo.GetById(item.PurchaseItemId, conn, tx);
                        if (purchaseItem.ProductId != item.ProductId)
                        {
                            throw new DataAccessException(
                                DataAccessErrorKind.Validation,
                                "A receipt line does not match the purchase-order product.");
                        }

                        string condition = string.IsNullOrWhiteSpace(item.Condition) ? "Good" : item.Condition.Trim();
                        bool isGood = string.Equals(condition, "Good", StringComparison.OrdinalIgnoreCase);
                        bool isRejected = string.Equals(condition, "Rejected", StringComparison.OrdinalIgnoreCase) ||
                                          string.Equals(condition, "Defective", StringComparison.OrdinalIgnoreCase);

                        if (isRejected && string.IsNullOrWhiteSpace(item.RejectionReason))
                            item.RejectionReason = "Rejected during receiving inspection";

                        Db.ExecuteNonQuery(
                            @"INSERT INTO dbo.PurchaseReceiptItems
                              (ReceiptId, PurchaseItemId, ProductId, QuantityReceived, Condition, RejectionReason)
                              VALUES (@ReceiptId, @PurchaseItemId, @ProductId, @QuantityReceived, @Condition, @RejectionReason);",
                            cmd =>
                            {
                                cmd.Parameters.Add("@ReceiptId", SqlDbType.Int).Value = receiptId;
                                cmd.Parameters.Add("@PurchaseItemId", SqlDbType.Int).Value = item.PurchaseItemId;
                                cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                cmd.Parameters.Add("@QuantityReceived", SqlDbType.Int).Value = item.QuantityReceived;
                                cmd.Parameters.Add("@Condition", SqlDbType.NVarChar, 30).Value = condition;
                                cmd.AddNullableStringParameter("@RejectionReason", 255, item.RejectionReason);
                            },
                            conn,
                            tx,
                            "PurchaseReceiptRepository.RecordGoodsReceipt.InsertItem");

                        if (isRejected)
                        {
                            Db.ExecuteNonQuery(
                                @"UPDATE dbo.PurchaseItems
                                  SET RejectedQuantity = RejectedQuantity + @Qty
                                  WHERE PurchaseItemId = @PurchaseItemId;",
                                cmd =>
                                {
                                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = item.QuantityReceived;
                                    cmd.Parameters.Add("@PurchaseItemId", SqlDbType.Int).Value = item.PurchaseItemId;
                                },
                                conn,
                                tx,
                                "PurchaseReceiptRepository.RecordGoodsReceipt.UpdateRejectedQty");
                        }
                        else
                        {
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
                        }

                        if (isGood)
                        {
                            inventoryRepo.AdjustStockInTransaction(
                                conn,
                                tx,
                                item.ProductId,
                                item.QuantityReceived,
                                "PURCHASE RECV",
                                receipt.ReceiptNumber,
                                "Goods received (Good) via " + receipt.ReceiptNumber,
                                userId);
                        }
                    }
                }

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

                Db.ExecuteNonQuery(
                    @"INSERT INTO dbo.Notifications (UserId, Title, Message, Type, IsRead, ActionUrl)
                      VALUES (@UserId, @Title, @Message, N'Purchase', 0, @ActionUrl);",
                    cmd =>
                    {
                        cmd.AddNullableIntParameter("@UserId", userId);
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = "Goods Receipt " + receipt.ReceiptNumber;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value =
                            "GRN " + receipt.ReceiptNumber + " recorded: " + goodQty + " good, " +
                            damagedQty + " damaged, " + rejectedQty + " rejected.";
                        cmd.Parameters.Add("@ActionUrl", SqlDbType.NVarChar, 255).Value =
                            "~/Purchases/PurchaseOrderDetails.aspx?id=" + receipt.PurchaseId;
                    },
                    conn,
                    tx,
                    "PurchaseReceiptRepository.RecordGoodsReceipt.Notify");

                return receiptId;
            }, "PurchaseReceiptRepository.RecordGoodsReceipt");
        }
    }
}
