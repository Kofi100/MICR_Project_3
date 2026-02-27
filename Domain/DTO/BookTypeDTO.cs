using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BookTypeDTO
    {
        public List<BookTypeDropDownItem> AccountTypes { get; set; } = new List<BookTypeDropDownItem>();
        public List<BookTypeDropDownItem> TransactionCodes { get; set; } = new List<BookTypeDropDownItem>();
        public List<BookTypeDropDownItem> NumberOfLeaflets { get; set; } = new List<BookTypeDropDownItem>();
    }

    public class BookTypeDropDownItem
    {
        [Column("ID", TypeName = "bigint")]
        public long Id { get; set; }

        [Column("NAME", TypeName = "nvarchar")]
        public string? Name { get; set; }
    }
}