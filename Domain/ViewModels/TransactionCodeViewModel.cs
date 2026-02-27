using System;

namespace Domain
{
    public class TransactionCodeViewModel
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public long CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}