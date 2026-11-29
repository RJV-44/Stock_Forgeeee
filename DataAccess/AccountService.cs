using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Stock_Forgeeee.DataAccess
{
    public sealed class AccountService
    {
        private readonly string _connectionString;

        public AccountService()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["StockForgeDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException("The StockForgeDb connection string is missing.");
            _connectionString = settings.ConnectionString;
        }

        public string Register(string storeName, string ownerName, string email, string phone,
            string category, string password)
        {
            if (storeName.Length > 150 || ownerName.Length > 100 || email.Length > 100 ||
                phone.Length > 25 || category.Length > 50)
                throw new ArgumentException("One or more registration fields are too long.");

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int roleId;
                        using (var roleCommand = new SqlCommand(
                            @"SELECT TOP (1) RoleId FROM dbo.Roles
                              WHERE RoleName IN (N'Store Manager', N'Manager')
                              ORDER BY CASE WHEN RoleName = N'Store Manager' THEN 0 ELSE 1 END;",
                            connection, transaction))
                        {
                            object result = roleCommand.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                roleId = 2;
                            else
                                roleId = Convert.ToInt32(result);
                        }

                        using (var userCommand = new SqlCommand(
                            @"INSERT INTO dbo.Users
                              (FullName, Email, PasswordHash, RoleId, Phone, IsActive)
                              OUTPUT INSERTED.UserId
                              VALUES (@FullName, @Email, @PasswordHash, @RoleId, @Phone, 1);",
                            connection, transaction))
                        {
                            userCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = ownerName;
                            userCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.ToLowerInvariant();
                            userCommand.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value =
                                AuthService.HashPassword(password);
                            userCommand.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;
                            userCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value =
                                string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;

                            object inserted = userCommand.ExecuteScalar();
                            if (inserted == null)
                                throw new InvalidOperationException("Registration did not create a user.");
                        }

                        using (var registrationCommand = new SqlCommand(
                            @"INSERT INTO dbo.StoreRegistrations
                              (StoreName, OwnerName, Email, Phone, Category, RegistrationStatus, TermsAccepted)
                              VALUES (@StoreName, @OwnerName, @Email, @Phone, @Category, N'Approved', 1);",
                            connection, transaction))
                        {
                            registrationCommand.Parameters.Add("@StoreName", SqlDbType.NVarChar, 150).Value = storeName;
                            registrationCommand.Parameters.Add("@OwnerName", SqlDbType.NVarChar, 100).Value = ownerName;
                            registrationCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.ToLowerInvariant();
                            registrationCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value =
                                string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
                            registrationCommand.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;
                            registrationCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return null;
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        if (ex.Number == 2601 || ex.Number == 2627)
                            return "An account with this email already exists.";
                        return "Registration could not be completed due to a database error.";
                    }
                }
            }
        }

        public string CreatePasswordReset(string email, Uri resetBaseUri)
        {
            int userId = 0;
            string userEmail = null;
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"SELECT TOP (1) UserId, Email FROM dbo.Users
                  WHERE LOWER(Email) = LOWER(@Email) AND IsActive = 1;",
                connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.Read())
                    {
                        userId = reader.GetInt32(0);
                        userEmail = reader.GetString(1);
                    }
                }
            }

            if (userId == 0)
                return null;

            byte[] randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(randomBytes);
            string token = ToUrlSafeBase64(randomBytes);
            string tokenHash = ComputeSha256(token);

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (var invalidate = new SqlCommand(
                        @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                          WHERE UserId = @UserId AND IsUsed = 0;",
                        connection, transaction))
                    {
                        invalidate.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        invalidate.ExecuteNonQuery();
                    }

                    using (var insert = new SqlCommand(
                        @"INSERT INTO dbo.PasswordResetTokens
                          (UserId, ResetToken, ExpiresAt, IsUsed)
                          VALUES (@UserId, @ResetToken, @ExpiresAt, 0);",
                        connection, transaction))
                    {
                        insert.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        insert.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash;
                        insert.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2).Value =
                            DateTime.UtcNow.AddMinutes(ReadResetLifetimeMinutes());
                        insert.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }

            UriBuilder builder = new UriBuilder(resetBaseUri);
            builder.Path = resetBaseUri.AbsolutePath.EndsWith("/Account/ResetPassword.aspx",
                StringComparison.OrdinalIgnoreCase)
                ? resetBaseUri.AbsolutePath
                : "/Account/ResetPassword.aspx";
            builder.Query = "token=" + Uri.EscapeDataString(token);

            SendResetEmail(userEmail, builder.Uri.AbsoluteUri);
            return builder.Uri.AbsoluteUri;
        }

        public bool ResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token) || newPassword.Length < 8)
                return false;

            string tokenHash = ComputeSha256(token);
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    int userId = 0;
                    using (var lookup = new SqlCommand(
                        @"SELECT TOP (1) UserId FROM dbo.PasswordResetTokens
                          WHERE ResetToken = @ResetToken
                            AND IsUsed = 0
                            AND ExpiresAt > GETUTCDATE();",
                        connection, transaction))
                    {
                        lookup.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash;
                        object result = lookup.ExecuteScalar();
                        if (result == null)
                        {
                            transaction.Rollback();
                            return false;
                        }
                        userId = Convert.ToInt32(result);
                    }

                    using (var passwordCommand = new SqlCommand(
                        @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                          WHERE UserId = @UserId;",
                        connection, transaction))
                    {
                        passwordCommand.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value =
                            AuthService.HashPassword(newPassword);
                        passwordCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        passwordCommand.ExecuteNonQuery();
                    }

                    using (var invalidate = new SqlCommand(
                        @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                          WHERE ResetToken = @ResetToken;",
                        connection, transaction))
                    {
                        invalidate.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash;
                        invalidate.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            }
        }

        public bool GetProfile(int userId, out string fullName, out string email, out string phone,
            out string profilePic, out string roleName, out bool isActive,
            out DateTime? lastLoginAt, out DateTime createdAt)
        {
            fullName = email = phone = profilePic = roleName = null;
            isActive = false;
            lastLoginAt = null;
            createdAt = DateTime.MinValue;

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"SELECT u.FullName, u.Email, u.Phone, u.ProfilePic, u.IsActive,
                         u.LastLoginAt, u.CreatedAt, r.RoleName
                  FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                  WHERE u.UserId = @UserId;",
                connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                        return false;

                    fullName = reader.GetString(0);
                    email = reader.GetString(1);
                    phone = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                    profilePic = reader.IsDBNull(3) ? null : reader.GetString(3);
                    isActive = reader.GetBoolean(4);
                    lastLoginAt = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5);
                    createdAt = reader.GetDateTime(6);
                    roleName = reader.GetString(7);
                    return true;
                }
            }
        }

        public bool UpdateProfile(int userId, string fullName, string phone, string profilePic)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"UPDATE dbo.Users
                  SET FullName = @FullName,
                      Phone = @Phone,
                      ProfilePic = @ProfilePic,
                      UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;",
                connection))
            {
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value =
                    string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
                command.Parameters.Add("@ProfilePic", SqlDbType.NVarChar, 255).Value =
                    string.IsNullOrWhiteSpace(profilePic) ? (object)DBNull.Value : profilePic;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            string currentHash = null;
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId;",
                connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    currentHash = result.ToString();
            }

            if (!AuthService.VerifyPassword(currentPassword, currentHash))
                return false;

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;",
                connection))
            {
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value =
                    AuthService.HashPassword(newPassword);
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private void SendResetEmail(string email, string resetUrl)
        {
            bool enabled;
            if (!bool.TryParse(ConfigurationManager.AppSettings["PasswordResetEmailEnabled"], out enabled) || !enabled)
                return;

            string host = ConfigurationManager.AppSettings["SmtpHost"];
            if (string.IsNullOrWhiteSpace(host))
                return;

            int port;
            int.TryParse(ConfigurationManager.AppSettings["SmtpPort"], out port);
            if (port <= 0)
                port = 587;

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(
                    ConfigurationManager.AppSettings["SmtpFrom"] ?? "no-reply@stockforge.local");
                message.To.Add(email);
                message.Subject = "StockForge password reset";
                message.Body = "Reset your StockForge password using this link:\r\n" + resetUrl +
                               "\r\nThis link expires soon.";
                message.IsBodyHtml = false;

                using (var smtp = new SmtpClient(host, port))
                {
                    smtp.EnableSsl = true;
                    string username = ConfigurationManager.AppSettings["SmtpUsername"];
                    string password = ConfigurationManager.AppSettings["SmtpPassword"];
                    if (!string.IsNullOrWhiteSpace(username))
                        smtp.Credentials = new NetworkCredential(username, password);
                    smtp.Send(message);
                }
            }
        }

        private static int ReadResetLifetimeMinutes()
        {
            int minutes;
            return int.TryParse(ConfigurationManager.AppSettings["PasswordResetLifetimeMinutes"], out minutes) &&
                   minutes > 0
                ? minutes
                : 60;
        }

        private static string ComputeSha256(string value)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private static string ToUrlSafeBase64(byte[] bytes)
        {
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }
    }
}
