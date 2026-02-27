using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class AccountDetails
    {
        
        public AccountDetails() 
		{	
			CustomerName = string.Empty;
			AccountNumber = string.Empty;
			Message = string.Empty;
			IsActive = string.Empty;
			WorkingBalance = string.Empty;
			ErrorCodes = string.Empty;
			Category = string.Empty;
		}

        public string CustomerName { get; set; }
		public string AccountNumber { get; set; }
		public string Message { get; set; }
		public string IsActive { get; set; }
		public string WorkingBalance { get; set; }
		public string ErrorCodes { get; set; }
		public string Category { get; set; }

	}
}
