//csharp ..\Domain\ViewModels\UserProfileViewModel.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    // ViewModel for UserProfile (UI layer)
    public class UserProfileViewModel
    {
        // follow project convention: Id as string
        public string Id { get; set; } = string.Empty;

        // Who is performing the action (string so it maps easily to UI values; convert prior to calling data layer)
        public string ActionUserID { get; set; } = string.Empty;

        // Bank / Branch selections
        public long BankID { get; set; }
        public long BankBranchID { get; set; }

        // User identity and contact
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? EmailAddress { get; set; }

        // Optional numeric fields
        public int PasswordUpdateInterval { get; set; } = 1;
        public long ApprovedStatusID { get; set; }

        // Roles selected in the UI (list of role ids as strings); matches validation used in project
        public List<string> UserRoles { get; set; } = new List<string>();

        // Helper to produce the pipe-delimited roles string expected by sp_UserProfile (e.g. "1|2|3")
        public string RolesPipeDelimited => UserRoles != null && UserRoles.Any()
            ? string.Join("|", UserRoles)
            : string.Empty;
    }
}