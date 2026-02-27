using System;

namespace Domain
{
	public class AccountTypeViewModel
	{
		public long Id { get; set; }
		public string AccountTypeCode { get; set; } = string.Empty;
		public string AccountTypeName { get; set; } = string.Empty;
		public long IsActive { get; set; }
		public long CreatedByUserID { get; set; }
		public DateTime CreatedDate { get; set; }
	}
}