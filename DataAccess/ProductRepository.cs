using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    public sealed class ProductRepository : GenericRepository<Product>, ISoftDeleteRepository<Product>
    {
        public ProductRepository() : base(new ProductSqlEntityMapper()) { }
        public ProductRepository(DatabaseService db) : base(db, new ProductSqlEntityMapper()) { }

        public ArrayList GetAllArrayList()
        {
            var products = new ArrayList();
            foreach (Product item in GetAll())
            {
                products.Add(item);
            }
            return products;
        }

        public bool ExistsBySku(string sku, int? excludeProductId = null)
        {
            if (string.IsNullOrWhiteSpace(sku)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Products WHERE LOWER(SKU) = LOWER(@SKU) " +
                "AND (@ExcludeId IS NULL OR ProductId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@SKU", SqlDbType.NVarChar, 50).Value = sku.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeProductId);
                },
                operationName: "ProductRepository.ExistsBySku");
            return Convert.ToInt32(count) > 0;
        }

        public bool ExistsByName(string productName, int? excludeProductId = null)
        {
            if (string.IsNullOrWhiteSpace(productName)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Products WHERE LOWER(ProductName) = LOWER(@ProductName) " +
                "AND (@ExcludeId IS NULL OR ProductId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value = productName.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeProductId);
                },
                operationName: "ProductRepository.ExistsByName");
            return Convert.ToInt32(count) > 0;
        }

        public IList<Product> Search(string query, int? categoryId = null, int? supplierId = null, bool includeInactive = false)
        {
            return GetFiltered(
                query,
                categoryId,
                brandId: null,
                supplierId: supplierId,
                statusFilter: includeInactive ? "All" : "AllActive");
        }

        public IList<Product> GetFiltered(
            string query = null,
            int? categoryId = null,
            int? brandId = null,
            int? supplierId = null,
            string statusFilter = "AllActive")
        {
            string normalizedStatus = string.IsNullOrWhiteSpace(statusFilter) ? "AllActive" : statusFilter.Trim();

            return Db.ExecuteReader(
                ProductSqlEntityMapper.SelectJoinedBase + @"
                  WHERE (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                    AND (@BrandId IS NULL OR p.BrandId = @BrandId)
                    AND (@SupplierId IS NULL OR p.SupplierId = @SupplierId)
                    AND (@Query IS NULL OR p.ProductName LIKE @Pattern OR p.SKU LIKE @Pattern OR ISNULL(b.BrandName, N'') LIKE @Pattern)
                    AND (
                        (@StatusFilter = N'All')
                        OR (@StatusFilter = N'Inactive' AND p.IsActive = 0)
                        OR (@StatusFilter = N'AllActive' AND p.IsActive = 1)
                        OR (@StatusFilter = N'In Stock' AND p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) > p.ReorderLevel)
                        OR (@StatusFilter = N'Low Stock' AND p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) > 0 AND ISNULL(i.QuantityInStock, 0) <= p.ReorderLevel)
                        OR (@StatusFilter = N'Out of Stock' AND p.IsActive = 1 AND ISNULL(i.QuantityInStock, 0) <= 0)
                    )
                  ORDER BY p.ProductId DESC;",
                Mapper.Map,
                cmd =>
                {
                    cmd.AddNullableIntParameter("@CategoryId", categoryId);
                    cmd.AddNullableIntParameter("@BrandId", brandId);
                    cmd.AddNullableIntParameter("@SupplierId", supplierId);
                    string trimmed = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
                    cmd.AddNullableStringParameter("@Query", 150, trimmed);
                    cmd.AddNullableStringParameter("@Pattern", 160, trimmed == null ? null : "%" + trimmed + "%");
                    cmd.Parameters.Add("@StatusFilter", SqlDbType.NVarChar, 30).Value = normalizedStatus;
                },
                operationName: "ProductRepository.GetFiltered");
        }

        public bool AreAllProductsActive(IEnumerable<int> productIds, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            if (productIds == null) return true;
            foreach (int productId in productIds)
            {
                object activeObj = Db.ExecuteScalar(
                    "SELECT IsActive FROM dbo.Products WHERE ProductId = @ProductId;",
                    cmd => cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId,
                    connection,
                    transaction,
                    "ProductRepository.AreAllProductsActive");

                if (activeObj == null || activeObj == DBNull.Value || !Convert.ToBoolean(activeObj))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Inserts the product, creates its initial dbo.Inventory row, and records an
        /// OPENING STOCK movement in dbo.InventoryTransactions within one atomic transaction.
        /// </summary>
        public int AddWithInitialStock(Product product, int initialStock, int? createdByUserId = null)
        {
            if (product == null) throw new ArgumentNullException("product");
            if (initialStock < 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Opening stock cannot be negative.");
            }

            ValidateProductBusinessRules(product, excludeProductId: null);

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                int productId = base.Add(product, conn, tx);

                Db.ExecuteNonQuery(
                    @"INSERT INTO dbo.Inventory (ProductId, QuantityInStock, ReservedQuantity, LastStockTakeDate, UpdatedAt)
                      VALUES (@ProductId, @QuantityInStock, 0, GETDATE(), GETDATE());",
                    cmd =>
                    {
                        cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                        cmd.Parameters.Add("@QuantityInStock", SqlDbType.Int).Value = initialStock;
                    },
                    conn,
                    tx,
                    "ProductRepository.AddWithInitialStock.Inventory");

                if (initialStock > 0)
                {
                    Db.ExecuteNonQuery(
                        @"INSERT INTO dbo.InventoryTransactions
                          (ProductId, TransactionType, Quantity, ReferenceNumber, Notes, CreatedBy)
                          VALUES (@ProductId, N'OPENING STOCK', @Quantity, @ReferenceNumber, @Notes, @CreatedBy);",
                        cmd =>
                        {
                            cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                            cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = initialStock;
                            cmd.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 50).Value = product.Sku.Trim();
                            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 255).Value = "Initial opening stock";
                            cmd.AddNullableIntParameter("@CreatedBy", createdByUserId);
                        },
                        conn,
                        tx,
                        "ProductRepository.AddWithInitialStock.Transaction");
                }

                return productId;
            }, "ProductRepository.AddWithInitialStock");
        }

        public override int Add(Product entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            ValidateProductBusinessRules(entity, excludeProductId: null);
            return base.Add(entity, connection, transaction);
        }

        public override bool Update(Product entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            ValidateProductBusinessRules(entity, excludeProductId: entity.ProductId);
            return base.Update(entity, connection, transaction);
        }

        private void ValidateProductBusinessRules(Product product, int? excludeProductId)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Product name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(product.Sku))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "SKU code is required.");
            }

            if (product.CostPrice < 0 || product.UnitPrice < 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Cost price and selling price cannot be negative.");
            }

            if (product.ReorderLevel < 0 || product.MaxStock <= 0 || product.MaxStock < product.ReorderLevel)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Stock thresholds are invalid: minimum stock must be non-negative and maximum stock must be at least minimum stock.");
            }

            if (ExistsBySku(product.Sku, excludeProductId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A product with this SKU already exists. Please use a unique SKU.");
            }

            if (ExistsByName(product.ProductName, excludeProductId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "A product with this name already exists. Please choose a distinct product name.");
            }
        }
    }
}
