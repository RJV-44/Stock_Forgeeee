using System;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class ProductSqlEntityMapper : ISoftDeleteSqlEntityMapper<Product>
    {
        internal const string SelectJoinedBase =
            @"SELECT p.ProductId, p.SKU, p.ProductName, p.CategoryId, p.BrandId, p.SupplierId,
                     p.UnitOfMeasure, p.Description, p.UnitPrice, p.CostPrice, p.ReorderLevel,
                     p.MaxStock, p.ImageUrl, p.IsActive, p.CreatedAt, p.UpdatedAt,
                     c.CategoryName, b.BrandName, s.SupplierName,
                     ISNULL(i.QuantityInStock, 0) AS QuantityInStock,
                     ISNULL(i.ReservedQuantity, 0) AS ReservedQuantity,
                     ISNULL(i.AvailableQuantity, 0) AS AvailableQuantity
              FROM dbo.Products p
              LEFT JOIN dbo.Categories c ON c.CategoryId = p.CategoryId
              LEFT JOIN dbo.Brands b ON b.BrandId = p.BrandId
              LEFT JOIN dbo.Suppliers s ON s.SupplierId = p.SupplierId
              LEFT JOIN dbo.Inventory i ON i.ProductId = p.ProductId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY p.ProductId;"; }
        }

        public string SelectActiveSql
        {
            get { return SelectJoinedBase + " WHERE p.IsActive = 1 ORDER BY p.ProductId;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE p.ProductId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Products
                         (SKU, ProductName, CategoryId, BrandId, SupplierId, UnitOfMeasure,
                          Description, UnitPrice, CostPrice, ReorderLevel, MaxStock, ImageUrl, IsActive)
                         VALUES
                         (@SKU, @ProductName, @CategoryId, @BrandId, @SupplierId, @UnitOfMeasure,
                          @Description, @UnitPrice, @CostPrice, @ReorderLevel, @MaxStock, @ImageUrl, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Products
                         SET SKU = @SKU,
                             ProductName = @ProductName,
                             CategoryId = @CategoryId,
                             BrandId = @BrandId,
                             SupplierId = @SupplierId,
                             UnitOfMeasure = @UnitOfMeasure,
                             Description = @Description,
                             UnitPrice = @UnitPrice,
                             CostPrice = @CostPrice,
                             ReorderLevel = @ReorderLevel,
                             MaxStock = @MaxStock,
                             ImageUrl = @ImageUrl,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE ProductId = @ProductId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Products SET IsActive = 0, UpdatedAt = GETDATE() WHERE ProductId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Products SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE ProductId = @Id;"; }
        }

        public Product Map(IDataRecord record)
        {
            var product = new Product
            {
                ProductId = record.GetInt32Value("ProductId"),
                Sku = record.GetStringValue("SKU"),
                ProductName = record.GetStringValue("ProductName"),
                CategoryId = record.GetNullableInt32("CategoryId"),
                BrandId = record.GetNullableInt32("BrandId"),
                SupplierId = record.HasColumn("SupplierId") ? record.GetNullableInt32("SupplierId") : null,
                UnitOfMeasure = record.HasColumn("UnitOfMeasure") ? (record.GetStringValue("UnitOfMeasure") ?? "Piece") : "Piece",
                Description = record.GetStringValue("Description"),
                UnitPrice = record.GetDecimalValue("UnitPrice"),
                CostPrice = record.GetDecimalValue("CostPrice"),
                ReorderLevel = record.GetInt32Value("ReorderLevel"),
                MaxStock = record.HasColumn("MaxStock") ? record.GetInt32Value("MaxStock", 100) : 100,
                ImageUrl = record.HasColumn("ImageUrl") ? record.GetStringValue("ImageUrl") : null,
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt"),
                CategoryName = record.GetOptionalString("CategoryName"),
                BrandName = record.GetOptionalString("BrandName"),
                SupplierName = record.GetOptionalString("SupplierName")
            };

            if (record.HasColumn("QuantityInStock"))
                product.QuantityInStock = record.GetInt32Value("QuantityInStock");
            if (record.HasColumn("ReservedQuantity"))
                product.ReservedQuantity = record.GetInt32Value("ReservedQuantity");
            if (record.HasColumn("AvailableQuantity"))
                product.AvailableQuantity = record.GetInt32Value("AvailableQuantity");

            return product;
        }

        public void AddInsertParameters(SqlCommand command, Product product)
        {
            AddProductParameters(command, product);
        }

        public void AddUpdateParameters(SqlCommand command, Product product)
        {
            AddProductParameters(command, product);
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = product.ProductId;
        }

        private static void AddProductParameters(SqlCommand command, Product product)
        {
            command.Parameters.Add("@SKU", SqlDbType.NVarChar, 50).Value = (product.Sku ?? string.Empty).Trim();
            command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value = (product.ProductName ?? string.Empty).Trim();
            command.AddNullableIntParameter("@CategoryId", product.CategoryId);
            command.AddNullableIntParameter("@BrandId", product.BrandId);
            command.AddNullableIntParameter("@SupplierId", product.SupplierId);
            command.Parameters.Add("@UnitOfMeasure", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(product.UnitOfMeasure) ? "Piece" : product.UnitOfMeasure.Trim();
            command.AddNullableStringParameter("@Description", 1000, product.Description);
            command.AddDecimalParameter("@UnitPrice", product.UnitPrice);
            command.AddDecimalParameter("@CostPrice", product.CostPrice);
            command.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = product.ReorderLevel;
            command.Parameters.Add("@MaxStock", SqlDbType.Int).Value = product.MaxStock > 0 ? product.MaxStock : 100;
            command.AddNullableStringParameter("@ImageUrl", 255, product.ImageUrl);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = product.IsActive;
        }
    }
}
