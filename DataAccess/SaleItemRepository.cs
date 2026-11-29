using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class SaleItemSqlEntityMapper : ISqlEntityMapper<SaleItem>
    {
        internal const string SelectJoinedBase =
            @"SELECT si.SaleItemId, si.SaleId, si.ProductId, si.Quantity, si.UnitPrice,
                     si.TaxRate, si.DiscountAmount, si.TotalAmount, si.HsnSacCode,
                     p.SKU, p.ProductName, p.UnitOfMeasure
              FROM dbo.SalesItems si
              INNER JOIN dbo.Products p ON p.ProductId = si.ProductId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY si.SaleItemId;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE si.SaleItemId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.SalesItems
                         (SaleId, ProductId, Quantity, UnitPrice, TaxRate, DiscountAmount, HsnSacCode)
                         VALUES
                         (@SaleId, @ProductId, @Quantity, @UnitPrice, @TaxRate, @DiscountAmount, @HsnSacCode);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.SalesItems
                         SET ProductId = @ProductId,
                             Quantity = @Quantity,
                             UnitPrice = @UnitPrice,
                             TaxRate = @TaxRate,
                             DiscountAmount = @DiscountAmount,
                             HsnSacCode = @HsnSacCode
                         WHERE SaleItemId = @SaleItemId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.SalesItems WHERE SaleItemId = @Id;"; }
        }

        public SaleItem Map(IDataRecord record)
        {
            return new SaleItem
            {
                SaleItemId = record.GetInt32Value("SaleItemId"),
                SaleId = record.GetInt32Value("SaleId"),
                ProductId = record.GetInt32Value("ProductId"),
                Quantity = record.GetInt32Value("Quantity"),
                UnitPrice = record.GetDecimalValue("UnitPrice"),
                TaxRate = record.GetDecimalValue("TaxRate"),
                DiscountAmount = record.GetDecimalValue("DiscountAmount"),
                TotalAmount = record.GetDecimalValue("TotalAmount"),
                HsnSacCode = record.GetStringValue("HsnSacCode"),
                Sku = record.GetOptionalString("SKU"),
                ProductName = record.GetOptionalString("ProductName"),
                UnitOfMeasure = record.GetOptionalString("UnitOfMeasure")
            };
        }

        public void AddInsertParameters(SqlCommand command, SaleItem entity)
        {
            command.Parameters.Add("@SaleId", SqlDbType.Int).Value = entity.SaleId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = entity.ProductId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = entity.Quantity;
            command.AddDecimalParameter("@UnitPrice", entity.UnitPrice);
            command.AddDecimalParameter("@TaxRate", entity.TaxRate, 5, 2);
            command.AddDecimalParameter("@DiscountAmount", entity.DiscountAmount);
            command.AddNullableStringParameter("@HsnSacCode", 20, entity.HsnSacCode);
        }

        public void AddUpdateParameters(SqlCommand command, SaleItem entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@SaleItemId", SqlDbType.Int).Value = entity.SaleItemId;
        }
    }

    public sealed class SaleItemRepository : GenericRepository<SaleItem>
    {
        public SaleItemRepository() : base(new SaleItemSqlEntityMapper()) { }
        public SaleItemRepository(DatabaseService db) : base(db, new SaleItemSqlEntityMapper()) { }

        public IList<SaleItem> GetBySaleId(int saleId)
        {
            return Db.ExecuteReader(
                SaleItemSqlEntityMapper.SelectJoinedBase + " WHERE si.SaleId = @SaleId ORDER BY si.SaleItemId;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                operationName: "SaleItemRepository.GetBySaleId");
        }
    }
}
