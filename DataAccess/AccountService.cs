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

        public bool SendPasswordResetOtp(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int userId = 0;
            string userEmail = null;

            using (SqlConnection connection = _db.OpenConnection())
            using (var command = new SqlCommand(
                @"SELECT TOP (1) UserId, Email FROM dbo.Users
                  WHERE LOWER(Email) = LOWER(@Email) AND IsActive = 1;",
                connection))
            {
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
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
                return false;

            // Generate cryptographically secure 6-digit numeric OTP
            string otp = GenerateSecureOtp();
            string otpHash = ComputeSha256(otp);
            int lifetimeMinutes = ReadOtpLifetimeMinutes();

            _db.ExecuteInTransaction((connection, transaction) =>
            {
                _db.ExecuteNonQuery(
                    @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                      WHERE UserId = @UserId AND IsUsed = 0;",
                    cmd => cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId,
                    connection,
                    transaction,
                    "AccountService.SendPasswordResetOtp.InvalidateOld");

                _db.ExecuteNonQuery(
                    @"INSERT INTO dbo.PasswordResetTokens
                      (UserId, ResetToken, ExpiresAt, IsUsed)
                      VALUES (@UserId, @ResetToken, @ExpiresAt, 0);",
                    cmd =>
                    {
                        cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = otpHash;
                        cmd.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2).Value =
                            DateTime.UtcNow.AddMinutes(lifetimeMinutes);
                    },
                    connection,
                    transaction,
                    "AccountService.SendPasswordResetOtp.InsertToken");
            }, "AccountService.SendPasswordResetOtp");

            SendOtpEmail(userEmail, otp, lifetimeMinutes);
            return true;
        }

        public bool ResetPasswordWithOtp(string email, string otp, string newPassword, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(otp) || otp.Trim().Length != 6)
            {
                errorMessage = "Please enter a valid 6-digit verification code.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                errorMessage = "Password must be at least 8 characters.";
                return false;
            }

            string otpHash = ComputeSha256(otp.Trim());
            string localError = null;

            bool success = _db.ExecuteInTransaction((connection, transaction) =>
            {
                object result = _db.ExecuteScalar(
                    @"SELECT TOP (1) t.UserId 
                      FROM dbo.PasswordResetTokens t
                      INNER JOIN dbo.Users u ON t.UserId = u.UserId
                      WHERE LOWER(u.Email) = LOWER(@Email)
                        AND t.ResetToken = @ResetToken
                        AND t.IsUsed = 0
                        AND t.ExpiresAt > GETUTCDATE();",
                    cmd =>
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
                        cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = otpHash;
                    },
                    connection,
                    transaction,
                    "AccountService.ResetPasswordWithOtp.Lookup");

                if (result == null || result == DBNull.Value)
                {
                    localError = "Invalid or expired OTP code. Please request a new code.";
                    return false;
                }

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
                    "AccountService.ResetPasswordWithOtp.UpdatePassword");

                _db.ExecuteNonQuery(
                    @"UPDATE dbo.PasswordResetTokens SET IsUsed = 1
                      WHERE ResetToken = @ResetToken;",
                    cmd => cmd.Parameters.Add("@ResetToken", SqlDbType.NVarChar, 128).Value = otpHash,
                    connection,
                    transaction,
                    "AccountService.ResetPasswordWithOtp.InvalidateToken");

                return true;
            }, "AccountService.ResetPasswordWithOtp");

            if (!success && string.IsNullOrEmpty(localError))
            {
                errorMessage = "Unable to reset password. Please try again.";
            }
            else
            {
                errorMessage = localError;
            }

            return success;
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

        private static string GenerateSecureOtp()
        {
            byte[] bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            uint randomUInt = BitConverter.ToUInt32(bytes, 0);
            int code = (int)(100000 + (randomUInt % 900000));
            return code.ToString("D6");
        }

        private static int ReadOtpLifetimeMinutes()
        {
            int minutes;
            return int.TryParse(ConfigurationManager.AppSettings["PasswordResetLifetimeMinutes"], out minutes) && minutes > 0
                ? Math.Min(minutes, 15) // Maximum 15 mins for OTP
                : 10; // Default 10 mins
        }

        private void SendOtpEmail(string email, string otp, int lifetimeMinutes)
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
                    ConfigurationManager.AppSettings["SmtpFrom"] ?? "no-reply@stockforge.local", "StockForge Security");
                message.To.Add(email);
                message.Subject = "StockForge - Password Reset Verification Code: " + otp;
                
                message.IsBodyHtml = true;
                message.Body = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body { font-family: 'Segoe UI', Arial, sans-serif; background-color: #f8fafc; margin: 0; padding: 20px; }
        .card { max-width: 500px; margin: 0 auto; background: #ffffff; border-radius: 10px; border: 1px solid #e2e8f0; padding: 32px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }
        .header { display: flex; align-items: center; margin-bottom: 24px; }
        .logo-box { background: #006C44; color: #ffffff; width: 32px; height: 32px; border-radius: 6px; display: inline-flex; align-items: center; justify-content: center; font-weight: bold; font-size: 16px; margin-right: 10px; }
        .brand { font-size: 20px; font-weight: bold; color: #111827; }
        .title { font-size: 18px; font-weight: 600; color: #1e293b; margin-bottom: 12px; }
        .text { font-size: 14px; color: #475569; line-height: 1.6; margin-bottom: 20px; }
        .otp-box { background: #e8f7ed; border: 2px dashed #006C44; border-radius: 8px; padding: 18px; text-align: center; margin: 24px 0; }
        .otp-code { font-size: 32px; font-weight: 800; letter-spacing: 8px; color: #006C44; }
        .warning { font-size: 12px; color: #64748b; margin-top: 20px; border-top: 1px solid #e2e8f0; padding-top: 16px; }
    </style>
</head>
<body>
    <div class='card'>
        <div class='header'>
            <span class='logo-box'>S</span>
            <span class='brand'>StockForge</span>
        </div>
        <div class='title'>Password Reset Verification Code</div>
        <div class='text'>
            We received a request to reset your password. Use the verification code below to complete the reset process:
        </div>
        <div class='otp-box'>
            <div class='otp-code'>" + otp + @"</div>
        </div>
        <div class='text'>
            This code will expire in <strong>" + lifetimeMinutes + @" minutes</strong>.
            If you did not request this code, you can safely ignore this email. Your account remains secure.
        </div>
        <div class='warning'>
            Never share this OTP code with anyone. StockForge staff will never ask for your code.
        </div>
    </div>
</body>
</html>";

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
