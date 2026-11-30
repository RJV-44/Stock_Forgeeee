using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class PurchaseItemSqlEntityMapper : ISqlEntityMapper<PurchaseItem>
    {
        internal const string SelectJoinedBase =
            @"SELECT pi.PurchaseItemId, pi.PurchaseId, pi.ProductId, pi.Quantity,
                     pi.UnitCost, pi.TotalCost, pi.ReceivedQuantity, pi.RejectedQuantity,
                     p.SKU, p.ProductName, p.UnitOfMeasure
              FROM dbo.PurchaseItems pi
              INNER JOIN dbo.Products p ON p.ProductId = pi.ProductId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY pi.PurchaseItemId;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE pi.PurchaseItemId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.PurchaseItems (PurchaseId, ProductId, Quantity, UnitCost, ReceivedQuantity, RejectedQuantity)
                         VALUES (@PurchaseId, @ProductId, @Quantity, @UnitCost, @ReceivedQuantity, @RejectedQuantity);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.PurchaseItems
                         SET ProductId = @ProductId,
                             Quantity = @Quantity,
                             UnitCost = @UnitCost,
                             ReceivedQuantity = @ReceivedQuantity,
                             RejectedQuantity = @RejectedQuantity
                         WHERE PurchaseItemId = @PurchaseItemId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.PurchaseItems WHERE PurchaseItemId = @Id;"; }
        }

        public PurchaseItem Map(IDataRecord record)
        {
            return new PurchaseItem
            {
                PurchaseItemId = record.GetInt32Value("PurchaseItemId"),
                PurchaseId = record.GetInt32Value("PurchaseId"),
                ProductId = record.GetInt32Value("ProductId"),
                Quantity = record.GetInt32Value("Quantity"),
                UnitCost = record.GetDecimalValue("UnitCost"),
                TotalCost = record.GetDecimalValue("TotalCost"),
                ReceivedQuantity = record.GetInt32Value("ReceivedQuantity"),
                RejectedQuantity = record.HasColumn("RejectedQuantity") ? record.GetInt32Value("RejectedQuantity") : 0,
                Sku = record.GetOptionalString("SKU"),
                ProductName = record.GetOptionalString("ProductName"),
                UnitOfMeasure = record.GetOptionalString("UnitOfMeasure")
            };
        }

        public void AddInsertParameters(SqlCommand command, PurchaseItem entity)
        {
            command.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = entity.PurchaseId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = entity.ProductId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = entity.Quantity;
            command.AddDecimalParameter("@UnitCost", entity.UnitCost);
            command.Parameters.Add("@ReceivedQuantity", SqlDbType.Int).Value = entity.ReceivedQuantity;
            command.Parameters.Add("@RejectedQuantity", SqlDbType.Int).Value = entity.RejectedQuantity;
        }

        public void AddUpdateParameters(SqlCommand command, PurchaseItem entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@PurchaseItemId", SqlDbType.Int).Value = entity.PurchaseItemId;
        }
    }

    public sealed class PurchaseItemRepository : GenericRepository<PurchaseItem>
    {
        public PurchaseItemRepository() : base(new PurchaseItemSqlEntityMapper()) { }
        public PurchaseItemRepository(DatabaseService db) : base(db, new PurchaseItemSqlEntityMapper()) { }

        public override IList<PurchaseItem> GetAll()
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return base.GetAll();
        }

        public override PurchaseItem GetById(int id, SqlConnection connection, SqlTransaction transaction)
        {
            if (connection == null) ProcurementSchemaHelper.EnsureSchema(Db);
            return base.GetById(id, connection, transaction);
        }

        public IList<PurchaseItem> GetByPurchaseId(int purchaseId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchaseItemSqlEntityMapper.SelectJoinedBase +
                " WHERE pi.PurchaseId = @PurchaseId ORDER BY pi.PurchaseItemId;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchaseId,
                operationName: "PurchaseItemRepository.GetByPurchaseId");
        }
    }
}
