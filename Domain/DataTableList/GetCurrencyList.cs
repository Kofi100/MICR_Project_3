using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.[Currency]")]
    public class GetCurrencyList
    {
        [Column("CurrencyID", TypeName = "bigint")]
        public long CurrencyId { get; set; }

        [Column("CurrencyCode", TypeName = "char")]
        public string CurrencyCode { get; set; } = string.Empty;

        [Column("CurrencyName", TypeName = "nvarchar")]
        public string CurrencyName { get; set; } = string.Empty;

        [Column("Symbol", TypeName = "nvarchar")]
        public string? Symbol { get; set; }

        [Column("IsActive", TypeName = "bigint")]
        public long IsActive { get; set; }

		[Column("StatusName", TypeName = "nvarchar")]
		public string? StatusName { get; set; }

		[Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("Fullname", TypeName = "nvarchar")]
        public string Fullname { get; set; } = string.Empty;

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}
