using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Entity class for Status
    [Table("dbo.[Status]")]
    public class Status
    {
        [Key]
        [Column("StatusID", TypeName = "nvarchar")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; } = string.Empty; // Primary key

        [Column("StatusName", TypeName = "nvarchar")]
        public string Name { get; set; } = string.Empty; // Status name

        [Column("Description", TypeName = "nvarchar")]
        public string Description { get; set; } = string.Empty; // Status description

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; } // ID of the user who created the status

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; } // Date when the status was created
    }
}
