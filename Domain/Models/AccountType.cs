using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
	[Table("dbo.AccountType")]
	public class AccountType
	{
		[Key]
		[Column("AccountTypeID", TypeName = "bigint")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }

		[Column("AccountTypeCode", TypeName = "nvarchar")]
		public string AccountTypeCode { get; set; } = string.Empty;

		[Column("AccountTypeName", TypeName = "nvarchar")]
		public string AccountTypeName { get; set; } = string.Empty;

		[Column("IsActive", TypeName = "bigint")]
		public long IsActive { get; set; }

		[Column("CreatedByUserID", TypeName = "bigint")]
		public long CreatedByUserID { get; set; }

		[Column("CreatedDate", TypeName = "datetime")]
		public DateTime CreatedDate { get; set; }
	}
}
