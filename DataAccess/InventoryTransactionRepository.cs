using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class InventoryTransactionSqlEntityMapper : ISqlEntityMapper<InventoryTransaction>
    {
        internal const string SelectJoinedBase =
            @"SELECT t.TransactionId, t.ProductId, t.TransactionType, t.Quantity,
                     t.ReferenceNumber, t.Notes, t.CreatedBy, t.CreatedAt,
                     p.SKU, p.ProductName, u.FullName AS CreatedByName
              FROM dbo.InventoryTransactions t
              INNER JOIN dbo.Products p ON p.ProductId = t.ProductId
              LEFT JOIN dbo.Users u ON u.UserId = t.CreatedBy";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY t.CreatedAt DESC, t.TransactionId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE t.TransactionId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.InventoryTransactions
                         (ProductId, TransactionType, Quantity, ReferenceNumber, Notes, CreatedBy)
                         VALUES (@ProductId, @TransactionType, @Quantity, @ReferenceNumber, @Notes, @CreatedBy);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.InventoryTransactions
                         SET ReferenceNumber = @ReferenceNumber,
                             Notes = @Notes
                         WHERE TransactionId = @TransactionId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.InventoryTransactions WHERE TransactionId = @Id;"; }
        }

        public InventoryTransaction Map(IDataRecord record)
        {
            return new InventoryTransaction
            {
                TransactionId = record.GetInt32Value("TransactionId"),
                ProductId = record.GetInt32Value("ProductId"),
                TransactionType = record.GetStringValue("TransactionType"),
                Quantity = record.GetInt32Value("Quantity"),
                ReferenceNumber = record.GetStringValue("ReferenceNumber"),
                Notes = record.GetStringValue("Notes"),
                CreatedBy = record.GetNullableInt32("CreatedBy"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                Sku = record.GetOptionalString("SKU"),
                ProductName = record.GetOptionalString("ProductName"),
                CreatedByName = record.GetOptionalString("CreatedByName")
            };
        }

        public void AddInsertParameters(SqlCommand command, InventoryTransaction entity)
        {
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = entity.ProductId;
            command.Parameters.Add("@TransactionType", SqlDbType.NVarChar, 50).Value =
                (entity.TransactionType ?? "ADJUSTMENT").Trim();
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = entity.Quantity;
            command.AddNullableStringParameter("@ReferenceNumber", 50, entity.ReferenceNumber);
            command.AddNullableStringParameter("@Notes", 255, entity.Notes);
            command.AddNullableIntParameter("@CreatedBy", entity.CreatedBy);
        }

        public void AddUpdateParameters(SqlCommand command, InventoryTransaction entity)
        {
            command.AddNullableStringParameter("@ReferenceNumber", 50, entity.ReferenceNumber);
            command.AddNullableStringParameter("@Notes", 255, entity.Notes);
            command.Parameters.Add("@TransactionId", SqlDbType.Int).Value = entity.TransactionId;
        }
    }

    public sealed class InventoryTransactionRepository : GenericRepository<InventoryTransaction>
    {
        public InventoryTransactionRepository() : base(new InventoryTransactionSqlEntityMapper()) { }
        public InventoryTransactionRepository(DatabaseService db) : base(db, new InventoryTransactionSqlEntityMapper()) { }

        public IList<InventoryTransaction> GetByProductId(int productId)
        {
            return Db.ExecuteReader(
                InventoryTransactionSqlEntityMapper.SelectJoinedBase +
                " WHERE t.ProductId = @ProductId ORDER BY t.CreatedAt DESC, t.TransactionId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId,
                operationName: "InventoryTransactionRepository.GetByProductId");
        }

        public IList<InventoryTransaction> GetFiltered(
            string search = null,
            string transactionType = null,
            int? userId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            return Db.ExecuteReader(
                InventoryTransactionSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@TransactionType IS NULL OR t.TransactionType = @TransactionType)
                    AND (@UserId IS NULL OR t.CreatedBy = @UserId)
                    AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
                    AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
                    AND (@Pattern IS NULL
                         OR p.ProductName LIKE @Pattern
                         OR p.SKU LIKE @Pattern
                         OR t.ReferenceNumber LIKE @Pattern)
                  ORDER BY t.CreatedAt DESC, t.TransactionId DESC;",
                Mapper.Map,
                cmd =>
                {
                    cmd.AddNullableStringParameter("@TransactionType", 50, transactionType);
                    cmd.AddNullableIntParameter("@UserId", userId);
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value =
                        fromDate.HasValue ? (object)fromDate.Value : DBNull.Value;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value =
                        toDate.HasValue ? (object)toDate.Value : DBNull.Value;
                    string trimmed = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                },
                operationName: "InventoryTransactionRepository.GetFiltered");
        }
    }
}
