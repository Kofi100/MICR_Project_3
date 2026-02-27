using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class UserSessionDTO
    {
        public List<UserProfile> Users { get; set; } = new List<UserProfile>();
    }
}
