using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.Currency")]
    public class Currency
    {
        [Key]
        [Column("CurrencyID", TypeName = "bigint")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("CurrencyCode", TypeName = "char")]
        public string CurrencyCode { get; set; } = string.Empty;

        [Column("CurrencyName", TypeName = "nvarchar")]
        public string CurrencyName { get; set; } = string.Empty;

        [Column("Symbol", TypeName = "nvarchar")]
        public string? Symbol { get; set; }

        [Column("IsActive", TypeName = "bit")]
        public long IsActive { get; set; }

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}
