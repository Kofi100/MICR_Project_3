using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class ResponseMessage
    {
        public string? Messages { get; set; }
        public bool Success { get; set; }
        public string? ExtraInfo { get; set; } = null;
    }
}
