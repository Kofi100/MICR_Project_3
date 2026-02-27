using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.[BookType]")]
    public class GetBookTypeList
    {
        [Column("BookTypeID", TypeName = "bigint")]
        public long BookTypeId { get; set; }

        [Column("BookTypeCode", TypeName = "nvarchar")]
        public string BookTypeCode { get; set; } = string.Empty;

        [Column("BookTypeName", TypeName = "nvarchar")]
        public string BookTypeName { get; set; } = string.Empty;

        [Column("AccountTypeID", TypeName = "bigint")]
        public long AccountTypeID { get; set; }

        [Column("AccountTypeName", TypeName = "nvarchar")]
        public string AccountTypeName { get; set; } = string.Empty;

        [Column("TransactionCodeID", TypeName = "bigint")]
        public long? TransactionCodeID { get; set; }

        [Column("TransactionCode", TypeName = "nvarchar")]
        public string? TransactionCode { get; set; }

        [Column("NumberOfLeafletID", TypeName = "bigint")]
        public long NumberOfLeafletID { get; set; }

        [Column("NumberOfLeaflet", TypeName = "nvarchar")]
        public string NumberOfLeaflet { get; set; } = string.Empty;

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("Fullname", TypeName = "nvarchar")]
        public string Fullname { get; set; } = string.Empty;

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}