using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Stock_Forgeeee.DataAccess
{
    /// <summary>
    /// Shared ADO.NET data-access service that centralizes connection management,
    /// connection-string validation for LocalDB and SQL Server deployments,
    /// parameterized command execution, transaction coordination, and error handling.
    /// </summary>
    public sealed class DatabaseService
    {
        public const string DefaultConnectionName = "StockForgeDb";
        private static readonly string[] ExpectedDatabaseNames = { "StockForgeDatabse", "StockForge" };

        private readonly string _connectionString;

        public DatabaseService()
            : this(ResolveDefaultConnectionString())
        {
        }

        public DatabaseService(string connectionString)
        {
            string validationError;
            if (!ValidateConnectionString(connectionString, out validationError))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Configuration,
                    validationError);
            }

            _connectionString = connectionString;
        }

        public string ConnectionString
        {
            get { return _connectionString; }
        }

        public static string ResolveDefaultConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[DefaultConnectionName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Configuration,
                    "The StockForgeDb connection string is missing from Web.config.");
            }
            return settings.ConnectionString;
        }

        /// <summary>
        /// Validates that the connection string targets a valid LocalDB MDF file or
        /// named SQL Server database and has valid authentication configuration.
        /// </summary>
        public static bool ValidateConnectionString(string connectionString, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                errorMessage = "Database connection string cannot be empty.";
                return false;
            }

            SqlConnectionStringBuilder builder;
            try
            {
                builder = new SqlConnectionStringBuilder(connectionString);
            }
            catch (ArgumentException ex)
            {
                AppLogger.LogError("DatabaseService.ValidateConnectionString", ex);
                errorMessage = "Database connection string format is invalid.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(builder.DataSource))
            {
                errorMessage = "Database connection string must specify a Data Source (LocalDB or SQL Server instance).";
                return false;
            }

            bool hasAttachDb = !string.IsNullOrWhiteSpace(builder.AttachDBFilename);
            bool hasInitialCatalog = !string.IsNullOrWhiteSpace(builder.InitialCatalog);

            if (!hasAttachDb && !hasInitialCatalog)
            {
                errorMessage = "Database connection string must specify either AttachDbFilename (LocalDB) or Initial Catalog (SQL Server).";
                return false;
            }

            if (hasAttachDb && !builder.AttachDBFilename.Trim().EndsWith(".mdf", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "AttachDbFilename must point to a .mdf database file.";
                return false;
            }

            if (hasInitialCatalog)
            {
                string catalog = builder.InitialCatalog.Trim();
                if (!IsValidDatabaseName(catalog))
                {
                    errorMessage = "The configured database name '" + catalog + "' contains invalid characters.";
                    return false;
                }
            }

            if (!builder.IntegratedSecurity &&
                (string.IsNullOrWhiteSpace(builder.UserID) || string.IsNullOrWhiteSpace(builder.Password)))
            {
                errorMessage = "SQL Server authentication requires both User ID and Password when Integrated Security is false.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        public static bool IsLocalDbConnection(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return false;

            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                return builder.DataSource.IndexOf("(LocalDB)", StringComparison.OrdinalIgnoreCase) >= 0 ||
                       !string.IsNullOrWhiteSpace(builder.AttachDBFilename);
            }
            catch
            {
                return false;
            }
        }

        public string GetDatabaseDisplayName()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            if (!string.IsNullOrWhiteSpace(builder.InitialCatalog))
                return builder.InitialCatalog;
            if (!string.IsNullOrWhiteSpace(builder.AttachDBFilename))
                return Path.GetFileNameWithoutExtension(builder.AttachDBFilename);
            return "StockForgeDatabse";
        }

        public bool IsKnownStockForgeDatabaseName()
        {
            string name = GetDatabaseDisplayName();
            for (int i = 0; i < ExpectedDatabaseNames.Length; i++)
            {
                if (string.Equals(name, ExpectedDatabaseNames[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection connection = OpenConnection())
                using (var command = new SqlCommand("SELECT 1;", connection))
                {
                    command.ExecuteScalar();
                }
                errorMessage = null;
                return true;
            }
            catch (DataAccessException ex)
            {
                errorMessage = ex.UserMessage;
                return false;
            }
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public SqlConnection OpenConnection()
        {
            SqlConnection connection = CreateConnection();
            try
            {
                connection.Open();
                return connection;
            }
            catch (SqlException ex)
            {
                connection.Dispose();
                throw DataAccessExceptionHandler.TranslateAndLog("DatabaseService.OpenConnection", ex);
            }
            catch (Exception ex)
            {
                connection.Dispose();
                throw DataAccessExceptionHandler.TranslateAndLog("DatabaseService.OpenConnection", ex);
            }
        }

        public void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> work, string operationName = null)
        {
            if (work == null) throw new ArgumentNullException("work");
            ExecuteInTransaction<object>((conn, tx) =>
            {
                work(conn, tx);
                return null;
            }, operationName);
        }

        public TResult ExecuteInTransaction<TResult>(
            Func<SqlConnection, SqlTransaction, TResult> work,
            string operationName = null)
        {
            if (work == null) throw new ArgumentNullException("work");

            string op = string.IsNullOrWhiteSpace(operationName) ? "DatabaseService.ExecuteInTransaction" : operationName;

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    TResult result = work(connection, transaction);
                    transaction.Commit();
                    return result;
                }
                catch (DataAccessException)
                {
                    SafeRollback(transaction);
                    throw;
                }
                catch (SqlException ex)
                {
                    SafeRollback(transaction);
                    throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
                }
                catch (Exception ex)
                {
                    SafeRollback(transaction);
                    AppLogger.LogError(op, ex);
                    throw;
                }
            }
        }

        public int ExecuteNonQuery(
            string sql,
            Action<SqlCommand> configureParameters = null,
            SqlConnection existingConnection = null,
            SqlTransaction existingTransaction = null,
            string operationName = null)
        {
            string op = operationName ?? "DatabaseService.ExecuteNonQuery";

            if (existingConnection != null)
            {
                try
                {
                    using (SqlCommand command = CreateCommand(sql, existingConnection, existingTransaction))
                    {
                        configureParameters?.Invoke(command);
                        return command.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
                }
            }

            try
            {
                using (SqlConnection connection = OpenConnection())
                using (SqlCommand command = CreateCommand(sql, connection, null))
                {
                    configureParameters?.Invoke(command);
                    return command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
            }
        }

        public object ExecuteScalar(
            string sql,
            Action<SqlCommand> configureParameters = null,
            SqlConnection existingConnection = null,
            SqlTransaction existingTransaction = null,
            string operationName = null)
        {
            string op = operationName ?? "DatabaseService.ExecuteScalar";

            if (existingConnection != null)
            {
                try
                {
                    using (SqlCommand command = CreateCommand(sql, existingConnection, existingTransaction))
                    {
                        configureParameters?.Invoke(command);
                        return command.ExecuteScalar();
                    }
                }
                catch (SqlException ex)
                {
                    throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
                }
            }

            try
            {
                using (SqlConnection connection = OpenConnection())
                using (SqlCommand command = CreateCommand(sql, connection, null))
                {
                    configureParameters?.Invoke(command);
                    return command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
            }
        }

        public IList<T> ExecuteReader<T>(
            string sql,
            Func<IDataRecord, T> map,
            Action<SqlCommand> configureParameters = null,
            CommandBehavior behavior = CommandBehavior.Default,
            SqlConnection existingConnection = null,
            SqlTransaction existingTransaction = null,
            string operationName = null)
        {
            if (map == null) throw new ArgumentNullException("map");
            string op = operationName ?? "DatabaseService.ExecuteReader";
            var results = new List<T>();

            if (existingConnection != null)
            {
                try
                {
                    using (SqlCommand command = CreateCommand(sql, existingConnection, existingTransaction))
                    {
                        configureParameters?.Invoke(command);
                        using (SqlDataReader reader = command.ExecuteReader(behavior))
                        {
                            while (reader.Read())
                            {
                                results.Add(map(reader));
                            }
                        }
                    }
                    return results;
                }
                catch (SqlException ex)
                {
                    throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
                }
            }

            try
            {
                using (SqlConnection connection = OpenConnection())
                using (SqlCommand command = CreateCommand(sql, connection, null))
                {
                    configureParameters?.Invoke(command);
                    using (SqlDataReader reader = command.ExecuteReader(behavior))
                    {
                        while (reader.Read())
                        {
                            results.Add(map(reader));
                        }
                    }
                }
                return results;
            }
            catch (SqlException ex)
            {
                throw DataAccessExceptionHandler.TranslateAndLog(op, ex);
            }
        }

        public T ExecuteSingle<T>(
            string sql,
            Func<IDataRecord, T> map,
            Action<SqlCommand> configureParameters = null,
            SqlConnection existingConnection = null,
            SqlTransaction existingTransaction = null,
            string operationName = null) where T : class
        {
            IList<T> items = ExecuteReader(
                sql,
                map,
                configureParameters,
                CommandBehavior.SingleRow,
                existingConnection,
                existingTransaction,
                operationName ?? "DatabaseService.ExecuteSingle");

            return items.Count > 0 ? items[0] : null;
        }

        private static SqlCommand CreateCommand(string sql, SqlConnection connection, SqlTransaction transaction)
        {
            var command = new SqlCommand(sql, connection);
            if (transaction != null)
                command.Transaction = transaction;
            return command;
        }

        private static void SafeRollback(SqlTransaction transaction)
        {
            try
            {
                if (transaction != null && transaction.Connection != null)
                {
                    transaction.Rollback();
                }
            }
            catch
            {
                // Ignore rollback failure when connection is already closed.
            }
        }

        private static bool IsValidDatabaseName(string databaseName)
        {
            foreach (char ch in databaseName)
            {
                if (!char.IsLetterOrDigit(ch) && ch != '_' && ch != '-')
                    return false;
            }
            return databaseName.Length > 0 && databaseName.Length <= 128;
        }
    }
}
