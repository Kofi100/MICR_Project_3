using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class StatusDropDownItem
    {
        [Column("ID", TypeName = "nvarchar")]
        public string Id { get; set; } = string.Empty;

        [Column("NAME", TypeName = "nvarchar")]
        public string? Name { get; set; }

		[Column("COLOUR", TypeName = "nvarchar")]
		public string? Colour { get; set; }
	}
}
