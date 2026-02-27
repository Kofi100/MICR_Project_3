using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("GetCustomerRequestList", Schema = "dbo")]
    public class GetCustomerRequestList
    {
        [Column("CustomerRequestHistoryID", TypeName = "bigint")]
        public long CustomerRequestHistoryID { get; set; }

        [Column("AccountNumber", TypeName = "nvarchar")]
        public string AccountNumber { get; set; } = string.Empty;

        [Column("AccountBranchName", TypeName = "nvarchar")]
        public string AccountBranchName { get; set; } = string.Empty; 

        [Column("CustomerName", TypeName = "nvarchar")]
        public string CustomerName { get; set; } = string.Empty; 

        [Column("BookTypeName", TypeName = "nvarchar")]
        public string BookTypeName { get; set; } = string.Empty;

        [Column("Quantity", TypeName = "int")]
        public int Quantity { get; set; }

        [Column("ApprovalStatusName", TypeName = "nvarchar")]
        public string ApprovalStatusName { get; set; } = string.Empty;

        [Column("CreatedbyUser", TypeName = "nvarchar")]
        public string CreatedbyUser { get; set; } = string.Empty;

        [Column("CreatedDate", TypeName = "datetime")]
        public DateTime CreatedDate { get; set; } 
    }
}
