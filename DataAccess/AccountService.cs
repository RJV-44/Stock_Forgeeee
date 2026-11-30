using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Stock_Forgeeee.DataAccess
{
    public sealed class AccountService
    {
        private readonly DatabaseService _db;

        public AccountService()
            : this(new DatabaseService())
        {
        }

        public AccountService(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException("db");
        }

        public string Register(string storeName, string ownerName, string email, string phone,
            string category, string password)
        {
            if (storeName.Length > 150 || ownerName.Length > 100 || email.Length > 100 ||
                phone.Length > 25 || category.Length > 50)
                throw new ArgumentException("One or more registration fields are too long.");

            try
            {
                EnsureStoreRegistrationsSchema();

                return _db.ExecuteInTransaction((connection, transaction) =>
                {
                    object roleObj = _db.ExecuteScalar(
                        @"SELECT TOP (1) RoleId FROM dbo.Roles
                          WHERE RoleName IN (N'Store Manager', N'Manager')
                          ORDER BY CASE WHEN RoleName = N'Store Manager' THEN 0 ELSE 1 END;",
                        existingConnection: connection,
                        existingTransaction: transaction,
                        operationName: "AccountService.Register.LookupRole");
                    int roleId = (roleObj == null || roleObj == DBNull.Value) ? 2 : Convert.ToInt32(roleObj);

                    object inserted = _db.ExecuteScalar(
                        @"INSERT INTO dbo.Users
                          (FullName, Email, PasswordHash, RoleId, Phone, IsActive)
                          OUTPUT INSERTED.UserId
                          VALUES (@FullName, @Email, @PasswordHash, @RoleId, @Phone, 1);",
                        cmd =>
                        {
                            cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = ownerName;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.ToLowerInvariant();
                            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = AuthService.HashPassword(password);
                            cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;
                            cmd.AddNullableStringParameter("@Phone", 25, phone);
                        },
                        connection,
                        transaction,
                        "AccountService.Register.InsertUser");

                    if (inserted == null)
                        throw new InvalidOperationException("Registration did not create a user.");

                    _db.ExecuteNonQuery(
                        @"INSERT INTO dbo.StoreRegistrations
                          (StoreName, OwnerName, Email, Phone, Category, RegistrationStatus, TermsAccepted)
                          VALUES (@StoreName, @OwnerName, @Email, @Phone, @Category, N'Approved', 1);",
                        cmd =>
                        {
                            cmd.Parameters.Add("@StoreName", SqlDbType.NVarChar, 150).Value = storeName;
                            cmd.Parameters.Add("@OwnerName", SqlDbType.NVarChar, 100).Value = ownerName;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.ToLowerInvariant();
                            cmd.AddNullableStringParameter("@Phone", 25, phone);
                            cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;
                        },
                        connection,
                        transaction,
                        "AccountService.Register.InsertStore");

                    return (string)null;
                }, "AccountService.Register");
            }
            catch (DataAccessException ex)
            {
                return ex.UserMessage;
            }
        }

        private void EnsureStoreRegistrationsSchema()
        {
            const string ddl = @"
IF OBJECT_ID('dbo.StoreRegistrations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StoreRegistrations
    (
        RegistrationId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StoreRegistrations PRIMARY KEY,
        StoreName          NVARCHAR(150)     NOT NULL,
        OwnerName          NVARCHAR(100)     NOT NULL,
        Email              NVARCHAR(100)     NOT NULL,
        Phone              NVARCHAR(25)      NULL,
        Category           NVARCHAR(50)      NULL,
        RegistrationStatus NVARCHAR(30)      NOT NULL CONSTRAINT DF_StoreRegistrations_Status DEFAULT ('Approved'),
        TermsAccepted      BIT               NOT NULL CONSTRAINT DF_StoreRegistrations_Terms DEFAULT (1),
        RegisteredAt       DATETIME2         NOT NULL CONSTRAINT DF_StoreRegistrations_RegisteredAt DEFAULT (GETDATE())
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.StoreRegistrations', 'Category') IS NULL
        ALTER TABLE dbo.StoreRegistrations ADD Category NVARCHAR(50) NULL;
    IF COL_LENGTH('dbo.StoreRegistrations', 'RegistrationStatus') IS NULL
        ALTER TABLE dbo.StoreRegistrations ADD RegistrationStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_StoreRegistrations_Status DEFAULT ('Approved');
    IF COL_LENGTH('dbo.StoreRegistrations', 'TermsAccepted') IS NULL
        ALTER TABLE dbo.StoreRegistrations ADD TermsAccepted BIT NOT NULL CONSTRAINT DF_StoreRegistrations_Terms DEFAULT (1);
    IF COL_LENGTH('dbo.StoreRegistrations', 'RegisteredAt') IS NULL
        ALTER TABLE dbo.StoreRegistrations ADD RegisteredAt DATETIME2 NOT NULL CONSTRAINT DF_StoreRegistrations_RegisteredAt DEFAULT (GETDATE());
END";

            _db.ExecuteNonQuery(ddl, operationName: "AccountService.EnsureStoreRegistrationsSchema");
        }

        public string CreatePasswordReset(string email, Uri resetBaseUri)
        {
            int userId = 0;
            string userEmail = null;

            using (SqlConnection connection = _db.OpenConnection())
            using (var command = new SqlCommand(
                @"SELECT TOP (1) UserId, Email FROM dbo.Users
                  WHERE LOWER(Email) = LOWER(@Email) AND IsActive = 1;",
                connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.Read())
                    {
                        userId = reader.GetInt32Value("UserId");
                        userEmail = reader.GetStringValue("Email");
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

            _db.ExecuteInTransaction((connection, transaction) =>
            {
                _db.ExecuteNonQuery(
                    @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                      WHERE UserId = @UserId AND IsUsed = 0;",
                    cmd => cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId,
                    connection,
                    transaction,
                    "AccountService.CreatePasswordReset.InvalidateOld");

                _db.ExecuteNonQuery(
                    @"INSERT INTO dbo.PasswordResetTokens
                      (UserId, ResetToken, ExpiresAt, IsUsed)
                      VALUES (@UserId, @ResetToken, @ExpiresAt, 0);",
                    cmd =>
                    {
                        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash;
                        cmd.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2).Value =
                            DateTime.UtcNow.AddMinutes(ReadResetLifetimeMinutes());
                    },
                    connection,
                    transaction,
                    "AccountService.CreatePasswordReset.InsertToken");
            }, "AccountService.CreatePasswordReset");

            var builder = new UriBuilder(resetBaseUri);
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

            return _db.ExecuteInTransaction((connection, transaction) =>
            {
                object result = _db.ExecuteScalar(
                    @"SELECT TOP (1) UserId FROM dbo.PasswordResetTokens
                      WHERE ResetToken = @ResetToken
                        AND IsUsed = 0
                        AND ExpiresAt > GETUTCDATE();",
                    cmd => cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash,
                    connection,
                    transaction,
                    "AccountService.ResetPassword.LookupToken");

                if (result == null || result == DBNull.Value)
                    return false;

                int userId = Convert.ToInt32(result);

                _db.ExecuteNonQuery(
                    @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                      WHERE UserId = @UserId;",
                    cmd =>
                    {
                        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = AuthService.HashPassword(newPassword);
                        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    },
                    connection,
                    transaction,
                    "AccountService.ResetPassword.UpdatePassword");

                _db.ExecuteNonQuery(
                    @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                      WHERE ResetToken = @ResetToken;",
                    cmd => cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = tokenHash,
                    connection,
                    transaction,
                    "AccountService.ResetPassword.InvalidateToken");

                return true;
            }, "AccountService.ResetPassword");
        }

        public bool GetProfile(int userId, out string fullName, out string email, out string phone,
            out string profilePic, out string roleName, out bool isActive,
            out DateTime? lastLoginAt, out DateTime createdAt)
        {
            fullName = email = phone = profilePic = roleName = null;
            isActive = false;
            lastLoginAt = null;
            createdAt = DateTime.MinValue;

            using (SqlConnection connection = _db.OpenConnection())
            using (var command = new SqlCommand(
                @"SELECT u.FullName, u.Email, u.Phone, u.ProfilePic, u.IsActive,
                         u.LastLoginAt, u.CreatedAt, r.RoleName
                  FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                  WHERE u.UserId = @UserId;",
                connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                        return false;

                    fullName = reader.GetStringValue("FullName");
                    email = reader.GetStringValue("Email");
                    phone = reader.GetStringValue("Phone") ?? string.Empty;
                    profilePic = reader.GetStringValue("ProfilePic");
                    isActive = reader.GetBooleanValue("IsActive");
                    lastLoginAt = reader.GetNullableDateTime("LastLoginAt");
                    createdAt = reader.GetDateTimeValue("CreatedAt");
                    roleName = reader.GetStringValue("RoleName");
                    return true;
                }
            }
        }

        public bool UpdateProfile(int userId, string fullName, string phone, string profilePic)
        {
            return _db.ExecuteNonQuery(
                @"UPDATE dbo.Users
                  SET FullName = @FullName,
                      Phone = @Phone,
                      ProfilePic = COALESCE(@ProfilePic, ProfilePic),
                      UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;",
                cmd =>
                {
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                    cmd.AddNullableStringParameter("@Phone", 25, phone);
                    cmd.AddNullableStringParameter("@ProfilePic", 255, profilePic);
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                },
                operationName: "AccountService.UpdateProfile") > 0;
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            object result = _db.ExecuteScalar(
                @"SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId;",
                cmd => cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId,
                operationName: "AccountService.ChangePassword.Lookup");

            string currentHash = result == null ? null : result.ToString();
            if (!AuthService.VerifyPassword(currentPassword, currentHash))
                return false;

            return _db.ExecuteNonQuery(
                @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;",
                cmd =>
                {
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = AuthService.HashPassword(newPassword);
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                },
                operationName: "AccountService.ChangePassword.Update") > 0;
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
