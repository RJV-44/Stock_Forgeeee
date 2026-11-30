using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Idempotently ensures procurement columns (RejectedQuantity, RejectionReason) and
    /// dbo.PurchasePayments exist on previously created StockForge databases.
    /// </summary>
    internal static class ProcurementSchemaHelper
    {
        private static readonly object SyncRoot = new object();
        private static readonly HashSet<string> EnsuredConnections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureSchema(DatabaseService db)
        {
            if (db == null) return;
            string key = db.ConnectionString ?? string.Empty;

            lock (SyncRoot)
            {
                if (EnsuredConnections.Contains(key))
                    return;

                const string sql = @"
IF OBJECT_ID('dbo.PurchaseItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.PurchaseItems', 'RejectedQuantity') IS NULL
BEGIN
    ALTER TABLE dbo.PurchaseItems
        ADD RejectedQuantity INT NOT NULL CONSTRAINT DF_PurchaseItems_RejectedQuantity DEFAULT (0);
END

IF OBJECT_ID('dbo.PurchaseReceipts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.PurchaseReceipts', 'RejectedQuantity') IS NULL
BEGIN
    ALTER TABLE dbo.PurchaseReceipts
        ADD RejectedQuantity INT NOT NULL CONSTRAINT DF_PurchaseReceipts_RejectedQuantity DEFAULT (0);
END

IF OBJECT_ID('dbo.PurchaseReceiptItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.PurchaseReceiptItems', 'RejectionReason') IS NULL
BEGIN
    ALTER TABLE dbo.PurchaseReceiptItems
        ADD RejectionReason NVARCHAR(255) NULL;
END

IF OBJECT_ID('dbo.PurchasePayments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchasePayments
    (
        PaymentId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PurchasePayments PRIMARY KEY,
        PurchaseId           INT               NOT NULL CONSTRAINT FK_PurchasePayments_Purchases FOREIGN KEY REFERENCES dbo.Purchases(PurchaseId) ON DELETE CASCADE,
        SupplierId           INT               NOT NULL CONSTRAINT FK_PurchasePayments_Suppliers FOREIGN KEY REFERENCES dbo.Suppliers(SupplierId),
        AmountPaid           DECIMAL(18,2)     NOT NULL,
        PaymentMethod        NVARCHAR(50)      NOT NULL,
        TransactionReference NVARCHAR(100)     NULL,
        PaymentDate          DATETIME2         NOT NULL CONSTRAINT DF_PurchasePayments_PaymentDate DEFAULT (GETDATE()),
        Notes                NVARCHAR(255)     NULL,
        Status               NVARCHAR(30)      NOT NULL CONSTRAINT DF_PurchasePayments_Status DEFAULT ('Success'),
        CreatedBy            INT               NULL     CONSTRAINT FK_PurchasePayments_Users FOREIGN KEY REFERENCES dbo.Users(UserId),
        CreatedAt            DATETIME2         NOT NULL CONSTRAINT DF_PurchasePayments_CreatedAt DEFAULT (GETDATE())
    );
END";

                using (SqlConnection conn = db.OpenConnection())
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                EnsuredConnections.Add(key);
            }
        }
    }
}
