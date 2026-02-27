using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Output model for user login details
    public class LoginUserDetails
    {
        public UserDetails MyProfile { get; set; } = new UserDetails(); // User profile details
        public List<LoginResource> AssignedResources { get; set; } = new List<LoginResource>(); // Resources assigned to the user
        public UserRole RoleCode { get; set; } = new UserRole(); // Role information of the user
        public string Messages { get; set; } = string.Empty; // Additional messages related to login
    }
}
