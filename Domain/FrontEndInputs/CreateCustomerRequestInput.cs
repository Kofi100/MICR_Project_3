using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CreateCustomerRequestInput
    {
        public string AccountNumber { get; set; } = string.Empty;
        public long AccountBankBranchID { get; set; }
        public string T24CustomerName { get; set; } = string.Empty;
        public string ModifiedCustomerName_1 { get; set; } = string.Empty;
        public string ModifiedCustomerName_2 { get; set; } = string.Empty;
        public long BookTypeID { get; set; }
        public int Quantity { get; set; }
    }
}
