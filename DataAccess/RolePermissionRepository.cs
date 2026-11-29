using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class RoleSqlEntityMapper : ISoftDeleteSqlEntityMapper<Role>
    {
        private const string Columns = "RoleId, RoleName, Description, IsActive, CreatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Roles ORDER BY RoleId;"; }
        }

        public string SelectActiveSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Roles WHERE IsActive = 1 ORDER BY RoleId;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Roles WHERE RoleId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Roles (RoleName, Description, IsActive)
                         VALUES (@RoleName, @Description, @IsActive);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Roles
                         SET RoleName = @RoleName,
                             Description = @Description,
                             IsActive = @IsActive
                         WHERE RoleId = @RoleId;";
            }
        }

        public string DeleteSql
        {
            get { return "UPDATE dbo.Roles SET IsActive = 0 WHERE RoleId = @Id;"; }
        }

        public string SetActiveStatusSql
        {
            get { return "UPDATE dbo.Roles SET IsActive = @IsActive WHERE RoleId = @Id;"; }
        }

        public Role Map(IDataRecord record)
        {
            return new Role
            {
                RoleId = record.GetInt32Value("RoleId"),
                RoleName = record.GetStringValue("RoleName"),
                Description = record.GetStringValue("Description"),
                IsActive = record.GetBooleanValue("IsActive", true),
                CreatedAt = record.GetDateTimeValue("CreatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Role entity)
        {
            command.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = (entity.RoleName ?? string.Empty).Trim();
            command.AddNullableStringParameter("@Description", 255, entity.Description);
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = entity.IsActive;
        }

        public void AddUpdateParameters(SqlCommand command, Role entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = entity.RoleId;
        }
    }

    public sealed class RolePermissionRepository : GenericRepository<Role>, ISoftDeleteRepository<Role>
    {
        public RolePermissionRepository() : base(new RoleSqlEntityMapper()) { }
        public RolePermissionRepository(DatabaseService db) : base(db, new RoleSqlEntityMapper()) { }

        public Role GetByName(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return null;
            return Db.ExecuteSingle(
                "SELECT RoleId, RoleName, Description, IsActive, CreatedAt FROM dbo.Roles WHERE LOWER(RoleName) = LOWER(@RoleName);",
                Mapper.Map,
                cmd => cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = roleName.Trim(),
                operationName: "RolePermissionRepository.GetByName");
        }

        public IList<Permission> GetAllPermissions()
        {
            return Db.ExecuteReader(
                "SELECT PermissionId, ModuleName, PermissionKey, ActionName, Description " +
                "FROM dbo.Permissions ORDER BY ModuleName, PermissionId;",
                record => new Permission
                {
                    PermissionId = record.GetInt32Value("PermissionId"),
                    ModuleName = record.GetStringValue("ModuleName"),
                    PermissionKey = record.GetStringValue("PermissionKey"),
                    ActionName = record.GetStringValue("ActionName"),
                    Description = record.GetStringValue("Description")
                },
                operationName: "RolePermissionRepository.GetAllPermissions");
        }

        public IList<RolePermission> GetPermissionsForRole(int roleId)
        {
            return Db.ExecuteReader(
                @"SELECT ISNULL(rp.RolePermissionId, 0) AS RolePermissionId,
                         @RoleId AS RoleId,
                         p.PermissionId,
                         ISNULL(rp.IsGranted, CAST(0 AS BIT)) AS IsGranted,
                         ISNULL(rp.UpdatedAt, GETDATE()) AS UpdatedAt,
                         r.RoleName,
                         p.ModuleName,
                         p.PermissionKey,
                         p.ActionName,
                         p.Description
                  FROM dbo.Permissions p
                  CROSS JOIN dbo.Roles r
                  LEFT JOIN dbo.RolePermissions rp ON rp.PermissionId = p.PermissionId AND rp.RoleId = r.RoleId
                  WHERE r.RoleId = @RoleId
                  ORDER BY p.ModuleName, p.PermissionId;",
                record => new RolePermission
                {
                    RolePermissionId = record.GetInt32Value("RolePermissionId"),
                    RoleId = record.GetInt32Value("RoleId"),
                    PermissionId = record.GetInt32Value("PermissionId"),
                    IsGranted = record.GetBooleanValue("IsGranted"),
                    UpdatedAt = record.GetDateTimeValue("UpdatedAt"),
                    RoleName = record.GetOptionalString("RoleName"),
                    ModuleName = record.GetOptionalString("ModuleName"),
                    PermissionKey = record.GetOptionalString("PermissionKey"),
                    ActionName = record.GetOptionalString("ActionName"),
                    Description = record.GetOptionalString("Description")
                },
                cmd => cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId,
                operationName: "RolePermissionRepository.GetPermissionsForRole");
        }

        public bool HasPermission(string roleName, string permissionKey)
        {
            if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(permissionKey))
                return false;

            if (string.Equals(roleName.Trim(), "System Admin", StringComparison.OrdinalIgnoreCase))
                return true;

            object result = Db.ExecuteScalar(
                @"SELECT COUNT(*)
                  FROM dbo.RolePermissions rp
                  INNER JOIN dbo.Roles r ON r.RoleId = rp.RoleId
                  INNER JOIN dbo.Permissions p ON p.PermissionId = rp.PermissionId
                  WHERE LOWER(r.RoleName) = LOWER(@RoleName)
                    AND r.IsActive = 1
                    AND LOWER(p.PermissionKey) = LOWER(@PermissionKey)
                    AND rp.IsGranted = 1;",
                cmd =>
                {
                    cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 50).Value = roleName.Trim();
                    cmd.Parameters.Add("@PermissionKey", SqlDbType.NVarChar, 100).Value = permissionKey.Trim();
                },
                operationName: "RolePermissionRepository.HasPermission");

            return Convert.ToInt32(result) > 0;
        }

        public void SaveRolePermissions(int roleId, IDictionary<int, bool> permissionGrants)
        {
            if (permissionGrants == null) throw new ArgumentNullException("permissionGrants");

            Db.ExecuteInTransaction((conn, tx) =>
            {
                foreach (KeyValuePair<int, bool> entry in permissionGrants)
                {
                    int updated = Db.ExecuteNonQuery(
                        @"UPDATE dbo.RolePermissions
                          SET IsGranted = @IsGranted, UpdatedAt = GETDATE()
                          WHERE RoleId = @RoleId AND PermissionId = @PermissionId;",
                        cmd =>
                        {
                            cmd.Parameters.Add("@IsGranted", SqlDbType.Bit).Value = entry.Value;
                            cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;
                            cmd.Parameters.Add("@PermissionId", SqlDbType.Int).Value = entry.Key;
                        },
                        conn,
                        tx,
                        "RolePermissionRepository.SaveRolePermissions.Update");

                    if (updated == 0)
                    {
                        Db.ExecuteNonQuery(
                            @"INSERT INTO dbo.RolePermissions (RoleId, PermissionId, IsGranted)
                              VALUES (@RoleId, @PermissionId, @IsGranted);",
                            cmd =>
                            {
                                cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;
                                cmd.Parameters.Add("@PermissionId", SqlDbType.Int).Value = entry.Key;
                                cmd.Parameters.Add("@IsGranted", SqlDbType.Bit).Value = entry.Value;
                            },
                            conn,
                            tx,
                            "RolePermissionRepository.SaveRolePermissions.Insert");
                    }
                }
            }, "RolePermissionRepository.SaveRolePermissions");
        }
    }
}
