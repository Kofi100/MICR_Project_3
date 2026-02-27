using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class AccountTypeDTO
    {
        public List<StatusDropDownItem> AccountTypes { get; set; } = new List<StatusDropDownItem>();
	}
}
