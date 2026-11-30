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
                     p.SKU, p.ProductName, u.FullName AS CreatedByName,
                     vt.TransactionId AS VoidedByTransactionId
              FROM dbo.InventoryTransactions t
              INNER JOIN dbo.Products p ON p.ProductId = t.ProductId
              LEFT JOIN dbo.Users u ON u.UserId = t.CreatedBy
              OUTER APPLY (
                  SELECT TOP (1) v.TransactionId
                  FROM dbo.InventoryTransactions v
                  WHERE v.TransactionType = N'ADJUSTMENT VOID'
                    AND v.ReferenceNumber = N'VOID-TX-' + CAST(t.TransactionId AS NVARCHAR(20))
                  ORDER BY v.TransactionId DESC
              ) vt";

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
                CreatedByName = record.GetOptionalString("CreatedByName"),
                VoidedByTransactionId = record.HasColumn("VoidedByTransactionId")
                    ? record.GetNullableInt32("VoidedByTransactionId")
                    : null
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
            DateTime? toDate = null,
            int? productId = null)
        {
            return Db.ExecuteReader(
                InventoryTransactionSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@ProductId IS NULL OR t.ProductId = @ProductId)
                    AND (@TransactionType IS NULL OR t.TransactionType = @TransactionType)
                    AND (@UserId IS NULL OR t.CreatedBy = @UserId)
                    AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
                    AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
                    AND (@Pattern IS NULL
                         OR p.ProductName LIKE @Pattern
                         OR p.SKU LIKE @Pattern
                         OR t.ReferenceNumber LIKE @Pattern
                         OR t.Notes LIKE @Pattern)
                  ORDER BY t.CreatedAt DESC, t.TransactionId DESC;",
                Mapper.Map,
                cmd => BindFilterParameters(cmd, search, transactionType, userId, fromDate, toDate, productId),
                operationName: "InventoryTransactionRepository.GetFiltered");
        }

        public InventoryTransactionSearchResult GetPagedFiltered(
            string search = null,
            string transactionType = null,
            int? userId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? productId = null,
            int pageNumber = 1,
            int pageSize = 15)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 15;
            int offset = (pageNumber - 1) * pageSize;

            var result = new InventoryTransactionSearchResult();
            const string whereClause = @"
                WHERE (@ProductId IS NULL OR t.ProductId = @ProductId)
                  AND (@TransactionType IS NULL OR t.TransactionType = @TransactionType)
                  AND (@UserId IS NULL OR t.CreatedBy = @UserId)
                  AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
                  AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
                  AND (@Pattern IS NULL
                       OR p.ProductName LIKE @Pattern
                       OR p.SKU LIKE @Pattern
                       OR t.ReferenceNumber LIKE @Pattern
                       OR t.Notes LIKE @Pattern)";

            using (SqlConnection conn = Db.OpenConnection())
            {
                using (var cmd = new SqlCommand(
                    @"SELECT
                          COUNT(*) AS TotalCount,
                          ISNULL(SUM(CASE WHEN t.Quantity > 0 AND t.TransactionType NOT IN (N'RESERVE', N'RELEASE') THEN t.Quantity ELSE 0 END), 0) AS StockIn,
                          ISNULL(SUM(CASE WHEN t.Quantity < 0 AND t.TransactionType NOT IN (N'RESERVE', N'RELEASE') THEN ABS(t.Quantity) ELSE 0 END), 0) AS StockOut,
                          ISNULL(SUM(CASE WHEN vt.TransactionId IS NOT NULL THEN 1 ELSE 0 END), 0) AS VoidedCount
                      FROM dbo.InventoryTransactions t
                      INNER JOIN dbo.Products p ON p.ProductId = t.ProductId
                      OUTER APPLY (
                          SELECT TOP (1) v.TransactionId
                          FROM dbo.InventoryTransactions v
                          WHERE v.TransactionType = N'ADJUSTMENT VOID'
                            AND v.ReferenceNumber = N'VOID-TX-' + CAST(t.TransactionId AS NVARCHAR(20))
                      ) vt
                      " + whereClause + ";",
                    conn))
                {
                    BindFilterParameters(cmd, search, transactionType, userId, fromDate, toDate, productId);
                    using (SqlDataReader r = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            result.TotalCount = r.GetInt32Value("TotalCount");
                            result.TotalStockIn = r.GetInt32Value("StockIn");
                            result.TotalStockOut = r.GetInt32Value("StockOut");
                            result.VoidedCount = r.GetInt32Value("VoidedCount");
                        }
                    }
                }

                result.Items = Db.ExecuteReader(
                    InventoryTransactionSqlEntityMapper.SelectJoinedBase + " " + whereClause + @"
                      ORDER BY t.CreatedAt DESC, t.TransactionId DESC
                      OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
                    Mapper.Map,
                    cmd =>
                    {
                        BindFilterParameters(cmd, search, transactionType, userId, fromDate, toDate, productId);
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    },
                    existingConnection: conn,
                    operationName: "InventoryTransactionRepository.GetPagedFiltered");
            }

            return result;
        }

        private static void BindFilterParameters(
            SqlCommand cmd,
            string search,
            string transactionType,
            int? userId,
            DateTime? fromDate,
            DateTime? toDate,
            int? productId)
        {
            cmd.AddNullableIntParameter("@ProductId", productId);
            cmd.AddNullableStringParameter("@TransactionType", 50, transactionType);
            cmd.AddNullableIntParameter("@UserId", userId);
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value =
                fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value =
                toDate.HasValue ? (object)toDate.Value.Date.AddDays(1).AddTicks(-1) : DBNull.Value;
            string trimmed = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
            cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
        }
    }

    public sealed class InventoryTransactionSearchResult
    {
        public IList<InventoryTransaction> Items { get; set; } = new List<InventoryTransaction>();
        public int TotalCount { get; set; }
        public int TotalStockIn { get; set; }
        public int TotalStockOut { get; set; }
        public int VoidedCount { get; set; }
    }
}
