using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.[NumberOfLeaflet]")]
    public class GetNumberOfLeafletList
    {
        [Column("NumberOfLeafletID", TypeName = "bigint")]
        public long NumberOfLeafletId { get; set; }

        [Column("NumberOfLeaflet", TypeName = "nvarchar")]
        public string NumberOfLeaflet { get; set; } = string.Empty;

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