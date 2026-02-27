using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class CompanyCodeResult
    {
        [Column("CompanyCode", TypeName = "nvarchar")]
        public string CompanyCode { get; set; } = string.Empty;
	}
}
