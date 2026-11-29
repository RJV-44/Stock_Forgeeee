using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class Role : ISoftDeletable
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Permission
    {
        public int PermissionId { get; set; }
        public string ModuleName { get; set; }
        public string PermissionKey { get; set; }
        public string ActionName { get; set; }
        public string Description { get; set; }
    }

    public class RolePermission
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public bool IsGranted { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Joined display fields
        public string RoleName { get; set; }
        public string ModuleName { get; set; }
        public string PermissionKey { get; set; }
        public string ActionName { get; set; }
        public string Description { get; set; }
    }
}
