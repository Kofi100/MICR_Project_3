using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Entity class for Region
    [Table("dbo.Region")]
    public class Region
    {
        [Key]
        [Column("RegionID", TypeName = "nvarchar")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; } = string.Empty; // Primary key

        [Column("RegionName", TypeName = "nvarchar")] 
        public string Name { get; set; } = string.Empty; // Name of the region

        [Column("Description", TypeName = "nvarchar")]
        public string Description { get; set; } = string.Empty; // Description of the region

        [Column("CreatedByUserID", TypeName = "bigint")] 
        public long CreatedByUserID { get; set; } // ID of the user who created the region

        [Column("CreatedDate", TypeName = "datetime")]  
        public DateTime CreatedDate { get; set; } // Date when the region was created

    }
}
