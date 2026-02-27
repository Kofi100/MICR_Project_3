using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("dbo.NumberOfLeaflet")]
    public class NumberOfLeaflet
    {
        [Key]
        [Column("NumberOfLeafletID", TypeName = "bigint")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Column("NumberOfLeaflet", TypeName = "nvarchar")]
        public string Name { get; set; } = string.Empty;

        [Column("Description", TypeName = "nvarchar")]
        public string Description { get; set; } = string.Empty;

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; }

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}