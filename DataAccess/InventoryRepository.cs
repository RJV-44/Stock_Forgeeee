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
            bool updateLastStockTake = false)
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
                if (newQty < 0 || (newQty - current.ReservedQuantity) < 0 && quantityDelta < 0 && newQty < 0)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Stock adjustment rejected: resulting stock cannot be negative (Available: " +
                        current.QuantityInStock + ").");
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

                if (newQty <= current.ReorderLevel && quantityDelta < 0)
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
                                " stock is now " + newQty + " (reorder level: " + current.ReorderLevel + ").";
                        },
                        conn,
                        tx,
                        "InventoryRepository.AdjustStock.LowStockNotification");
                }
            }

            object txId = Db.ExecuteScalar(
                @"INSERT INTO dbo.InventoryTransactions
                  (ProductId, TransactionType, Quantity, ReferenceNumber, Notes, CreatedBy)
                  VALUES (@ProductId, @TransactionType, @Quantity, @ReferenceNumber, @Notes, @CreatedBy);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                cmd =>
                {
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    cmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar, 50).Value =
                        string.IsNullOrWhiteSpace(transactionType) ? "ADJUSTMENT" : transactionType.Trim();
                    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantityDelta;
                    cmd.AddNullableStringParameter("@ReferenceNumber", 50, referenceNumber);
                    cmd.AddNullableStringParameter("@Notes", 255, notes);
                    cmd.AddNullableIntParameter("@CreatedBy", userId);
                },
                conn,
                tx,
                "InventoryRepository.AdjustStock.InsertTransaction");

            return Convert.ToInt32(txId);
        }
    }
}
