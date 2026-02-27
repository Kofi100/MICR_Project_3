using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace WebUI
{
    public class AuthorizationFilter : IAsyncActionFilter
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string[] actionNames = new string[] { "LogOut", "ErrorPage" };
        private readonly string[] loginActionNames = new string[] { "Login", "Index" };

        public AuthorizationFilter(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // ---------------- PermissionService Logic ----------------
        public bool UserHasPermission(string permissionName)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var permissionsJson = session?.GetString("UserPermissions");

            if (string.IsNullOrEmpty(permissionsJson))
                return false;

            var permissions = JsonConvert.DeserializeObject<List<LoginResource>>(permissionsJson) ?? new List<LoginResource>();
            return permissions.Any(p => p.ActionMethodName != null &&
                                        p.ActionMethodName.Equals(permissionName, StringComparison.OrdinalIgnoreCase));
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

        // ---------------- AuthorizationFilter Logic ----------------
        private bool IsAuthenticated(LoginUserDetails loginOut)
        {
            return loginOut?.AssignedResources?.Any() ?? false;
        }

        private (bool Authenticated, bool Authorized) IsAuthorized(LoginUserDetails loginOut, string controllerName, string actionName)
        {
            // ✅ Always allow Logout
            if (controllerName.Equals("Login", StringComparison.OrdinalIgnoreCase) &&
                actionName.Equals("Logout", StringComparison.OrdinalIgnoreCase))
            {
                return (true, true);
            }

            if (IsAuthenticated(loginOut))
            {
                var menus = loginOut?.AssignedResources;
                var menu = menus?.Where(m => m.ControllerName == controllerName && m.ActionMethodName == actionName);

                if ((menu?.Any() ?? false) || actionNames.Contains(actionName))
                    return (true, true);

                return (true, false);
            }

            return (false, false);
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var _logger = context.HttpContext.RequestServices.GetService(typeof(ILogger)) as ILogger;

            // ✅ Detect [AllowAnonymous] on endpoint (works with MVC & endpoint routing)
            var endpoint = context.HttpContext.GetEndpoint();
            var hasAllowAnonymous = endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null;

            // If marked as [AllowAnonymous], skip auth checks
            if (hasAllowAnonymous)
            {
                await next();
                return;
            }

            var loginOut = context.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            var isPermitted = IsAuthorized(loginOut!, controllerName!, actionName!);

            if (isPermitted.Authenticated && !isPermitted.Authorized)
            {
                if (controllerName != "ErrorPage")
                {
                    _logger?.LogInformation($"The user {loginOut!.MyProfile.Username} does not have Permissions");
                    context.Result = new RedirectToActionResult("Index", "ErrorPage", new { Message = "You do not have Assigned Permissions" });
                    return;
                }
            }
            else if (isPermitted.Authenticated && isPermitted.Authorized)
            {
                if (loginOut!.MyProfile.NeedsUpdate == 1 && actionName != "Logout" && actionName != "PersonalPasswordReset")
                {
                    _logger?.LogInformation($"The user {loginOut.MyProfile.Username} needs to Change Password");
                    context.Result = new RedirectToActionResult("PersonalPasswordReset", "Password", null);
                    return;
                }
            }
            else if (!isPermitted.Authenticated)
            {
                _logger?.LogInformation($"The user is not Authenticated action method {actionName} of controller {controllerName}");
                if (!((controllerName == "Login" && loginActionNames.Contains(actionName)) || (controllerName == "ErrorPage" && actionName == "Index")))
                {
                    context.Result = new RedirectToActionResult("Index", "Login", null);
                    return;
                }                            
            }

            await next();
        }
    }
}

