using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class Category : ISoftDeletable
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
