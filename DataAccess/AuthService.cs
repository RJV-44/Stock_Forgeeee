using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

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
        private readonly string _connectionString;

        public AuthService()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["StockForgeDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException("The StockForgeDb connection string is missing.");

            _connectionString = settings.ConnectionString;
        }

        public AuthResult Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return new AuthResult { Message = "Email and password are required." };

            email = email.Trim();

            try
            {
                int failedAttempts;
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    @"SELECT COUNT(*) FROM dbo.UserLoginHistory
                      WHERE LOWER(Email) = LOWER(@Email)
                        AND Status = 'Failed'
                        AND LoginAt >= DATEADD(MINUTE, -15, GETDATE());",
                    connection))
                {
                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    connection.Open();
                    failedAttempts = Convert.ToInt32(command.ExecuteScalar());
                }

                int maxFailures = ReadAppSetting("AuthMaxFailedAttempts", 5);
                if (failedAttempts >= maxFailures)
                {
                    RecordLoginAttempt(null, email, "Locked");
                    return new AuthResult { Message = "This account is temporarily locked. Try again after 15 minutes." };
                }

                AuthUser user = null;
                string passwordHash = null;
                bool isActive = false;

                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    @"SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.IsActive, r.RoleName
                      FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                      WHERE LOWER(u.Email) = LOWER(@Email);",
                    connection))
                {
                    command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            user = new AuthUser
                            {
                                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                RoleName = reader.GetString(reader.GetOrdinal("RoleName"))
                            };
                            passwordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                            isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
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

                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand(
                    @"UPDATE dbo.Users SET LastLoginAt = GETDATE(), UpdatedAt = GETDATE()
                      WHERE UserId = @UserId;", connection))
                {
                    command.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                RecordLoginAttempt(user.UserId, email, "Success");
                return new AuthResult { Succeeded = true, User = user };
            }
            catch (SqlException)
            {
                return new AuthResult { Message = "Unable to connect to the database. Please try again." };
            }
        }

        public void RecordLogout(int? userId, string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"UPDATE dbo.UserLoginHistory
                  SET LogoutAt = GETDATE()
                  WHERE LoginHistoryId = (
                      SELECT TOP (1) LoginHistoryId FROM dbo.UserLoginHistory
                      WHERE (@UserId IS NULL OR UserId = @UserId)
                        AND LOWER(Email) = LOWER(@Email)
                        AND Status = 'Success'
                      ORDER BY LoginAt DESC);",
                connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email ?? string.Empty;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void RecordLoginAttempt(int? userId, string email, string status)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"INSERT INTO dbo.UserLoginHistory (UserId, Email, IpAddress, Status)
                  VALUES (@UserId, @Email, @IpAddress, @Status);",
                connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                command.Parameters.Add("@IpAddress", SqlDbType.NVarChar, 50).Value =
                    System.Web.HttpContext.Current != null
                        ? (System.Web.HttpContext.Current.Request.UserHostAddress ?? string.Empty)
                        : string.Empty;
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = status;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void UpdatePasswordHash(int userId, string passwordHash)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(
                @"UPDATE dbo.Users SET PasswordHash = @PasswordHash, UpdatedAt = GETDATE()
                  WHERE UserId = @UserId;", connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                connection.Open();
                command.ExecuteNonQuery();
            }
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