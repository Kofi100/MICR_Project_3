using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("dbo.[UserProfile]")]
    public class GetUserProfileList
    {
        [Column ("UserID", TypeName = "bigint")]
        public long UserID { get; set; } 

		[Column("BankID", TypeName = "bigint")]
        public long BankID { get; set; }

        [Column("BankName", TypeName = "nvarchar")]
		public string BankName { get; set; } = string.Empty;

        [Column("FullName", TypeName = "nvarchar")]
		public string FullName { get; set; } = string.Empty;

        [Column("BankBranchID", TypeName = "bigint")]
		public long BankBranchID { get; set; }

        [Column("BranchName", TypeName = "nvarchar")]
		public string BranchName { get; set; } = string.Empty;

        [Column("Username", TypeName = "nvarchar")]
        public string Username { get; set; } = string.Empty;

        [Column ("EmailAddress", TypeName = "nvarchar")]
        public string EmailAddress { get; set; } = string.Empty;

        [Column("RoleID", TypeName = "nvarchar")]
        public string? RoleID { get; set; } = string.Empty;

		[NotMapped]
        public List<long> RoleIdList => string.IsNullOrEmpty(RoleID)
            ? new List<long>()
            : RoleID.Split(',').Select(long.Parse).ToList();

	}
}
