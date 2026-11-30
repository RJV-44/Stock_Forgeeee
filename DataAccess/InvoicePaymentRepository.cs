using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class InvoicePaymentSqlEntityMapper : ISqlEntityMapper<InvoicePayment>
    {
        internal const string SelectJoinedBase =
            @"SELECT ip.PaymentId, ip.SaleId, ip.AmountPaid, ip.PaymentMethod,
                     ip.TransactionReference, ip.PaymentDate, ip.Status,
                     s.InvoiceNumber
              FROM dbo.InvoicePayments ip
              INNER JOIN dbo.Sales s ON s.SaleId = ip.SaleId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY ip.PaymentDate DESC, ip.PaymentId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE ip.PaymentId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.InvoicePayments
                         (SaleId, AmountPaid, PaymentMethod, TransactionReference, PaymentDate, Status)
                         VALUES
                         (@SaleId, @AmountPaid, @PaymentMethod, @TransactionReference, @PaymentDate, @Status);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.InvoicePayments
                         SET AmountPaid = @AmountPaid,
                             PaymentMethod = @PaymentMethod,
                             TransactionReference = @TransactionReference,
                             PaymentDate = @PaymentDate,
                             Status = @Status
                         WHERE PaymentId = @PaymentId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.InvoicePayments WHERE PaymentId = @Id;"; }
        }

        public InvoicePayment Map(IDataRecord record)
        {
            return new InvoicePayment
            {
                PaymentId = record.GetInt32Value("PaymentId"),
                SaleId = record.GetInt32Value("SaleId"),
                AmountPaid = record.GetDecimalValue("AmountPaid"),
                PaymentMethod = record.GetStringValue("PaymentMethod") ?? "Cash",
                TransactionReference = record.GetStringValue("TransactionReference"),
                PaymentDate = record.GetDateTimeValue("PaymentDate"),
                Status = record.GetStringValue("Status") ?? "Success",
                InvoiceNumber = record.GetOptionalString("InvoiceNumber")
            };
        }

        public void AddInsertParameters(SqlCommand command, InvoicePayment entity)
        {
            command.Parameters.Add("@SaleId", SqlDbType.Int).Value = entity.SaleId;
            command.AddDecimalParameter("@AmountPaid", entity.AmountPaid);
            command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(entity.PaymentMethod) ? "Cash" : entity.PaymentMethod.Trim();
            command.AddNullableStringParameter("@TransactionReference", 100, entity.TransactionReference);
            command.Parameters.Add("@PaymentDate", SqlDbType.DateTime2).Value =
                entity.PaymentDate == DateTime.MinValue ? DateTime.Now : entity.PaymentDate;
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.Status) ? "Success" : entity.Status.Trim();
        }

        public void AddUpdateParameters(SqlCommand command, InvoicePayment entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = entity.PaymentId;
        }
    }

    public sealed class InvoicePaymentRepository : GenericRepository<InvoicePayment>
    {
        public InvoicePaymentRepository() : base(new InvoicePaymentSqlEntityMapper()) { }
        public InvoicePaymentRepository(DatabaseService db) : base(db, new InvoicePaymentSqlEntityMapper()) { }

        public IList<InvoicePayment> GetBySaleId(int saleId)
        {
            return Db.ExecuteReader(
                InvoicePaymentSqlEntityMapper.SelectJoinedBase +
                " WHERE ip.SaleId = @SaleId ORDER BY ip.PaymentDate DESC, ip.PaymentId DESC;",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                operationName: "InvoicePaymentRepository.GetBySaleId");
        }

        public decimal GetTotalPaidForSale(int saleId, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            object total = Db.ExecuteScalar(
                @"SELECT ISNULL(SUM(AmountPaid), 0)
                  FROM dbo.InvoicePayments
                  WHERE SaleId = @SaleId AND Status = N'Success';",
                cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = saleId,
                connection,
                transaction,
                "InvoicePaymentRepository.GetTotalPaidForSale");
            return Convert.ToDecimal(total);
        }

        public int RecordPayment(InvoicePayment payment)
        {
            if (payment == null) throw new ArgumentNullException("payment");
            if (payment.AmountPaid <= 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Payment amount must be greater than zero.");
            }

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                decimal alreadyPaid = GetTotalPaidForSale(payment.SaleId, conn, tx);
                object invoiceTotalObj = Db.ExecuteScalar(
                    "SELECT TotalAmount FROM dbo.Sales WHERE SaleId = @SaleId;",
                    cmd => cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = payment.SaleId,
                    conn,
                    tx,
                    "InvoicePaymentRepository.RecordPayment.LookupSaleTotal");

                decimal invoiceTotal = invoiceTotalObj == null ? 0m : Convert.ToDecimal(invoiceTotalObj);
                if (alreadyPaid + payment.AmountPaid > invoiceTotal)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Payment amount would exceed the invoice balance.");
                }

                int paymentId = base.Add(payment, conn, tx);
                decimal totalPaid = GetTotalPaidForSale(payment.SaleId, conn, tx);
                string newStatus = totalPaid >= invoiceTotal
                    ? "Paid"
                    : (totalPaid > 0 ? "Partial" : "Unpaid");

                Db.ExecuteNonQuery(
                    "UPDATE dbo.Sales SET PaymentStatus = @Status, UpdatedAt = GETDATE() WHERE SaleId = @SaleId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = newStatus;
                        cmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = payment.SaleId;
                    },
                    conn,
                    tx,
                    "InvoicePaymentRepository.RecordPayment.UpdateSaleStatus");

                return paymentId;
            }, "InvoicePaymentRepository.RecordPayment");
        }
    }
}
