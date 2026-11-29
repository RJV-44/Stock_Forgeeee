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
    }
}
