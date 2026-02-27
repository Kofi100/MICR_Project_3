using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    public class UserTransferDetails
    {
        [Column("UserID", TypeName = "bigint")]
        public long UserId { get; set; }

        [Column("Fullname", TypeName = "nvarchar")]
        public string Fullname { get; set; } = string.Empty;

        [Column("BankID", TypeName = "bigint")]
        public long? BankId { get; set; }

        [Column("CurrentBankName", TypeName = "nvarchar")]
        public string? CurrentBankName { get; set; }

        [Column("BankBranchID", TypeName = "bigint")]
        public long? BankBranchId { get; set; }

        [Column("CurrentBranchName", TypeName = "nvarchar")]
        public string? CurrentBranchName { get; set; }
    }
}