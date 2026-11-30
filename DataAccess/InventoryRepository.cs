using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class InventorySqlEntityMapper : ISqlEntityMapper<InventoryItem>
    {
        internal const string SelectJoinedBase =
            @"SELECT i.InventoryId, i.ProductId, i.QuantityInStock, i.ReservedQuantity,
                     i.AvailableQuantity, i.LastStockTakeDate, i.UpdatedAt,
                     p.SKU, p.ProductName, p.UnitOfMeasure, p.ReorderLevel, p.MaxStock,
                     p.UnitPrice, p.CostPrice, p.IsActive AS ProductIsActive,
                     c.CategoryName
              FROM dbo.Inventory i
              INNER JOIN dbo.Products p ON p.ProductId = i.ProductId
              LEFT JOIN dbo.Categories c ON c.CategoryId = p.CategoryId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY p.ProductName;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE i.InventoryId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Inventory (ProductId, QuantityInStock, ReservedQuantity, LastStockTakeDate, UpdatedAt)
                         VALUES (@ProductId, @QuantityInStock, @ReservedQuantity, @LastStockTakeDate, GETDATE());
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Inventory
                         SET QuantityInStock = @QuantityInStock,
                             ReservedQuantity = @ReservedQuantity,
                             LastStockTakeDate = @LastStockTakeDate,
                             UpdatedAt = GETDATE()
                         WHERE InventoryId = @InventoryId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.Inventory WHERE InventoryId = @Id;"; }
        }

        public InventoryItem Map(IDataRecord record)
        {
            return new InventoryItem
            {
                InventoryId = record.GetInt32Value("InventoryId"),
                ProductId = record.GetInt32Value("ProductId"),
                QuantityInStock = record.GetInt32Value("QuantityInStock"),
                ReservedQuantity = record.GetInt32Value("ReservedQuantity"),
                AvailableQuantity = record.GetInt32Value("AvailableQuantity"),
                LastStockTakeDate = record.GetNullableDateTime("LastStockTakeDate"),
                UpdatedAt = record.GetDateTimeValue("UpdatedAt"),
                Sku = record.GetOptionalString("SKU"),
                ProductName = record.GetOptionalString("ProductName"),
                CategoryName = record.GetOptionalString("CategoryName"),
                UnitOfMeasure = record.GetOptionalString("UnitOfMeasure"),
                ReorderLevel = record.HasColumn("ReorderLevel") ? record.GetInt32Value("ReorderLevel") : 0,
                MaxStock = record.HasColumn("MaxStock") ? record.GetInt32Value("MaxStock", 100) : 100,
                UnitPrice = record.HasColumn("UnitPrice") ? record.GetDecimalValue("UnitPrice") : 0m,
                CostPrice = record.HasColumn("CostPrice") ? record.GetDecimalValue("CostPrice") : 0m,
                ProductIsActive = !record.HasColumn("ProductIsActive") || record.GetBooleanValue("ProductIsActive", true)
            };
        }

        public void AddInsertParameters(SqlCommand command, InventoryItem entity)
        {
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = entity.ProductId;
            command.Parameters.Add("@QuantityInStock", SqlDbType.Int).Value = entity.QuantityInStock;
            command.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = entity.ReservedQuantity;
            command.Parameters.Add("@LastStockTakeDate", SqlDbType.DateTime2).Value =
                entity.LastStockTakeDate.HasValue ? (object)entity.LastStockTakeDate.Value : DBNull.Value;
        }

        public void AddUpdateParameters(SqlCommand command, InventoryItem entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@InventoryId", SqlDbType.Int).Value = entity.InventoryId;
        }
    }

    public sealed class InventoryRepository : GenericRepository<InventoryItem>
    {
        public InventoryRepository() : base(new InventorySqlEntityMapper()) { }
        public InventoryRepository(DatabaseService db) : base(db, new InventorySqlEntityMapper()) { }

        public InventoryItem GetByProductId(int productId, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            return Db.ExecuteSingle(
                InventorySqlEntityMapper.SelectJoinedBase + " WHERE i.ProductId = @ProductId;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId,
                connection,
                transaction,
                "InventoryRepository.GetByProductId");
        }

        public IList<InventoryItem> GetLowStockItems()
        {
            return Db.ExecuteReader(
                InventorySqlEntityMapper.SelectJoinedBase +
                " WHERE p.IsActive = 1 AND i.QuantityInStock <= p.ReorderLevel ORDER BY i.QuantityInStock ASC, p.ProductName;",
                Mapper.Map,
                operationName: "InventoryRepository.GetLowStockItems");
        }

        /// <summary>
        /// Atomically updates dbo.Inventory, inserts a dbo.InventoryTransactions ledger row,
        /// and raises a low-stock notification if stock falls to or below the reorder threshold.
        /// Prevents stock from going negative.
        /// </summary>
        public int AdjustStock(
            int productId,
            int quantityDelta,
            string transactionType,
            string referenceNumber,
            string notes,
            int? userId,
            bool updateLastStockTake = false)
        {
            if (quantityDelta == 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Adjustment quantity must be non-zero.");
            }

            return Db.ExecuteInTransaction((conn, tx) =>
                AdjustStockInTransaction(
                    conn, tx, productId, quantityDelta, transactionType,
                    referenceNumber, notes, userId, updateLastStockTake),
                "InventoryRepository.AdjustStock");
        }

        internal int AdjustStockInTransaction(
            SqlConnection conn,
            SqlTransaction tx,
            int productId,
            int quantityDelta,
            string transactionType,
            string referenceNumber,
            string notes,
            int? userId,
            bool updateLastStockTake = false,
            bool allowUsingReserved = false)
        {
            InventoryItem current = GetByProductId(productId, conn, tx);
            if (current == null)
            {
                if (quantityDelta < 0)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Insufficient stock: no inventory record exists for this product.");
                }

                Db.ExecuteNonQuery(
                    @"INSERT INTO dbo.Inventory (ProductId, QuantityInStock, ReservedQuantity, LastStockTakeDate, UpdatedAt)
                      VALUES (@ProductId, @Qty, 0, @StockTakeDate, GETDATE());",
                    cmd =>
                    {
                        cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                        cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = quantityDelta;
                        cmd.Parameters.Add("@StockTakeDate", SqlDbType.DateTime2).Value =
                            updateLastStockTake ? (object)DateTime.Now : DBNull.Value;
                    },
                    conn,
                    tx,
                    "InventoryRepository.AdjustStock.CreateInventory");
            }
            else
            {
                int newQty = current.QuantityInStock + quantityDelta;
                if (newQty < 0)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Stock adjustment rejected: resulting stock cannot be negative (On Hand: " +
                        current.QuantityInStock + ").");
                }

                if (!allowUsingReserved && quantityDelta < 0 && newQty < current.ReservedQuantity)
                {
                    int available = Math.Max(0, current.QuantityInStock - current.ReservedQuantity);
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Stock adjustment rejected: cannot reduce on-hand stock (" + newQty +
                        ") below reserved quantity (" + current.ReservedQuantity +
                        "). Available to adjust/sell: " + available + ".");
                }

                Db.ExecuteNonQuery(
                    @"UPDATE dbo.Inventory
                      SET QuantityInStock = @NewQty,
                          LastStockTakeDate = CASE WHEN @UpdateTake = 1 THEN GETDATE() ELSE LastStockTakeDate END,
                          UpdatedAt = GETDATE()
                      WHERE ProductId = @ProductId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@NewQty", SqlDbType.Int).Value = newQty;
                        cmd.Parameters.Add("@UpdateTake", SqlDbType.Bit).Value = updateLastStockTake;
                        cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    },
                    conn,
                    tx,
                    "InventoryRepository.AdjustStock.UpdateInventory");

                int availableAfter = newQty - current.ReservedQuantity;
                if (availableAfter <= current.ReorderLevel && quantityDelta < 0)
                {
                    Db.ExecuteNonQuery(
                        @"INSERT INTO dbo.Notifications (UserId, Title, Message, Type, IsRead, ActionUrl)
                          VALUES (@UserId, @Title, @Message, N'Low Stock', 0, N'~/Inventory/StockOverview.aspx');",
                        cmd =>
                        {
                            cmd.AddNullableIntParameter("@UserId", userId);
                            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = "Low Stock Alert";
                            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value =
                                (current.ProductName ?? ("Product #" + productId)) +
                                " available stock is now " + availableAfter + " (on hand: " + newQty +
                                ", reorder level: " + current.ReorderLevel + ").";
                        },
                        conn,
                        tx,
                        "InventoryRepository.AdjustStock.LowStockNotification");
                }
            }

            return InsertTransactionInTransaction(
                conn,
                tx,
                productId,
                quantityDelta,
                string.IsNullOrWhiteSpace(transactionType) ? "ADJUSTMENT" : transactionType.Trim(),
                referenceNumber,
                notes,
                userId);
        }

        public int ReserveStock(
            int productId,
            int quantity,
            string referenceNumber,
            string notes,
            int? userId)
        {
            return Db.ExecuteInTransaction((conn, tx) =>
                ReserveStockInTransaction(conn, tx, productId, quantity, referenceNumber, notes, userId),
                "InventoryRepository.ReserveStock");
        }

        internal int ReserveStockInTransaction(
            SqlConnection conn,
            SqlTransaction tx,
            int productId,
            int quantity,
            string referenceNumber,
            string notes,
            int? userId)
        {
            if (quantity <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Reservation quantity must be greater than zero.");
            }

            InventoryItem current = GetByProductId(productId, conn, tx);
            if (current == null)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Cannot reserve stock: no inventory record exists for this product.");
            }

            int available = current.QuantityInStock - current.ReservedQuantity;
            if (available < quantity)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Insufficient available stock for " + (current.ProductName ?? ("Product #" + productId)) +
                    ". Requested: " + quantity + ", Available: " + Math.Max(0, available) +
                    " (On Hand: " + current.QuantityInStock + ", Reserved: " + current.ReservedQuantity + ").");
            }

            Db.ExecuteNonQuery(
                @"UPDATE dbo.Inventory
                  SET ReservedQuantity = ReservedQuantity + @Qty,
                      UpdatedAt = GETDATE()
                  WHERE ProductId = @ProductId;",
                cmd =>
                {
                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = quantity;
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                },
                conn,
                tx,
                "InventoryRepository.ReserveStock.UpdateInventory");

            return InsertTransactionInTransaction(
                conn,
                tx,
                productId,
                quantity,
                "RESERVE",
                referenceNumber,
                string.IsNullOrWhiteSpace(notes) ? ("Reserved stock for " + referenceNumber) : notes.Trim(),
                userId);
        }

        public int ReleaseReservedStock(
            int productId,
            int quantity,
            string referenceNumber,
            string notes,
            int? userId)
        {
            return Db.ExecuteInTransaction((conn, tx) =>
                ReleaseReservedStockInTransaction(conn, tx, productId, quantity, referenceNumber, notes, userId),
                "InventoryRepository.ReleaseReservedStock");
        }

        internal int ReleaseReservedStockInTransaction(
            SqlConnection conn,
            SqlTransaction tx,
            int productId,
            int quantity,
            string referenceNumber,
            string notes,
            int? userId)
        {
            if (quantity <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Release quantity must be greater than zero.");
            }

            InventoryItem current = GetByProductId(productId, conn, tx);
            if (current == null)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Cannot release reservation: no inventory record exists for this product.");
            }

            int releaseQty = Math.Min(current.ReservedQuantity, quantity);
            if (releaseQty <= 0)
                return 0;

            Db.ExecuteNonQuery(
                @"UPDATE dbo.Inventory
                  SET ReservedQuantity = ReservedQuantity - @Qty,
                      UpdatedAt = GETDATE()
                  WHERE ProductId = @ProductId;",
                cmd =>
                {
                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = releaseQty;
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                },
                conn,
                tx,
                "InventoryRepository.ReleaseReservedStock.UpdateInventory");

            return InsertTransactionInTransaction(
                conn,
                tx,
                productId,
                -releaseQty,
                "RELEASE",
                referenceNumber,
                string.IsNullOrWhiteSpace(notes) ? ("Released reserved stock for " + referenceNumber) : notes.Trim(),
                userId);
        }

        internal int CommitReservedStockInTransaction(
            SqlConnection conn,
            SqlTransaction tx,
            int productId,
            int quantity,
            string referenceNumber,
            string notes,
            int? userId)
        {
            if (quantity <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Sale quantity must be greater than zero.");
            }

            InventoryItem current = GetByProductId(productId, conn, tx);
            if (current == null)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Insufficient stock: no inventory record exists for this product.");
            }

            int releaseQty = Math.Min(current.ReservedQuantity, quantity);
            if (releaseQty > 0)
            {
                Db.ExecuteNonQuery(
                    @"UPDATE dbo.Inventory
                      SET ReservedQuantity = ReservedQuantity - @Qty,
                          UpdatedAt = GETDATE()
                      WHERE ProductId = @ProductId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = releaseQty;
                        cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    },
                    conn,
                    tx,
                    "InventoryRepository.CommitReservedStock.Release");
            }

            return AdjustStockInTransaction(
                conn,
                tx,
                productId,
                -quantity,
                "SALE",
                referenceNumber,
                notes,
                userId,
                updateLastStockTake: false,
                allowUsingReserved: false);
        }

        public int VoidAdjustment(int transactionId, string reason, int? userId)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "A reason is required to void a stock adjustment.");
            }

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                InventoryTransaction original = ValidateAdjustmentForReversal(conn, tx, transactionId);
                string voidRef = "VOID-TX-" + transactionId;
                string voidNote = Truncate("Voided TX #" + transactionId + ": " + reason.Trim(), 255);

                return AdjustStockInTransaction(
                    conn,
                    tx,
                    original.ProductId,
                    -original.Quantity,
                    "ADJUSTMENT VOID",
                    voidRef,
                    voidNote,
                    userId);
            }, "InventoryRepository.VoidAdjustment");
        }

        public int CorrectAdjustment(int transactionId, int correctedSignedQuantity, string reason, int? userId)
        {
            if (correctedSignedQuantity == 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Corrected adjustment quantity must be non-zero.");
            }
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "A reason is required to correct a stock adjustment.");
            }

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                InventoryTransaction original = ValidateAdjustmentForReversal(conn, tx, transactionId);
                if (correctedSignedQuantity == original.Quantity)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Corrected quantity must differ from the original adjustment (" + original.Quantity + ").");
                }

                InventoryItem current = GetByProductId(original.ProductId, conn, tx);
                int currentQty = current != null ? current.QuantityInStock : 0;
                int reservedQty = current != null ? current.ReservedQuantity : 0;
                int netDelta = correctedSignedQuantity - original.Quantity;
                int resultingQty = currentQty + netDelta;
                if (resultingQty < 0 || resultingQty < reservedQty)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Cannot apply correction: resulting stock (" + resultingQty +
                        ") cannot be negative or below reserved stock (" + reservedQty + ").");
                }

                string trimmedReason = reason.Trim();
                string voidRef = "VOID-TX-" + transactionId;
                string voidNote = Truncate("Voided for correction TX #" + transactionId + ": " + trimmedReason, 255);

                AdjustStockInTransaction(
                    conn,
                    tx,
                    original.ProductId,
                    -original.Quantity,
                    "ADJUSTMENT VOID",
                    voidRef,
                    voidNote,
                    userId,
                    updateLastStockTake: false,
                    allowUsingReserved: true);

                string corrRef = "CORR-TX-" + transactionId;
                string corrNote = Truncate("Correction for TX #" + transactionId + ": " + trimmedReason, 255);

                return AdjustStockInTransaction(
                    conn,
                    tx,
                    original.ProductId,
                    correctedSignedQuantity,
                    "ADJUSTMENT CORR",
                    corrRef,
                    corrNote,
                    userId);
            }, "InventoryRepository.CorrectAdjustment");
        }

        private InventoryTransaction ValidateAdjustmentForReversal(SqlConnection conn, SqlTransaction tx, int transactionId)
        {
            var txRepo = new InventoryTransactionRepository(Db);
            InventoryTransaction original = txRepo.GetById(transactionId, conn, tx);
            if (original == null)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.NotFound,
                    "Inventory transaction #" + transactionId + " was not found.");
            }

            if (!string.Equals(original.TransactionType, "ADJUSTMENT", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(original.TransactionType, "DAMAGED", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(original.TransactionType, "ADJUSTMENT CORR", StringComparison.OrdinalIgnoreCase))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Only manual stock adjustments or damage adjustments can be voided or corrected here. " +
                    "Transactions of type '" + original.TransactionType + "' must be managed in their source module.");
            }

            if (original.Quantity == 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Zero-quantity transactions cannot be voided.");
            }

            object alreadyVoided = Db.ExecuteScalar(
                @"SELECT COUNT(*)
                  FROM dbo.InventoryTransactions
                  WHERE TransactionType = N'ADJUSTMENT VOID'
                    AND ReferenceNumber = @VoidRef;",
                cmd => cmd.Parameters.Add("@VoidRef", SqlDbType.NVarChar, 50).Value = "VOID-TX-" + transactionId,
                conn,
                tx,
                "InventoryRepository.ValidateAdjustmentForReversal");

            if (Convert.ToInt32(alreadyVoided) > 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Adjustment TX #" + transactionId + " has already been voided or corrected.");
            }

            return original;
        }

        private int InsertTransactionInTransaction(
            SqlConnection conn,
            SqlTransaction tx,
            int productId,
            int quantity,
            string transactionType,
            string referenceNumber,
            string notes,
            int? userId)
        {
            object txId = Db.ExecuteScalar(
                @"INSERT INTO dbo.InventoryTransactions
                  (ProductId, TransactionType, Quantity, ReferenceNumber, Notes, CreatedBy)
                  VALUES (@ProductId, @TransactionType, @Quantity, @ReferenceNumber, @Notes, @CreatedBy);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                cmd =>
                {
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    cmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar, 50).Value = transactionType;
                    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                    cmd.AddNullableStringParameter("@ReferenceNumber", 50, referenceNumber);
                    cmd.AddNullableStringParameter("@Notes", 255, notes);
                    cmd.AddNullableIntParameter("@CreatedBy", userId);
                },
                conn,
                tx,
                "InventoryRepository.InsertTransaction");

            return Convert.ToInt32(txId);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value;
            return value.Substring(0, maxLength);
        }
    }
}
