using System;
using System.Collections.Generic;

namespace Domain
{
    public class UserTransferDTO
    {
        public List<DropDownItem> Users { get; set; } = new List<DropDownItem>();
        public List<DropDownItem> Banks { get; set; } = new List<DropDownItem>();
        public List<DropDownItem> Branches { get; set; } = new List<DropDownItem>();
    }
}