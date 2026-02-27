using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
	[Table("dbo.[AccountType]")]
	public class GetAccountTypeList
	{
		[Column("AccountTypeID", TypeName = "bigint")]
		public long AccountTypeId { get; set; } // Primary key

		[Column("AccountTypeCode", TypeName = "nvarchar")]
		public string AccountTypeCode { get; set; } = string.Empty; // AccountCode name

		[Column("AccountTypeName", TypeName = "nvarchar")]
		public string AccountTypeName { get; set; } = string.Empty; // AccountType name

		[Column("IsActive", TypeName = "bigint")]
		public long IsActive { get; set; } // AccountType IsActive long

		[Column("StatusName", TypeName = "nvarchar")]
		public string? StatusName { get; set; }// AccountType StatusName long

		//[Column("Description", TypeName = "nvarchar")]
		//      public string Description { get; set; } = string.Empty; // AccountType description

		[Column("CreatedByUserID", TypeName = "bigint")]
		public long CreatedByUserID { get; set; } // ID of the user who created the status

		[Column("Fullname", TypeName = "nvarchar")]
		public string Fullname { get; set; } = string.Empty;

		[Column("CreatedDate", TypeName = "datetime")]
		public DateTime CreatedDate { get; set; } // Date when the status was created
	}
}
