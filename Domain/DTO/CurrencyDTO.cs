using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CurrencyDTO
    {
        public List<StatusDropDownItem> Currencies { get; set; } = new List<StatusDropDownItem>();
	}
}
