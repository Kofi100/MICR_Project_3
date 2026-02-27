using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class LoginResource
    {
        [Column("ID", TypeName = "bigint")]
        public long Id { get; set; }

        [Column("PARENT_ID", TypeName = "bigint")]
        public long? ParentId { get; set; }

        [Column("NAME", TypeName = "nvarchar")]
        public string Name { get; set; } = string.Empty;

        [Column("DISPLAY_TEXT", TypeName = "nvarchar")]
        public string DisplayText { get; set; } = string.Empty;

        [Column("ACTION_METHOD_NAME", TypeName = "nvarchar")]
        public string ActionMethodName { get; set; } = string.Empty;

        [Column("CONTROLLER_NAME", TypeName = "nvarchar")]
        public string ControllerName { get; set; } = string.Empty;

        [Column("DISPLAY_ORDER", TypeName = "int")]
        public int? DisplayOrder { get; set; }

        [Column("IS_REPORT", TypeName = "bit")]
        public bool? IsReport { get; set; }

        [Column("ICON_CLASS", TypeName = "nvarchar")]
        public string IconClass { get; set; } = string.Empty;

        [Column("RESOURCE_TYPE_ID", TypeName = "bigint")]
        public long ResourceTypeId { get; set; }
    }
}
