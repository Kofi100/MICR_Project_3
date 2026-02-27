using System;

namespace Domain
{
    public class NumberOfLeafletViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public long CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
