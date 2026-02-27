using System;

namespace Domain
{
    public class CurrencyViewModel
    {
        public long Id { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public string? Symbol { get; set; }
        public long IsActive { get; set; }
        public long CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}