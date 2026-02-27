using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
	[Table("dbo.[Region]")]
	public class GetRegionList
	{
		[Column("RegionID", TypeName = "bigint")]
		public long RegionId { get; set; } // Primary key

		[Column("RegionName", TypeName = "nvarchar")]
		public string RegionName { get; set; } = string.Empty;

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