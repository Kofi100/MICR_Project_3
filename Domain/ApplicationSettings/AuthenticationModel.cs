using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class AuthenticationModel
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
       
        public string CaptchaCode { get; set; } = string.Empty;

        public string CaptchaText { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
