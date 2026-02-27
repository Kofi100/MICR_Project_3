using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("USER_PROFILE")]
    public class UserPasswordChange
    {
        public long Id { get; set; }

        public long ActionUserID { get; set; }

        public string OldPassword { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public int? IsReset { get; set; }
    }
}
