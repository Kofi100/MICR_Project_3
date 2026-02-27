using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("dbo.UserProfile")]
    public class UserProfile
    {
        [Key]
        [Column("UserID", TypeName = "nvarchar")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string UserId { get; set; } = string.Empty;

        public long ActionUserID { get; set; } //= string.Empty;

        [Column("BankID", TypeName = "bigint")]
		public long BankID { get; set; }

        [Column("BankBranchID", TypeName = "bigint")]
        public long BankBranchID { get; set; }

        [Column("Fullname", TypeName = "nvarchar")]
        public required string FullName { get; set; }

        [Column("Username", TypeName = "nvarchar")]
        public string Username { get; set; } = string.Empty;

        public string? Password { get; set; }

        [Column("EmailAddress", TypeName = "nvarchar")]
        [MaxLength(50)]
        public string? EmailAddress { get; set; }

        [Column("Password_Update_Interval", TypeName = "int")]
        public int PasswordUpdateInterval { get; set; }

        [Column("Approved_Status_ID", TypeName = "bigint")]
        public long ApprovedStatusID { get; set; }

        public required List<string> UserRoles { get; set; }
    }
}
