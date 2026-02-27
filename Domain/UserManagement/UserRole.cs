using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("dbo.User_Role")]
    public class UserRole
    {
        [Column("USER_ID", TypeName = "bigint")]
        public long UserId { get; set; }

        [Column("ROLE_ID", TypeName = "bigint")]
        public long RoleId { get; set; }
    }
}
