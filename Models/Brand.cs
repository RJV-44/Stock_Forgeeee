using System;
using Stock_Forgeeee.DataAccess;

namespace Stock_Forgeeee.Models
{
    public class Brand : ISoftDeletable
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
