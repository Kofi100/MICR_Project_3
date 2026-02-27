using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Input model for user login
    public class LoginUserInput
    {
        public string Username { get; set; } = string.Empty; // Username of the user attempting to log in       
        public string Password { get; set; } = string.Empty;  // Password of the user attempting to log in
        public string CaptchaToken { get; set; } = string.Empty; // CAPTCHA token for additional security verification
    }
}
