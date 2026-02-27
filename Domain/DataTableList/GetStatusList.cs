using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("dbo.[Status]")]
    public class GetStatusList
    {
        [Column("StatusID", TypeName = "bigint")]
        public long StatusId { get; set; } // Primary key

        [Column("StatusName", TypeName = "nvarchar")]
        public string StatusName { get; set; } = string.Empty; // Status name

        [Column("Description", TypeName = "nvarchar")]
        public string Description { get; set; } = string.Empty; // Status description

        [Column("CreatedByUserID", TypeName = "bigint")]
        public long CreatedByUserID { get; set; } // ID of the user who created the status

        [Column("Fullname", TypeName = "nvarchar")]
        public string Fullname { get; set; } = string.Empty;

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; } // Date when the status was created
    }
}
