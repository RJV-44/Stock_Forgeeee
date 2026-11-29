using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class User : ISoftDeletable
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public string Phone { get; set; }
        public string ProfilePic { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Joined display field
        public string RoleName { get; set; }
    }

    public class UserLoginHistoryEntry
    {
        public int LoginHistoryId { get; set; }
        public int? UserId { get; set; }
        public string Email { get; set; }
        public DateTime LoginAt { get; set; }
        public DateTime? LogoutAt { get; set; }
        public string IpAddress { get; set; }
        public string Status { get; set; }
    }
}
