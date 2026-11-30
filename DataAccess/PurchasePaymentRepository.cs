using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class PurchasePaymentSqlEntityMapper : ISqlEntityMapper<PurchasePayment>
    {
        internal const string SelectJoinedBase =
            @"SELECT pp.PaymentId, pp.PurchaseId, pp.SupplierId, pp.AmountPaid, pp.PaymentMethod,
                     pp.TransactionReference, pp.PaymentDate, pp.Notes, pp.Status, pp.CreatedBy, pp.CreatedAt,
                     p.PurchaseOrderNumber, s.SupplierName, u.FullName AS CreatedByName
              FROM dbo.PurchasePayments pp
              INNER JOIN dbo.Purchases p ON p.PurchaseId = pp.PurchaseId
              INNER JOIN dbo.Suppliers s ON s.SupplierId = pp.SupplierId
              LEFT JOIN dbo.Users u ON u.UserId = pp.CreatedBy";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY pp.PaymentDate DESC, pp.PaymentId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE pp.PaymentId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.PurchasePayments
                         (PurchaseId, SupplierId, AmountPaid, PaymentMethod, TransactionReference, PaymentDate, Notes, Status, CreatedBy)
                         VALUES
                         (@PurchaseId, @SupplierId, @AmountPaid, @PaymentMethod, @TransactionReference, @PaymentDate, @Notes, @Status, @CreatedBy);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.PurchasePayments
                         SET AmountPaid = @AmountPaid,
                             PaymentMethod = @PaymentMethod,
                             TransactionReference = @TransactionReference,
                             PaymentDate = @PaymentDate,
                             Notes = @Notes,
                             Status = @Status
                         WHERE PaymentId = @PaymentId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.PurchasePayments SET Status = N'Voided' WHERE PaymentId = @Id;"; }
        }

        public PurchasePayment Map(IDataRecord record)
        {
            return new PurchasePayment
            {
                PaymentId = record.GetInt32Value("PaymentId"),
                PurchaseId = record.GetInt32Value("PurchaseId"),
                SupplierId = record.GetInt32Value("SupplierId"),
                AmountPaid = record.GetDecimalValue("AmountPaid"),
                PaymentMethod = record.GetStringValue("PaymentMethod") ?? "Bank Transfer",
                TransactionReference = record.GetStringValue("TransactionReference"),
                PaymentDate = record.GetDateTimeValue("PaymentDate"),
                Notes = record.GetStringValue("Notes"),
                Status = record.GetStringValue("Status") ?? "Success",
                CreatedBy = record.GetNullableInt32("CreatedBy"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                PurchaseOrderNumber = record.GetOptionalString("PurchaseOrderNumber"),
                SupplierName = record.GetOptionalString("SupplierName"),
                CreatedByName = record.GetOptionalString("CreatedByName")
            };
        }

        public void AddInsertParameters(SqlCommand command, PurchasePayment entity)
        {
            command.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = entity.PurchaseId;
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = entity.SupplierId;
            command.AddDecimalParameter("@AmountPaid", entity.AmountPaid);
            command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(entity.PaymentMethod) ? "Bank Transfer" : entity.PaymentMethod.Trim();
            command.AddNullableStringParameter("@TransactionReference", 100, entity.TransactionReference);
            command.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value =
                entity.PaymentDate == DateTime.MinValue ? DateTime.Now : entity.PaymentDate;
            command.AddNullableStringParameter("@Notes", 255, entity.Notes);
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.Status) ? "Success" : entity.Status.Trim();
            command.AddNullableIntParameter("@CreatedBy", entity.CreatedBy);
        }

        public void AddUpdateParameters(SqlCommand command, PurchasePayment entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = entity.PaymentId;
        }
    }

    public sealed class PurchasePaymentRepository : GenericRepository<PurchasePayment>
    {
        public PurchasePaymentRepository() : base(new PurchasePaymentSqlEntityMapper())
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
        }

        public PurchasePaymentRepository(DatabaseService db) : base(db, new PurchasePaymentSqlEntityMapper())
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
        }

        public IList<PurchasePayment> GetByPurchaseId(int purchaseId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchasePaymentSqlEntityMapper.SelectJoinedBase +
                " WHERE pp.PurchaseId = @PurchaseId ORDER BY pp.PaymentDate DESC, pp.PaymentId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchaseId,
                operationName: "PurchasePaymentRepository.GetByPurchaseId");
        }

        public IList<PurchasePayment> GetBySupplierId(int supplierId)
        {
            ProcurementSchemaHelper.EnsureSchema(Db);
            return Db.ExecuteReader(
                PurchasePaymentSqlEntityMapper.SelectJoinedBase +
                " WHERE pp.SupplierId = @SupplierId ORDER BY pp.PaymentDate DESC, pp.PaymentId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId,
                operationName: "PurchasePaymentRepository.GetBySupplierId");
        }

        /// <summary>
        /// Records a supplier payment against a purchase order inside an atomic SQL transaction
        /// and recalculates dbo.Purchases.PaymentStatus (Unpaid / Partially Paid / Paid).
        /// </summary>
        public int RecordPayment(PurchasePayment payment)
        {
            if (payment == null) throw new ArgumentNullException("payment");
            if (payment.AmountPaid <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Payment amount must be greater than zero.");
            }

            ProcurementSchemaHelper.EnsureSchema(Db);

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                Purchase purchase = new PurchaseRepository(Db).GetById(payment.PurchaseId, conn, tx);
                if (purchase == null)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.NotFound,
                        "Purchase order not found.");
                }

                if (string.Equals(purchase.Status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(purchase.Status, "Returned", StringComparison.OrdinalIgnoreCase))
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Payments cannot be recorded for a cancelled or returned purchase order.");
                }

                decimal alreadyPaid = Convert.ToDecimal(Db.ExecuteScalar(
                    @"SELECT ISNULL(SUM(AmountPaid), 0)
                      FROM dbo.PurchasePayments
                      WHERE PurchaseId = @PurchaseId AND Status = N'Success';",
                    cmd => cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchase.PurchaseId,
                    conn,
                    tx,
                    "PurchasePaymentRepository.RecordPayment.AlreadyPaid"));

                decimal remainingBalance = purchase.TotalAmount - alreadyPaid;
                if (remainingBalance <= 0m)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "This purchase order is already fully paid.");
                }

                if (payment.AmountPaid > remainingBalance)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Payment amount exceeds remaining payable balance (" +
                        remainingBalance.ToString("N2") + ").");
                }

                payment.SupplierId = purchase.SupplierId;
                payment.Status = "Success";
                int paymentId = base.Add(payment, conn, tx);

                decimal totalPaidAfter = alreadyPaid + payment.AmountPaid;
                string newPaymentStatus = totalPaidAfter >= purchase.TotalAmount
                    ? "Paid"
                    : (totalPaidAfter > 0m ? "Partially Paid" : "Unpaid");

                Db.ExecuteNonQuery(
                    @"UPDATE dbo.Purchases
                      SET PaymentStatus = @PaymentStatus,
                          UpdatedAt = GETDATE()
                      WHERE PurchaseId = @PurchaseId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 30).Value = newPaymentStatus;
                        cmd.Parameters.Add("@PurchaseId", SqlDbType.Int).Value = purchase.PurchaseId;
                    },
                    conn,
                    tx,
                    "PurchasePaymentRepository.RecordPayment.UpdatePurchaseStatus");

                return paymentId;
            }, "PurchasePaymentRepository.RecordPayment");
        }
    }
}
