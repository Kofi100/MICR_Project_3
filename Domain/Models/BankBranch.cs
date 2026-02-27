using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BankBranch
    {
        public long BankBranchID { get; set; }

        public string BranchName { get; set; } = string.Empty;

		public long BankID { get; set; }
    }
}
