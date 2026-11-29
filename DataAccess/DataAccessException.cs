using System;
using System.Data.SqlClient;

namespace Stock_Forgeeee.DataAccess
{
    public enum DataAccessErrorKind
    {
        Unknown = 0,
        Validation = 1,
        DuplicateKey = 2,
        ForeignKeyConflict = 3,
        NotFound = 4,
        ConnectionFailure = 5,
        Timeout = 6,
        Configuration = 7
    }

    /// <summary>
    /// Represents a sanitized, logged data-access exception whose UserMessage is safe
    /// to show in the UI without exposing SQL text or stack traces.
    /// </summary>
    public sealed class DataAccessException : Exception
    {
        public DataAccessErrorKind ErrorKind { get; private set; }
        public string UserMessage { get; private set; }
        public int? SqlErrorNumber { get; private set; }
        public string ErrorId { get; private set; }

        public DataAccessException(
            DataAccessErrorKind errorKind,
            string userMessage,
            string errorId = null,
            int? sqlErrorNumber = null,
            Exception innerException = null)
            : base(userMessage, innerException)
        {
            ErrorKind = errorKind;
            UserMessage = string.IsNullOrWhiteSpace(userMessage)
                ? "A database error occurred while processing your request."
                : userMessage;
            ErrorId = errorId;
            SqlErrorNumber = sqlErrorNumber;
        }
    }

    /// <summary>
    /// Centralizes SQL exception logging and translates SQL Server error codes
    /// into clear, user-safe validation and operational messages.
    /// </summary>
    public static class DataAccessExceptionHandler
    {
        public static DataAccessException TranslateAndLog(string operation, Exception exception)
        {
            if (exception is DataAccessException existing)
            {
                return existing;
            }

            var sqlEx = exception as SqlException;
            string errorId = AppLogger.LogError(
                operation,
                exception,
                sqlEx != null ? "SqlError=" + sqlEx.Number : null);

            if (sqlEx != null)
            {
                switch (sqlEx.Number)
                {
                    case 2601:
                    case 2627:
                        return new DataAccessException(
                            DataAccessErrorKind.DuplicateKey,
                            ResolveDuplicateKeyMessage(sqlEx.Message),
                            errorId,
                            sqlEx.Number,
                            sqlEx);

                    case 547:
                        return new DataAccessException(
                            DataAccessErrorKind.ForeignKeyConflict,
                            ResolveForeignKeyMessage(sqlEx.Message),
                            errorId,
                            sqlEx.Number,
                            sqlEx);

                    case -2:
                        return new DataAccessException(
                            DataAccessErrorKind.Timeout,
                            "The database operation timed out. Please try again.",
                            errorId,
                            sqlEx.Number,
                            sqlEx);

                    case 2:
                    case 53:
                    case 4060:
                    case 18456:
                    case 15350:
                        return new DataAccessException(
                            DataAccessErrorKind.ConnectionFailure,
                            "Unable to connect to the database. Please verify the connection settings and try again.",
                            errorId,
                            sqlEx.Number,
                            sqlEx);

                    default:
                        return new DataAccessException(
                            DataAccessErrorKind.Unknown,
                            "A database error occurred while processing your request (Ref: " + errorId + ").",
                            errorId,
                            sqlEx.Number,
                            sqlEx);
                }
            }

            if (exception is InvalidOperationException &&
                exception.Message != null &&
                exception.Message.IndexOf("connection string", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return new DataAccessException(
                    DataAccessErrorKind.Configuration,
                    "Database configuration is missing or invalid. Please check Web.config.",
                    errorId,
                    null,
                    exception);
            }

            return new DataAccessException(
                DataAccessErrorKind.Unknown,
                "An unexpected data error occurred (Ref: " + errorId + ").",
                errorId,
                null,
                exception);
        }

        private static string ResolveDuplicateKeyMessage(string message)
        {
            string msg = message ?? string.Empty;

            if (ContainsIgnoreCase(msg, "UQ_Products_SKU"))
                return "A product with this SKU already exists. Please use a unique SKU.";
            if (ContainsIgnoreCase(msg, "UQ_Users_Email"))
                return "An account with this email address already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Suppliers_SupplierCode"))
                return "A supplier with this supplier code already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Customers_CustomerCode"))
                return "A customer with this customer code already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Categories_CategoryName"))
                return "A category with this name already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Brands_BrandName"))
                return "A brand with this name already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Roles_RoleName"))
                return "A role with this name already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Purchases_PONumber"))
                return "A purchase order with this PO number already exists.";
            if (ContainsIgnoreCase(msg, "UQ_PurchaseReceipts_Number"))
                return "A goods receipt with this receipt number already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Sales_InvoiceNumber"))
                return "A sale with this invoice number already exists.";
            if (ContainsIgnoreCase(msg, "UQ_Inventory_ProductId"))
                return "An inventory record already exists for this product.";
            if (ContainsIgnoreCase(msg, "UQ_Permissions_PermissionKey"))
                return "A permission with this key already exists.";

            return "A duplicate value was detected for a unique field (such as SKU, code, or email).";
        }

        private static string ResolveForeignKeyMessage(string message)
        {
            string msg = message ?? string.Empty;
            if (ContainsIgnoreCase(msg, "DELETE statement conflicted"))
            {
                return "This record cannot be deleted because it is referenced by existing records. Deactivate it instead.";
            }
            return "One or more referenced items do not exist or are no longer available.";
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
