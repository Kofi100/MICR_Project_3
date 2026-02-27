using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.BookType")]
    public class BookType
    {
        [Key]
        [Column("BookTypeID", TypeName = "bigint")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("BookTypeCode", TypeName = "nvarchar")]
        public string BookTypeCode { get; set; } = string.Empty;

        [Column("BookTypeName", TypeName = "nvarchar")]
        public string BookTypeName { get; set; } = string.Empty;

        [Column("AccountTypeID", TypeName = "bigint")]
        public long AccountTypeID { get; set; }

        [Column("TransactionCodeID", TypeName = "bigint")]
        public long? TransactionCodeID { get; set; }

        [Column("NumberOfLeafletID", TypeName = "bigint")]
        public long NumberOfLeafletID { get; set; }

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}