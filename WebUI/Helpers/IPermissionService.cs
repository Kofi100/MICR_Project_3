namespace WebUI
{
    public interface IPermissionService
    {       
        bool UserHasPermission(string permissionName);
        bool UserHasControllerAction(string controller, string action);
        bool UserHasRole(string roleName);
    }
}