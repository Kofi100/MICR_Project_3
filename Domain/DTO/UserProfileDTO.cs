using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class UserProfileDTO
    {
        public List<DropDownItem> Banks { get; set; } = new List<DropDownItem>();

        public List<DropDownItem> BankBranches { get; set; } = new List<DropDownItem>();

        public List<DropDownItem> Roles { get; set; } = new List<DropDownItem>();

    }
}
