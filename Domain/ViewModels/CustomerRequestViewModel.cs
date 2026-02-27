using System;
using System.Security.Cryptography.X509Certificates;

namespace Domain
{
    public class CustomerRequestViewModel
    {  
        public long AccountBankBranchID { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string T24CustomerName { get; set; } = string.Empty;
        public string ModifiedCustomerName_1 { get; set; } = string.Empty;
        public string ModifiedCustomerName_2 { get; set; } = string.Empty;
        public long BookTypeID { get; set; }
        public int Quantity { get; set; }

        // server-side fields:
        public long BankID { get; set; }
        public long RequestingBankBranchID { get; set; }
        public long CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}