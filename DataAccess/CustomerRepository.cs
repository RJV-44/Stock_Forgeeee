using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class CustomerSqlEntityMapper : ISoftDeleteSqlEntityMapper<Customer>
    {
        internal const string Columns =
            "CustomerId, CustomerCode, CustomerName, CompanyName, CustomerType, ContactPhone, Email, " +
            "Address, City, State, PostalCode, Country, Gstin, PaymentTerms, Notes, IsActive, CreatedAt, UpdatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Customers ORDER BY CustomerName;"; }
        }

        public string SelectActiveSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Customers WHERE IsActive = 1 ORDER BY CustomerName;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Customers WHERE CustomerId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Customers
                         (CustomerCode, CustomerName, CompanyName, CustomerType, ContactPhone, Email,
                          Address, City, State, PostalCode, Country, Gstin, PaymentTerms, Notes, IsActive)
                         VALUES
                         (@CustomerCode, @CustomerName, @CompanyName, @CustomerType, @ContactPhone, @Email,
                          @Address, @City, @State, @PostalCode, @Country, @Gstin, @PaymentTerms, @Notes, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Customers
                         SET CustomerCode = @CustomerCode,
                             CustomerName = @CustomerName,
                             CompanyName = @CompanyName,
                             CustomerType = @CustomerType,
                             ContactPhone = @ContactPhone,
                             Email = @Email,
                             Address = @Address,
                             City = @City,
                             State = @State,
                             PostalCode = @PostalCode,
                             Country = @Country,
                             Gstin = @Gstin,
                             PaymentTerms = @PaymentTerms,
                             Notes = @Notes,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE CustomerId = @CustomerId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Customers SET IsActive = 0, UpdatedAt = GETDATE() WHERE CustomerId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Customers SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE CustomerId = @Id;"; }
        }

        public Customer Map(IDataRecord record)
        {
            return new Customer
            {
                CustomerId = record.GetInt32Value("CustomerId"),
                CustomerCode = record.GetStringValue("CustomerCode"),
                CustomerName = record.GetStringValue("CustomerName"),
                CompanyName = record.GetStringValue("CompanyName"),
                CustomerType = record.GetStringValue("CustomerType") ?? "Retail",
                ContactPhone = record.GetStringValue("ContactPhone"),
                Email = record.GetStringValue("Email"),
                Address = record.GetStringValue("Address"),
                City = record.GetStringValue("City"),
                State = record.GetStringValue("State"),
                PostalCode = record.GetStringValue("PostalCode"),
                Country = record.GetStringValue("Country"),
                Gstin = record.GetStringValue("Gstin"),
                PaymentTerms = record.GetStringValue("PaymentTerms"),
                Notes = record.GetStringValue("Notes"),
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Customer entity)
        {
            command.AddNullableStringParameter("@CustomerCode", 30, entity.CustomerCode);
            command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 150).Value = (entity.CustomerName ?? string.Empty).Trim();
            command.AddNullableStringParameter("@CompanyName", 150, entity.CompanyName);
            command.Parameters.Add("@CustomerType", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(entity.CustomerType) ? "Retail" : entity.CustomerType.Trim();
            command.Parameters.Add("@ContactPhone", SqlDbType.NVarChar, 25).Value = (entity.ContactPhone ?? string.Empty).Trim();
            command.AddNullableStringParameter("@Email", 100, entity.Email);
            command.AddNullableStringParameter("@Address", 255, entity.Address);
            command.AddNullableStringParameter("@City", 50, entity.City);
            command.AddNullableStringParameter("@State", 50, entity.State);
            command.AddNullableStringParameter("@PostalCode", 20, entity.PostalCode);
            command.AddNullableStringParameter("@Country", 50, string.IsNullOrWhiteSpace(entity.Country) ? "India" : entity.Country);
            command.AddNullableStringParameter("@Gstin", 20, entity.Gstin);
            command.AddNullableStringParameter("@PaymentTerms", 50, string.IsNullOrWhiteSpace(entity.PaymentTerms) ? "30 Days" : entity.PaymentTerms);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, Customer entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = entity.CustomerId;
        }
    }

    public sealed class CustomerRepository : GenericRepository<Customer>, ISoftDeleteRepository<Customer>
    {
        public CustomerRepository() : base(new CustomerSqlEntityMapper()) { }
        public CustomerRepository(DatabaseService db) : base(db, new CustomerSqlEntityMapper()) { }

        public bool ExistsByCustomerCode(string customerCode, int? excludeCustomerId = null)
        {
            if (string.IsNullOrWhiteSpace(customerCode)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Customers WHERE LOWER(CustomerCode) = LOWER(@Code) " +
                "AND (@ExcludeId IS NULL OR CustomerId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 30).Value = customerCode.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeCustomerId);
                },
                operationName: "CustomerRepository.ExistsByCustomerCode");
            return Convert.ToInt32(count) > 0;
        }

        public bool ExistsByEmail(string email, int? excludeCustomerId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Customers WHERE LOWER(Email) = LOWER(@Email) " +
                "AND (@ExcludeId IS NULL OR CustomerId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeCustomerId);
                },
                operationName: "CustomerRepository.ExistsByEmail");
            return Convert.ToInt32(count) > 0;
        }

        public string GenerateNextCustomerCode()
        {
            object nextId = Db.ExecuteScalar(
                "SELECT ISNULL(MAX(CustomerId), 0) + 1 FROM dbo.Customers;",
                operationName: "CustomerRepository.GenerateNextCustomerCode");
            int seq = Convert.ToInt32(nextId);
            return "CUST-" + seq.ToString("D3");
        }

        public IList<Customer> Search(string query, string customerType = null, bool includeInactive = false)
        {
            return Db.ExecuteReader(
                @"SELECT " + CustomerSqlEntityMapper.Columns + @"
                  FROM dbo.Customers
                  WHERE (@IncludeInactive = 1 OR IsActive = 1)
                    AND (@CustomerType IS NULL OR CustomerType = @CustomerType)
                    AND (@Query IS NULL
                         OR CustomerName LIKE @Pattern
                         OR CompanyName LIKE @Pattern
                         OR CustomerCode LIKE @Pattern
                         OR ContactPhone LIKE @Pattern
                         OR Email LIKE @Pattern)
                  ORDER BY CustomerName;",
                Mapper.Map,
                cmd =>
                {
                    cmd.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
                    cmd.AddNullableStringParameter("@CustomerType", 50, customerType);
                    string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
                    cmd.AddNullableStringParameter("@Query", 150, trimmed);
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                },
                operationName: "CustomerRepository.Search");
        }

        public override int Add(Customer entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (string.IsNullOrWhiteSpace(entity.CustomerCode))
                entity.CustomerCode = GenerateNextCustomerCode();

            if (ExistsByCustomerCode(entity.CustomerCode))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A customer with this customer code already exists.");
            }
            if (!string.IsNullOrWhiteSpace(entity.Email) && ExistsByEmail(entity.Email))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A customer with this email address already exists.");
            }

            return base.Add(entity, connection, transaction);
        }

        public override bool Update(Customer entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (!string.IsNullOrWhiteSpace(entity.CustomerCode) &&
                ExistsByCustomerCode(entity.CustomerCode, entity.CustomerId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A customer with this customer code already exists.");
            }
            if (!string.IsNullOrWhiteSpace(entity.Email) &&
                ExistsByEmail(entity.Email, entity.CustomerId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A customer with this email address already exists.");
            }

            return base.Update(entity, connection, transaction);
        }

        public CustomerSearchResult GetPagedSummaries(
            string query,
            string statusFilter,
            string customerType,
            string sortOrder,
            int pageNumber,
            int pageSize)
        {
            var result = new CustomerSearchResult();
            int offset = Math.Max(0, (pageNumber - 1) * pageSize);

            using (SqlConnection conn = Db.CreateConnection())
            {
                conn.Open();

                result.TotalCustomers = Convert.ToInt32(Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Customers;",
                    null, conn, null, "CustomerRepository.GetPagedSummaries.Total"));

                result.ActiveCustomers = Convert.ToInt32(Db.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Customers WHERE IsActive = 1;",
                    null, conn, null, "CustomerRepository.GetPagedSummaries.Active"));

                result.InactiveCustomers = result.TotalCustomers - result.ActiveCustomers;

                object totalSalesObj = Db.ExecuteScalar(
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE OrderStatus NOT IN (N'Cancelled', N'Refunded');",
                    null, conn, null, "CustomerRepository.GetPagedSummaries.TotalSales");
                result.TotalSalesRevenue = Convert.ToDecimal(totalSalesObj);

                bool? isActiveFilter = null;
                if (string.Equals(statusFilter, "ACTIVE", StringComparison.OrdinalIgnoreCase))
                    isActiveFilter = true;
                else if (string.Equals(statusFilter, "INACTIVE", StringComparison.OrdinalIgnoreCase))
                    isActiveFilter = false;

                string orderClause;
                switch ((sortOrder ?? string.Empty).ToLowerInvariant())
                {
                    case "name_asc":
                        orderClause = "ORDER BY c.CustomerName ASC, c.CustomerId ASC";
                        break;
                    case "name_desc":
                        orderClause = "ORDER BY c.CustomerName DESC, c.CustomerId DESC";
                        break;
                    case "spent_desc":
                        orderClause = "ORDER BY c.TotalSpent DESC, c.CustomerName ASC";
                        break;
                    case "sales_desc":
                        orderClause = "ORDER BY c.TotalSalesCount DESC, c.CustomerName ASC";
                        break;
                    case "recent":
                    default:
                        orderClause = "ORDER BY c.CreatedAt DESC, c.CustomerId DESC";
                        break;
                }

                const string summaryCte = @"
                    WITH CustomerAgg AS (
                        SELECT
                            c.CustomerId, c.CustomerCode, c.CustomerName, c.CompanyName, c.CustomerType,
                            c.ContactPhone, c.Email, c.Address, c.City, c.State, c.PostalCode, c.Country,
                            c.Gstin, c.PaymentTerms, c.Notes, c.IsActive, c.CreatedAt, c.UpdatedAt,
                            ISNULL(s.TotalSalesCount, 0) AS TotalSalesCount,
                            ISNULL(s.TotalSpent, 0) AS TotalSpent,
                            ISNULL(s.LastPurchaseDate, NULL) AS LastPurchaseDate,
                            ISNULL(s.TotalSpent - ISNULL(pay.TotalPaid, 0), 0) AS OutstandingBalance
                        FROM dbo.Customers c
                        OUTER APPLY (
                            SELECT
                                COUNT(*) AS TotalSalesCount,
                                SUM(TotalAmount) AS TotalSpent,
                                MAX(SaleDate) AS LastPurchaseDate
                            FROM dbo.Sales
                            WHERE CustomerId = c.CustomerId
                              AND OrderStatus NOT IN (N'Cancelled', N'Refunded')
                        ) s
                        OUTER APPLY (
                            SELECT SUM(p.AmountPaid) AS TotalPaid
                            FROM dbo.InvoicePayments p
                            INNER JOIN dbo.Sales sa ON sa.SaleId = p.SaleId
                            WHERE sa.CustomerId = c.CustomerId
                              AND sa.OrderStatus NOT IN (N'Cancelled', N'Refunded')
                              AND p.Status = N'Success'
                        ) pay
                    )";

                string whereSql = @"
                    WHERE (@IsActive IS NULL OR c.IsActive = @IsActive)
                      AND (@CustomerType IS NULL OR c.CustomerType = @CustomerType)
                      AND (@Pattern IS NULL
                           OR c.CustomerName LIKE @Pattern
                           OR c.CustomerCode LIKE @Pattern
                           OR c.CompanyName LIKE @Pattern
                           OR c.ContactPhone LIKE @Pattern
                           OR c.Email LIKE @Pattern
                           OR c.City LIKE @Pattern)";

                result.FilteredCount = Convert.ToInt32(Db.ExecuteScalar(
                    summaryCte + " SELECT COUNT(*) FROM CustomerAgg c " + whereSql + ";",
                    cmd => BindCustomerFilterParams(cmd, query, isActiveFilter, customerType),
                    conn,
                    null,
                    "CustomerRepository.GetPagedSummaries.Count"));

                result.Items = Db.ExecuteReader(
                    summaryCte + @"
                    SELECT c.*
                    FROM CustomerAgg c " + whereSql + " " + orderClause + @"
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
                    record =>
                    {
                        Customer cust = Mapper.Map(record);
                        cust.TotalSalesCount = record.GetInt32Value("TotalSalesCount");
                        cust.TotalSpent = record.GetDecimalValue("TotalSpent");
                        cust.LastPurchaseDate = record.GetNullableDateTime("LastPurchaseDate");
                        cust.OutstandingBalance = Math.Max(0m, record.GetDecimalValue("OutstandingBalance"));
                        return cust;
                    },
                    cmd =>
                    {
                        BindCustomerFilterParams(cmd, query, isActiveFilter, customerType);
                        cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
                        cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                    },
                    existingConnection: conn,
                    operationName: "CustomerRepository.GetPagedSummaries.List");
            }

            return result;
        }

        public CustomerFinancialSummary GetCustomerFinancialSummary(int customerId)
        {
            return Db.ExecuteSingle(
                @"SELECT
                      c.CustomerId,
                      ISNULL(s.TotalSalesCount, 0) AS TotalSalesCount,
                      ISNULL(s.TotalSpent, 0) AS TotalSpent,
                      ISNULL(pay.TotalPaid, 0) AS TotalPaid,
                      ISNULL(s.LastPurchaseDate, NULL) AS LastPurchaseDate
                  FROM dbo.Customers c
                  OUTER APPLY (
                      SELECT
                          COUNT(*) AS TotalSalesCount,
                          SUM(TotalAmount) AS TotalSpent,
                          MAX(SaleDate) AS LastPurchaseDate
                      FROM dbo.Sales
                      WHERE CustomerId = c.CustomerId
                        AND OrderStatus NOT IN (N'Cancelled', N'Refunded')
                  ) s
                  OUTER APPLY (
                      SELECT SUM(p.AmountPaid) AS TotalPaid
                      FROM dbo.InvoicePayments p
                      INNER JOIN dbo.Sales sa ON sa.SaleId = p.SaleId
                      WHERE sa.CustomerId = c.CustomerId
                        AND sa.OrderStatus NOT IN (N'Cancelled', N'Refunded')
                        AND p.Status = N'Success'
                  ) pay
                  WHERE c.CustomerId = @CustomerId;",
                r =>
                {
                    decimal spent = r.GetDecimalValue("TotalSpent");
                    decimal paid = r.GetDecimalValue("TotalPaid");
                    return new CustomerFinancialSummary
                    {
                        CustomerId = r.GetInt32Value("CustomerId"),
                        TotalSalesCount = r.GetInt32Value("TotalSalesCount"),
                        TotalSpent = spent,
                        TotalPaid = paid,
                        OutstandingBalance = spent > paid ? spent - paid : 0m,
                        LastPurchaseDate = r.GetNullableDateTime("LastPurchaseDate")
                    };
                },
                cmd => cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId,
                operationName: "CustomerRepository.GetCustomerFinancialSummary");
        }

        private static void BindCustomerFilterParams(
            SqlCommand cmd,
            string query,
            bool? isActiveFilter,
            string customerType)
        {
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
                isActiveFilter.HasValue ? (object)isActiveFilter.Value : DBNull.Value;
            cmd.AddNullableStringParameter("@CustomerType", 50, customerType);
            string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
            cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
        }
    }

    public sealed class CustomerSearchResult
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int InactiveCustomers { get; set; }
        public decimal TotalSalesRevenue { get; set; }
        public int FilteredCount { get; set; }
        public IList<Customer> Items { get; set; } = new List<Customer>();
    }
}
