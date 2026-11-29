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
    }
}
