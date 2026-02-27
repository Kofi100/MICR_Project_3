using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class UserDetails
    {
        [Column("ID", TypeName = "bigint")]
        public long Id { get; set; }

        [Column("USERNAME", TypeName = "nvarchar")]
        public string Username { get; set; } = string.Empty;

        [Column("FULLNAME", TypeName = "nvarchar")]
        public string Name { get; set; } = string.Empty;

        [Column("PASSWORD_UPDATE_INTERVAL", TypeName = "int")]
        public int? PasswordUpdateInterval { get; set; }

        [Column("LAST_PASSWORD_UPDATE_DATE", TypeName = "datetime")]
        public DateTime LastPasswordUpdateDate { get; set; }

        [Column("NEEDS_UPDATE", TypeName = "int")]
        public int NeedsUpdate { get; set; }

        [Column("EMAIL_ADDRESS", TypeName = "nvarchar")]
        public string Email { get; set; } = string.Empty;

        [Column("IS_ENABLED", TypeName = "int")]
        public int? IsEnabled { get; set; }

        [Column("APPROVED_STATUS_ID", TypeName = "int")]
        public int? ApprovedStatusID { get; set; }
    }
}
