using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CustomerRequestsDTO
    {
		public List<DropDownItem> BankBranches { get; set; } = new List<DropDownItem>();
		public List<DropDownItem> BookTypes { get; set; } = new List<DropDownItem>();

	}
}
