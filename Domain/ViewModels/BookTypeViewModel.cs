using System;

namespace Domain
{
    public class BookTypeViewModel
    {
        public long Id { get; set; }
        public string BookTypeCode { get; set; } = string.Empty;
        public string BookTypeName { get; set; } = string.Empty;
        public long AccountTypeID { get; set; }
        public long? TransactionCodeID { get; set; }
        public long NumberOfLeafletID { get; set; }
        public long CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}