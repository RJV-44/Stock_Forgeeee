using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class CategorySqlEntityMapper : ISoftDeleteSqlEntityMapper<Category>
    {
        private const string Columns =
            "CategoryId, CategoryName, Description, IsActive, CreatedAt, UpdatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Categories ORDER BY CategoryName;"; }
        }

        public string SelectActiveSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Categories WHERE CategoryId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Categories (CategoryName, Description, IsActive)
                         VALUES (@CategoryName, @Description, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Categories
                         SET CategoryName = @CategoryName,
                             Description = @Description,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE CategoryId = @CategoryId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Categories SET IsActive = 0, UpdatedAt = GETDATE() WHERE CategoryId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Categories SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE CategoryId = @Id;"; }
        }

        public Category Map(IDataRecord record)
        {
            return new Category
            {
                CategoryId = record.GetInt32Value("CategoryId"),
                CategoryName = record.GetStringValue("CategoryName"),
                Description = record.GetStringValue("Description"),
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Category entity)
        {
            command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = (entity.CategoryName ?? string.Empty).Trim();
            command.AddNullableStringParameter("@Description", 500, entity.Description);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, Category entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = entity.CategoryId;
        }
    }

    public sealed class CategoryRepository : GenericRepository<Category>, ISoftDeleteRepository<Category>
    {
        public CategoryRepository() : base(new CategorySqlEntityMapper()) { }
        public CategoryRepository(DatabaseService db) : base(db, new CategorySqlEntityMapper()) { }

        public Category GetByName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return null;
            return Db.ExecuteSingle(
                "SELECT CategoryId, CategoryName, Description, IsActive, CreatedAt, UpdatedAt " +
                "FROM dbo.Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = categoryName.Trim(),
                operationName: "CategoryRepository.GetByName");
        }

        public bool ExistsByName(string categoryName, int? excludeCategoryId = null)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Categories WHERE LOWER(CategoryName) = LOWER(@CategoryName) " +
                "AND (@ExcludeId IS NULL OR CategoryId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100).Value = categoryName.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeCategoryId);
                },
                operationName: "CategoryRepository.ExistsByName");
            return Convert.ToInt32(count) > 0;
        }

        public int? ResolveOrCreateByName(string categoryName, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return null;
            string trimmed = categoryName.Trim();

            object existingId = Db.ExecuteScalar(
                "SELECT TOP (1) CategoryId FROM dbo.Categories WHERE LOWER(CategoryName) = LOWER(@Name);",
                cmd => cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = trimmed,
                connection,
                transaction,
                "CategoryRepository.ResolveOrCreateByName.Lookup");

            if (existingId != null && existingId != DBNull.Value)
                return Convert.ToInt32(existingId);

            return Add(new Category { CategoryName = trimmed, IsActive = true }, connection, transaction);
        }
    }
}
