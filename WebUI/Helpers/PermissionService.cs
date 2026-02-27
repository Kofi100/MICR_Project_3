using Domain;
using Newtonsoft.Json;

namespace WebUI
{
    public class PermissionService : IPermissionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PermissionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool UserHasPermission(string permissionName)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var permissionsJson = session?.GetString("UserPermissions");

            if (string.IsNullOrEmpty(permissionsJson))
                return false;

            var permissions = JsonConvert.DeserializeObject<List<LoginResource>>(permissionsJson) ?? new List<LoginResource>();
            return permissions.Any(p => p.ActionMethodName != null && p.ActionMethodName.Equals(permissionName, StringComparison.OrdinalIgnoreCase));
        }

        public bool UserHasControllerAction(string controller, string action)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var permissionsJson = session?.GetString("UserPermissions");

            if (string.IsNullOrEmpty(permissionsJson))
                return false;

            var permissions = JsonConvert.DeserializeObject<List<LoginResource>>(permissionsJson) ?? new List<LoginResource>();
            return permissions.Any(p =>
                p.ControllerName != null && p.ControllerName.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
                p.ActionMethodName != null && p.ActionMethodName.Equals(action, StringComparison.OrdinalIgnoreCase));
        }

        public bool UserHasRole(string roleName)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var rolesString = session?.GetString("UserRoles");

            if (string.IsNullOrEmpty(rolesString))
                return false;

            var roles = rolesString.Split(',');
            return roles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
        }

    }
}
