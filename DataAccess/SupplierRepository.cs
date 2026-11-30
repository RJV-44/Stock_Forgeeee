using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class SupplierSqlEntityMapper : ISoftDeleteSqlEntityMapper<Supplier>
    {
        internal const string Columns =
            "SupplierId, SupplierCode, SupplierName, ContactPerson, Email, Phone, Address, City, State, " +
            "PostalCode, SupplierType, Gstin, PaymentTerms, CreditLimit, IsActive, CreatedAt, UpdatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Suppliers ORDER BY SupplierName;"; }
        }

        public string SelectActiveSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Suppliers WHERE IsActive = 1 ORDER BY SupplierName;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Suppliers WHERE SupplierId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Suppliers
                         (SupplierCode, SupplierName, ContactPerson, Email, Phone, Address, City, State,
                          PostalCode, SupplierType, Gstin, PaymentTerms, CreditLimit, IsActive)
                         VALUES
                         (@SupplierCode, @SupplierName, @ContactPerson, @Email, @Phone, @Address, @City, @State,
                          @PostalCode, @SupplierType, @Gstin, @PaymentTerms, @CreditLimit, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Suppliers
                         SET SupplierCode = @SupplierCode,
                             SupplierName = @SupplierName,
                             ContactPerson = @ContactPerson,
                             Email = @Email,
                             Phone = @Phone,
                             Address = @Address,
                             City = @City,
                             State = @State,
                             PostalCode = @PostalCode,
                             SupplierType = @SupplierType,
                             Gstin = @Gstin,
                             PaymentTerms = @PaymentTerms,
                             CreditLimit = @CreditLimit,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE SupplierId = @SupplierId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Suppliers SET IsActive = 0, UpdatedAt = GETDATE() WHERE SupplierId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Suppliers SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE SupplierId = @Id;"; }
        }

        public Supplier Map(IDataRecord record)
        {
            return new Supplier
            {
                SupplierId = record.GetInt32Value("SupplierId"),
                SupplierCode = record.GetStringValue("SupplierCode"),
                SupplierName = record.GetStringValue("SupplierName"),
                ContactPerson = record.GetStringValue("ContactPerson"),
                Email = record.GetStringValue("Email"),
                Phone = record.GetStringValue("Phone"),
                Address = record.GetStringValue("Address"),
                City = record.GetStringValue("City"),
                State = record.GetStringValue("State"),
                PostalCode = record.GetStringValue("PostalCode"),
                SupplierType = record.GetStringValue("SupplierType") ?? "Distributor",
                Gstin = record.GetStringValue("Gstin"),
                PaymentTerms = record.GetStringValue("PaymentTerms") ?? "Net 30",
                CreditLimit = record.GetNullableDecimal("CreditLimit"),
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Supplier entity)
        {
            command.AddNullableStringParameter("@SupplierCode", 30, entity.SupplierCode);
            command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 150).Value = (entity.SupplierName ?? string.Empty).Trim();
            command.AddNullableStringParameter("@ContactPerson", 100, entity.ContactPerson);
            command.AddNullableStringParameter("@Email", 100, entity.Email);
            command.AddNullableStringParameter("@Phone", 25, entity.Phone);
            command.AddNullableStringParameter("@Address", 255, entity.Address);
            command.AddNullableStringParameter("@City", 50, entity.City);
            command.AddNullableStringParameter("@State", 50, entity.State);
            command.AddNullableStringParameter("@PostalCode", 20, entity.PostalCode);
            command.AddNullableStringParameter("@SupplierType", 50, string.IsNullOrWhiteSpace(entity.SupplierType) ? "Distributor" : entity.SupplierType);
            command.AddNullableStringParameter("@Gstin", 20, entity.Gstin);
            command.AddNullableStringParameter("@PaymentTerms", 50, string.IsNullOrWhiteSpace(entity.PaymentTerms) ? "Net 30" : entity.PaymentTerms);
            command.AddNullableDecimalParameter("@CreditLimit", entity.CreditLimit ?? 0m);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, Supplier entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = entity.SupplierId;
        }
    }

    public sealed class SupplierRepository : GenericRepository<Supplier>, ISoftDeleteRepository<Supplier>
    {
        public SupplierRepository() : base(new SupplierSqlEntityMapper()) { }
        public SupplierRepository(DatabaseService db) : base(db, new SupplierSqlEntityMapper()) { }

        public bool ExistsBySupplierCode(string supplierCode, int? excludeSupplierId = null)
        {
            if (string.IsNullOrWhiteSpace(supplierCode)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Suppliers WHERE LOWER(SupplierCode) = LOWER(@Code) " +
                "AND (@ExcludeId IS NULL OR SupplierId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30).Value = supplierCode.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeSupplierId);
                },
                operationName: "SupplierRepository.ExistsBySupplierCode");
            return Convert.ToInt32(count) > 0;
        }

        public bool ExistsByEmail(string email, int? excludeSupplierId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Suppliers WHERE LOWER(Email) = LOWER(@Email) " +
                "AND (@ExcludeId IS NULL OR SupplierId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeSupplierId);
                },
                operationName: "SupplierRepository.ExistsByEmail");
            return Convert.ToInt32(count) > 0;
        }

        public string GenerateNextSupplierCode()
        {
            object nextId = Db.ExecuteScalar(
                "SELECT ISNULL(MAX(SupplierId), 0) + 1 FROM dbo.Suppliers;",
                operationName: "SupplierRepository.GenerateNextSupplierCode");
            int seq = Convert.ToInt32(nextId);
            return "SUP-" + seq.ToString("D3");
        }

        public IList<Supplier> Search(string query, string supplierType = null, bool includeInactive = false)
        {
            return Db.ExecuteReader(
                @"SELECT " + SupplierSqlEntityMapper.Columns + @"
                  FROM dbo.Suppliers
                  WHERE (@IncludeInactive = 1 OR IsActive = 1)
                    AND (@SupplierType IS NULL OR SupplierType = @SupplierType)
                    AND (@Query IS NULL
                         OR SupplierName LIKE @Pattern
                         OR SupplierCode LIKE @Pattern
                         OR ContactPerson LIKE @Pattern
                         OR Email LIKE @Pattern
                         OR Phone LIKE @Pattern)
                  ORDER BY SupplierName;",
                Mapper.Map,
                cmd =>
                {
                    cmd.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
                    cmd.AddNullableStringParameter("@SupplierType", 50, supplierType);
                    string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
                    cmd.AddNullableStringParameter("@Query", 150, trimmed);
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                },
                operationName: "SupplierRepository.Search");
        }

        public override int Add(Supplier entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (string.IsNullOrWhiteSpace(entity.SupplierCode))
                entity.SupplierCode = GenerateNextSupplierCode();

            if (ExistsBySupplierCode(entity.SupplierCode))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A supplier with this supplier code already exists.");
            }
            if (!string.IsNullOrWhiteSpace(entity.Email) && ExistsByEmail(entity.Email))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A supplier with this email address already exists.");
            }

            return base.Add(entity, connection, transaction);
        }

        public override bool Update(Supplier entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (!string.IsNullOrWhiteSpace(entity.SupplierCode) &&
                ExistsBySupplierCode(entity.SupplierCode, entity.SupplierId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A supplier with this supplier code already exists.");
            }
            if (!string.IsNullOrWhiteSpace(entity.Email) &&
                ExistsByEmail(entity.Email, entity.SupplierId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A supplier with this email address already exists.");
            }

            return base.Update(entity, connection, transaction);
        }

        public SupplierSearchResult GetPagedSummaries(
            string query = null,
            string statusFilter = null,
            string supplierType = null,
            string sortBy = "name_asc",
            int pageNumber = 1,
            int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            int offset = (pageNumber - 1) * pageSize;

            ProcurementSchemaHelper.EnsureSchema(Db);
            var result = new SupplierSearchResult();

            string orderClause;
            switch ((sortBy ?? "name_asc").ToLowerInvariant())
            {
                case "name_desc":
                    orderClause = "ORDER BY s.SupplierName DESC";
                    break;
                case "products_desc":
                    orderClause = "ORDER BY ProductsSuppliedCount DESC, s.SupplierName ASC";
                    break;
                case "products_asc":
                    orderClause = "ORDER BY ProductsSuppliedCount ASC, s.SupplierName ASC";
                    break;
                case "payable_desc":
                    orderClause = "ORDER BY OutstandingPayable DESC, s.SupplierName ASC";
                    break;
                default:
                    orderClause = "ORDER BY s.SupplierName ASC";
                    break;
            }

            bool? isActiveFilter = null;
            if (string.Equals(statusFilter, "Active", StringComparison.OrdinalIgnoreCase)) isActiveFilter = true;
            else if (string.Equals(statusFilter, "Inactive", StringComparison.OrdinalIgnoreCase)) isActiveFilter = false;

            const string summaryCte = @"
                WITH SupplierAgg AS (
                    SELECT
                        s.SupplierId, s.SupplierCode, s.SupplierName, s.ContactPerson, s.Email, s.Phone,
                        s.Address, s.City, s.State, s.PostalCode, s.SupplierType, s.Gstin, s.PaymentTerms,
                        s.CreditLimit, s.IsActive, s.CreatedAt, s.UpdatedAt,
                        ISNULL(prod.ProductCount, 0) AS ProductsSuppliedCount,
                        ISNULL(po.OrderCount, 0) AS PurchaseOrderCount,
                        ISNULL(po.TotalPurchased, 0) AS TotalPurchaseValue,
                        ISNULL(pay.TotalPaid, 0) AS TotalPaidAmount,
                        CASE WHEN ISNULL(po.TotalPurchased, 0) > ISNULL(pay.TotalPaid, 0)
                             THEN ISNULL(po.TotalPurchased, 0) - ISNULL(pay.TotalPaid, 0)
                             ELSE 0 END AS OutstandingPayable
                    FROM dbo.Suppliers s
                    OUTER APPLY (
                        SELECT COUNT(*) AS ProductCount
                        FROM dbo.Products p
                        WHERE p.SupplierId = s.SupplierId
                    ) prod
                    OUTER APPLY (
                        SELECT COUNT(*) AS OrderCount, ISNULL(SUM(pu.TotalAmount), 0) AS TotalPurchased
                        FROM dbo.Purchases pu
                        WHERE pu.SupplierId = s.SupplierId
                          AND pu.Status NOT IN (N'Cancelled', N'Returned')
                    ) po
                    OUTER APPLY (
                        SELECT ISNULL(SUM(pp.AmountPaid), 0) AS TotalPaid
                        FROM dbo.PurchasePayments pp
                        INNER JOIN dbo.Purchases pu2 ON pu2.PurchaseId = pp.PurchaseId
                        WHERE pp.SupplierId = s.SupplierId
                          AND pp.Status = N'Success'
                          AND pu2.Status NOT IN (N'Cancelled', N'Returned')
                    ) pay
                )";

            using (SqlConnection conn = Db.OpenConnection())
            {
                using (var statsCmd = new SqlCommand(
                    summaryCte + @"
                    SELECT
                        COUNT(*) AS TotalSuppliers,
                        SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveSuppliers,
                        SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS InactiveSuppliers,
                        ISNULL(SUM(PurchaseOrderCount), 0) AS TotalPurchaseOrders,
                        ISNULL(SUM(OutstandingPayable), 0) AS TotalOutstandingPayable
                    FROM SupplierAgg;", conn))
                {
                    using (SqlDataReader r = statsCmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (r.Read())
                        {
                            result.TotalSuppliers = r.GetInt32Value("TotalSuppliers");
                            result.ActiveSuppliers = r.GetInt32Value("ActiveSuppliers");
                            result.InactiveSuppliers = r.GetInt32Value("InactiveSuppliers");
                            result.TotalPurchaseOrders = r.GetInt32Value("TotalPurchaseOrders");
                            result.TotalOutstandingPayable = r.GetDecimalValue("TotalOutstandingPayable");
                        }
                    }
                }

                const string whereSql = @"
                    WHERE (@IsActive IS NULL OR s.IsActive = @IsActive)
                      AND (@SupplierType IS NULL OR s.SupplierType = @SupplierType)
                      AND (@Pattern IS NULL
                           OR s.SupplierName LIKE @Pattern
                           OR s.SupplierCode LIKE @Pattern
                           OR s.ContactPerson LIKE @Pattern
                           OR s.Email LIKE @Pattern
                           OR s.Phone LIKE @Pattern
                           OR s.City LIKE @Pattern)";

                result.FilteredCount = Convert.ToInt32(Db.ExecuteScalar(
                    summaryCte + " SELECT COUNT(*) FROM SupplierAgg s " + whereSql + ";",
                    cmd => BindSummaryParameters(cmd, query, isActiveFilter, supplierType),
                    conn,
                    null,
                    "SupplierRepository.GetPagedSummaries.Count"));

                result.Items = Db.ExecuteReader(
                    summaryCte + @"
                    SELECT s.*
                    FROM SupplierAgg s " + whereSql + " " + orderClause + @"
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
                    record =>
                    {
                        Supplier sup = Mapper.Map(record);
                        sup.ProductsSuppliedCount = record.GetInt32Value("ProductsSuppliedCount");
                        sup.PurchaseOrderCount = record.GetInt32Value("PurchaseOrderCount");
                        sup.TotalPurchaseValue = record.GetDecimalValue("TotalPurchaseValue");
                        sup.TotalPaidAmount = record.GetDecimalValue("TotalPaidAmount");
                        sup.OutstandingPayable = record.GetDecimalValue("OutstandingPayable");
                        return sup;
                    },
                    cmd =>
                    {
                        BindSummaryParameters(cmd, query, isActiveFilter, supplierType);
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    },
                    existingConnection: conn,
                    operationName: "SupplierRepository.GetPagedSummaries.List");
            }

            return result;
        }

        public SupplierPayableSummary GetPayableSummary(int supplierId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteSingle(
                @"SELECT
                      s.SupplierId,
                      ISNULL(s.CreditLimit, 0) AS CreditLimit,
                      (SELECT COUNT(*) FROM dbo.Products p WHERE p.SupplierId = s.SupplierId) AS ProductsSuppliedCount,
                      ISNULL(po.OrderCount, 0) AS PurchaseOrderCount,
                      ISNULL(po.OpenOrderCount, 0) AS OpenPurchaseOrderCount,
                      ISNULL(po.TotalBilled, 0) AS TotalBilled,
                      ISNULL(pay.TotalPaid, 0) AS TotalPaid
                  FROM dbo.Suppliers s
                  OUTER APPLY (
                      SELECT
                          COUNT(*) AS OrderCount,
                          SUM(CASE WHEN Status IN (N'Pending', N'Approved', N'Partially Received') THEN 1 ELSE 0 END) AS OpenOrderCount,
                          ISNULL(SUM(TotalAmount), 0) AS TotalBilled
                      FROM dbo.Purchases
                      WHERE SupplierId = s.SupplierId
                        AND Status NOT IN (N'Cancelled', N'Returned')
                  ) po
                  OUTER APPLY (
                      SELECT ISNULL(SUM(pp.AmountPaid), 0) AS TotalPaid
                      FROM dbo.PurchasePayments pp
                      INNER JOIN dbo.Purchases pu ON pu.PurchaseId = pp.PurchaseId
                      WHERE pp.SupplierId = s.SupplierId
                        AND pp.Status = N'Success'
                        AND pu.Status NOT IN (N'Cancelled', N'Returned')
                  ) pay
                  WHERE s.SupplierId = @SupplierId;",
                r =>
                {
                    decimal billed = r.GetDecimalValue("TotalBilled");
                    decimal paid = r.GetDecimalValue("TotalPaid");
                    return new SupplierPayableSummary
                    {
                        SupplierId = r.GetInt32Value("SupplierId"),
                        CreditLimit = r.GetDecimalValue("CreditLimit"),
                        ProductsSuppliedCount = r.GetInt32Value("ProductsSuppliedCount"),
                        PurchaseOrderCount = r.GetInt32Value("PurchaseOrderCount"),
                        OpenPurchaseOrderCount = r.GetInt32Value("OpenPurchaseOrderCount"),
                        TotalBilled = billed,
                        TotalPaid = paid,
                        OutstandingBalance = billed > paid ? billed - paid : 0m
                    };
                },
                cmd => cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId,
                operationName: "SupplierRepository.GetPayableSummary");
        }

        private static void BindSummaryParameters(
            SqlCommand cmd,
            string query,
            bool? isActiveFilter,
            string supplierType)
        {
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
                isActiveFilter.HasValue ? (object)isActiveFilter.Value : DBNull.Value;
            cmd.AddNullableStringParameter("@SupplierType", 50, supplierType);
            string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
            cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
        }
    }

    public sealed class SupplierSearchResult
    {
        public int TotalSuppliers { get; set; }
        public int ActiveSuppliers { get; set; }
        public int InactiveSuppliers { get; set; }
        public int TotalPurchaseOrders { get; set; }
        public decimal TotalOutstandingPayable { get; set; }
        public int FilteredCount { get; set; }
        public IList<Supplier> Items { get; set; } = new List<Supplier>();
    }
}
