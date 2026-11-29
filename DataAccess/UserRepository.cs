using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class UserSqlEntityMapper : ISoftDeleteSqlEntityMapper<User>
    {
        internal const string SelectJoinedBase =
            @"SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.RoleId,
                     u.Phone, u.ProfilePic, u.Notes, u.IsActive, u.LastLoginAt,
                     u.CreatedAt, u.UpdatedAt, r.RoleName
              FROM dbo.Users u
              INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId";

        public string SelectAllSql
        {
            get { return SelectJoinedBase + " ORDER BY u.UserId;"; }
        }

        public string SelectActiveSql
        {
            get { return SelectJoinedBase + " WHERE u.IsActive = 1 ORDER BY u.UserId;"; }
        }

        public string SelectByIdSql
        {
            get { return SelectJoinedBase + " WHERE u.UserId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Users
                         (FullName, Email, PasswordHash, RoleId, Phone, ProfilePic, Notes, IsActive)
                         VALUES
                         (@FullName, @Email, @PasswordHash, @RoleId, @Phone, @ProfilePic, @Notes, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Users
                         SET FullName = @FullName,
                             Email = @Email,
                             RoleId = @RoleId,
                             Phone = @Phone,
                             ProfilePic = COALESCE(@ProfilePic, ProfilePic),
                             Notes = @Notes,
                             IsActive = @IsActive,
                             UpdatedAt = GETDATE()
                         WHERE UserId = @UserId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Users SET IsActive = 0, UpdatedAt = GETDATE() WHERE UserId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Users SET IsActive = @IsActive, UpdatedAt = GETDATE() WHERE UserId = @Id;"; }
        }

        public User Map(IDataRecord record)
        {
            return new User
            {
                UserId = record.GetInt32Value("UserId"),
                FullName = record.GetStringValue("FullName"),
                Email = record.GetStringValue("Email"),
                PasswordHash = record.GetStringValue("PasswordHash"),
                RoleId = record.GetInt32Value("RoleId"),
                Phone = record.GetStringValue("Phone"),
                ProfilePic = record.GetStringValue("ProfilePic"),
                Notes = record.GetStringValue("Notes"),
                IsActive = record.GetBooleanValue("IsActive", true),
                LastLoginAt = record.GetNullableDateTime("LastLoginAt"),
                CreatedAt = record.GetDateTimeValue("CreatedAt"),
                UpdatedAt = record.GetNullableDateTime("UpdatedAt"),
                RoleName = record.GetOptionalString("RoleName")
            };
        }

        public void AddInsertParameters(SqlCommand command, User entity)
        {
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = (entity.FullName ?? string.Empty).Trim();
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (entity.Email ?? string.Empty).Trim().ToLowerInvariant();
            command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = entity.PasswordHash ?? string.Empty;
            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = entity.RoleId;
            command.AddNullableStringParameter("@Phone", 25, entity.Phone);
            command.AddNullableStringParameter("@ProfilePic", 255, entity.ProfilePic);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, User entity)
        {
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = (entity.FullName ?? string.Empty).Trim();
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = (entity.Email ?? string.Empty).Trim().ToLowerInvariant();
            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = entity.RoleId;
            command.AddNullableStringParameter("@Phone", 25, entity.Phone);
            command.AddNullableStringParameter("@ProfilePic", 255, entity.ProfilePic);
            command.AddNullableStringParameter("@Notes", 500, entity.Notes);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = entity.UserId;
        }
    }

    public sealed class UserRepository : GenericRepository<User>, ISoftDeleteRepository<User>
    {
        public UserRepository() : base(new UserSqlEntityMapper()) { }
        public UserRepository(DatabaseService db) : base(db, new UserSqlEntityMapper()) { }

        public User GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            return Db.ExecuteSingle(
                UserSqlEntityMapper.SelectJoinedBase + " WHERE LOWER(u.Email) = LOWER(@Email);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim(),
                operationName: "UserRepository.GetByEmail");
        }

        public bool ExistsByEmail(string email, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            object count = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE LOWER(Email) = LOWER(@Email) " +
                "AND (@ExcludeId IS NULL OR UserId <> @ExcludeId);",
                cmd =>
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email.Trim();
                    cmd.AddNullableIntParameter("@ExcludeId", excludeUserId);
                },
                operationName: "UserRepository.ExistsByEmail");
            return Convert.ToInt32(count) > 0;
        }

        public int CountActiveAdmins(int? excludeUserId = null)
        {
            object count = Db.ExecuteScalar(
                @"SELECT COUNT(*)
                  FROM dbo.Users u
                  INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                  WHERE u.IsActive = 1
                    AND r.RoleName = N'System Admin'
                    AND (@ExcludeId IS NULL OR u.UserId <> @ExcludeId);",
                cmd => cmd.AddNullableIntParameter("@ExcludeId", excludeUserId),
                operationName: "UserRepository.CountActiveAdmins");
            return Convert.ToInt32(count);
        }

        public IList<UserLoginHistoryEntry> GetLoginHistory(int? userId = null, int top = 50)
        {
            return Db.ExecuteReader(
                @"SELECT TOP (@Top) LoginHistoryId, UserId, Email, LoginAt, LogoutAt, IpAddress, Status
                  FROM dbo.UserLoginHistory
                  WHERE (@UserId IS NULL OR UserId = @UserId)
                  ORDER BY LoginAt DESC, LoginHistoryId DESC;",
                record => new UserLoginHistoryEntry
                {
                    LoginHistoryId = record.GetInt32Value("LoginHistoryId"),
                    UserId = record.GetNullableInt32("UserId"),
                    Email = record.GetStringValue("Email"),
                    LoginAt = record.GetDateTimeValue("LoginAt"),
                    LogoutAt = record.GetNullableDateTime("LogoutAt"),
                    IpAddress = record.GetStringValue("IpAddress"),
                    Status = record.GetStringValue("Status")
                },
                cmd =>
                {
                    cmd.Parameters.Add("@Top", SqlDbType.Int).Value = top > 0 ? top : 50;
                    cmd.AddNullableIntParameter("@UserId", userId);
                },
                operationName: "UserRepository.GetLoginHistory");
        }

        public override int Add(User entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (ExistsByEmail(entity.Email))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "An account with this email address already exists.");
            }
            return base.Add(entity, connection, transaction);
        }

        public override bool Update(User entity, SqlConnection connection, SqlTransaction transaction)
        {
            if (entity == null) throw new ArgumentNullException("entity");
            if (ExistsByEmail(entity.Email, entity.UserId))
            {
                throw new DataAccessException(
                    DataAccessErrorKind.DuplicateKey,
                    "An account with this email address already exists.");
            }

            // Prevent removing/deactivating the last active System Admin
            User existing = GetById(entity.UserId, connection, transaction);
            if (existing != null &&
                string.Equals(existing.RoleName, "System Admin", StringComparison.OrdinalIgnoreCase) &&
                existing.IsActive)
            {
                bool demotingOrDeactivating = !entity.IsActive || entity.RoleId != existing.RoleId;
                if (demotingOrDeactivating && CountActiveAdmins(entity.UserId) == 0)
                {
                    throw new DataAccessException(
                        DataAccessErrorKind.Validation,
                        "Cannot deactivate or demote the last active System Admin account.");
                }
            }

            return base.Update(entity, connection, transaction);
        }

        public override bool Delete(int id, SqlConnection connection, SqlTransaction transaction)
        {
            User existing = GetById(id, connection, transaction);
            if (existing != null &&
                string.Equals(existing.RoleName, "System Admin", StringComparison.OrdinalIgnoreCase) &&
                existing.IsActive &&
                CountActiveAdmins(id) == 0)
            {
                throw new DataAccessException(
                    DataAccessErrorKind.Validation,
                    "Cannot deactivate the last active System Admin account.");
            }
            return base.Delete(id, connection, transaction);
        }
    }
}
