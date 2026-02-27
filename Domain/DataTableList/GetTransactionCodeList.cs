using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.[TransactionCode]")]
    public class GetTransactionCodeList
    {
        [Column("TransactionCodeID", TypeName = "bigint")]
        public long TransactionCodeId { get; set; }

        [Column("Code", TypeName = "nvarchar")]
        public string Code { get; set; } = string.Empty;

        [Column("Description", TypeName = "nvarchar")]
        public string Description { get; set; } = string.Empty;

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("Fullname", TypeName = "nvarchar")]
        public string Fullname { get; set; } = string.Empty;

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}