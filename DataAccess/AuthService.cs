using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Stock_Forgeeee.DataAccess
{
    public sealed class AuthUser
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
    }

    public sealed class AuthResult
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public AuthUser User { get; set; }
    }

    public sealed class AuthService
    {
        private const int HashIterations = 100000;
        private readonly DatabaseService _db;

        public AuthService()
            : this(new DatabaseService())
        {
        }

        public AuthService(DatabaseService db)
        {
            _db = db ?? throw new ArgumentNullException("db");
        }

        public AuthResult Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return new AuthResult { Message = "Email and password are required." };

            email = email.Trim();

            try
            {
                int failedAttempts = Convert.ToInt32(_db.ExecuteScalar(
                    @"SELECT COUNT(*) FROM dbo.UserLoginHistory
                      WHERE LOWER(Email) = LOWER(@Email)
                        AND Status = 'Failed'
                        AND LoginAt >= DATEADD(MINUTE, -15, GETDATE());",
                    cmd => cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email,
                    operationName: "AuthService.Authenticate.CheckLockout"));

                int maxFailures = ReadAppSetting("AuthMaxFailedAttempts", 5);
                if (failedAttempts >= maxFailures)
                {
                    RecordLoginAttempt(null, email, "Locked");
                    return new AuthResult { Message = "This account is temporarily locked. Try again after 15 minutes." };
                }

                AuthUser user = null;
                string passwordHash = null;
                bool isActive = false;

                using (SqlConnection connection = _db.OpenConnection())
                using (var command = new SqlCommand(
                    @"SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.IsActive, r.RoleName
                      FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                      WHERE LOWER(u.Email) = LOWER(@Email);",
                    connection))
                {
                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            user = new AuthUser
                            {
                                UserId = reader.GetInt32Value("UserId"),
                                FullName = reader.GetStringValue("FullName"),
                                Email = reader.GetStringValue("Email"),
                                RoleName = reader.GetStringValue("RoleName")
                            };
                            passwordHash = reader.GetStringValue("PasswordHash");
                            isActive = reader.GetBooleanValue("IsActive");
                        }
                    }
                }

                if (user == null)
                {
                    RecordLoginAttempt(null, email, "Failed");
                    return new AuthResult { Message = "Invalid email or password." };
                }

                if (!isActive)
                {
                    RecordLoginAttempt(user.UserId, email, "Inactive");
                    return new AuthResult { Message = "This account is inactive." };
                }

                bool passwordMatches = VerifyPassword(password, passwordHash);
                if (!passwordMatches)
                {
                    RecordLoginAttempt(user.UserId, email, "Failed");
                    return new AuthResult { Message = "Invalid email or password." };
                }

                // Upgrade legacy seed passwords to the secure PBKDF2 format after one successful login.
                if (!passwordHash.StartsWith("SF1;", StringComparison.Ordinal))
                    UpdatePasswordHash(user.UserId, HashPassword(password));

                _db.ExecuteNonQuery(
                    @"UPDATE dbo.Users SET LastLoginAt = GETDATE(), UpdatedAt = GETDATE()
                      WHERE UserId = @UserId;",
                    cmd => cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId,
                    operationName: "AuthService.Authenticate.UpdateLastLogin");

                RecordLoginAttempt(user.UserId, email, "Success");
                return new AuthResult { Succeeded = true, User = user };
            }
            catch (DataAccessException ex)
            {
                return new AuthResult { Message = ex.UserMessage };
            }
            catch (SqlException ex)
            {
                DataAccessException translated = DataAccessExceptionHandler.TranslateAndLog("AuthService.Authenticate", ex);
                return new AuthResult { Message = translated.UserMessage };
            }
        }

        public void RecordLogout(int? userId, string email)
        {
            _db.ExecuteNonQuery(
                @"UPDATE dbo.UserLoginHistory
                  SET LogoutAt = GETDATE()
                  WHERE LoginHistoryId = (
                      SELECT TOP (1) LoginHistoryId FROM dbo.UserLoginHistory
                      WHERE (@UserId IS NULL OR UserId = @UserId)
                        AND LOWER(Email) = LOWER(@Email)
                        AND Status = 'Success'
                      ORDER BY LoginAt DESC);",
                cmd =>
                {
                    cmd.AddNullableIntParameter("@UserId", userId);
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email ?? string.Empty;
                },
                operationName: "AuthService.RecordLogout");
        }

        private void RecordLoginAttempt(int? userId, string email, string status)
        {
            _db.ExecuteNonQuery(
                @"INSERT INTO dbo.UserLoginHistory (UserId, Email, IpAddress, Status)
                  VALUES (@UserId, @Email, @IpAddress, @Status);",
                cmd =>
                {
                    cmd.AddNullableIntParameter("@UserId", userId);
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    cmd.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 50).Value =
                        System.Web.HttpContext.Current != null
                            ? (System.Web.HttpContext.Current.Request.UserHostAddress ?? string.Empty)
                            : string.Empty;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                },
                operationName: "AuthService.RecordLoginAttempt");
        }

        private void UpdatePasswordHash(int userId, string passwordHash)
        {
            _db.ExecuteNonQuery(
                @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;",
                cmd =>
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                },
                operationName: "AuthService.UpdatePasswordHash");
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] hash;
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, HashIterations))
                hash = deriveBytes.GetBytes(32);

            return "SF1;" + HashIterations + ";" + Convert.ToBase64String(salt) + ";" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string encodedHash)
        {
            if (string.IsNullOrEmpty(encodedHash) || string.IsNullOrEmpty(password))
                return false;

            if (!encodedHash.StartsWith("SF1;", StringComparison.Ordinal))
                return string.Equals(password, encodedHash, StringComparison.Ordinal);

            string[] parts = encodedHash.Split(';');
            if (parts.Length != 4)
                return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations))
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);
                byte[] actualHash;
                using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations))
                    actualHash = deriveBytes.GetBytes(expectedHash.Length);

                int difference = expectedHash.Length ^ actualHash.Length;
                for (int i = 0; i < expectedHash.Length && i < actualHash.Length; i++)
                    difference |= expectedHash[i] ^ actualHash[i];
                return difference == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static int ReadAppSetting(string key, int defaultValue)
        {
            int value;
            return int.TryParse(ConfigurationManager.AppSettings[key], out value) && value > 0
                ? value
                : defaultValue;
        }
    }
}
