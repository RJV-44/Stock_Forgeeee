using System;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class BrandSqlEntityMapper : ISoftDeleteSqlEntityMapper<Brand>
    {
        private const string Columns =
            "BrandId, BrandName, Description, IsActive, CreatedAt, UpdatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Brands ORDER BY BrandName;"; }
        }

        public string SelectActiveSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Brands WHERE IsActive = 1 ORDER BY BrandName;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Brands WHERE BrandId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Brands (BrandName, Description, IsActive)
                         VALUES (@BrandName, @Description, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Brands
                         SET BrandName = @BrandName,
                             Description = @Description,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE BrandId = @BrandId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Brands SET IsActive = 0, UpdatedAt = GETDATE() WHERE BrandId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Brands SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE BrandId = @Id;"; }
        }

        public Brand Map(IDataRecord record)
        {
            return new Brand
            {
                BrandId = record.GetInt32Value("BrandId"),
                BrandName = record.GetStringValue("BrandName"),
                Description = record.GetStringValue("Description"),
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Brand entity)
        {
            command.Parameters.Add("@BrandName", SqlDbType.NVarChar, 100).Value = (entity.BrandName ?? string.Empty).Trim();
            command.AddNullableStringParameter("@Description", 500, entity.Description);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, Brand entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@BrandId", SqlDbType.Int).Value = entity.BrandId;
        }
    }

    public sealed class BrandRepository : GenericRepository<Brand>, ISoftDeleteRepository<Brand>
    {
        public BrandRepository() : base(new BrandSqlEntityMapper()) { }
        public BrandRepository(DatabaseService db) : base(db, new BrandSqlEntityMapper()) { }

        public Brand GetByName(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName)) return null;
            return Db.ExecuteSingle(
                "SELECT BrandId, BrandName, Description, IsActive, CreatedAt, UpdatedAt " +
                "FROM dbo.Brands WHERE LOWER(BrandName) = LOWER(@BrandName);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@BrandName", SqlDbType.NVarChar, 100).Value = brandName.Trim(),
                operationName: "BrandRepository.GetByName");
        }

        public bool ExistsByName(string brandName, int? excludeBrandId = null)
        {
            if (string.IsNullOrWhiteSpace(brandName)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Brands WHERE LOWER(BrandName) = LOWER(@BrandName) " +
                "AND (@ExcludeId IS NULL OR BrandId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@BrandName", SqlDbType.NVarChar, 100).Value = brandName.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeBrandId);
                },
                operationName: "BrandRepository.ExistsByName");
            return Convert.ToInt32(count) > 0;
        }

        public int? ResolveOrCreateByName(string brandName, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            if (string.IsNullOrWhiteSpace(brandName)) return null;
            string trimmed = brandName.Trim();

            object existingId = Db.ExecuteScalar(
                "SELECT TOP (1) BrandId FROM dbo.Brands WHERE LOWER(BrandName) = LOWER(@Name);",
                cmd => cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = trimmed,
                connection,
                transaction,
                "BrandRepository.ResolveOrCreateByName.Lookup");

            if (existingId != null && existingId != DBNull.Value)
                return Convert.ToInt32(existingId);

            return Add(new Brand { BrandName = trimmed, IsActive = true }, connection, transaction);
        }
    }
}
