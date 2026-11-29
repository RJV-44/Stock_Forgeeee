using System;

namespace Stock_Forgeeee.Models
{
    public class StoreSettings
    {
        public int SettingId { get; set; }
        public string BusinessName { get; set; }
        public string BusinessPhone { get; set; }
        public string BusinessEmail { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Gstin { get; set; }
        public string CurrencySymbol { get; set; }
        public decimal DefaultTaxRate { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
