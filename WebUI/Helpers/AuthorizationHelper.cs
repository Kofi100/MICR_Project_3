using Microsoft.AspNetCore.Mvc;

namespace WebUI
{
    public class AuthorizationHelper
    {
        private readonly AuthorizationFilter _authorizationFilter;

        public AuthorizationHelper(AuthorizationFilter authorizationFilter)
        {
            _authorizationFilter = authorizationFilter;
        }

        /// <summary>
        /// ✅ Checks if the user has permission for the given controller and action.
        /// Returns JsonResult if unauthorized, otherwise null.
        /// </summary>
        public AuthorizationResult CheckAuthorization(string controllerName, string actionName, Controller controller)
        {
            if (!_authorizationFilter.UserHasControllerAction(controllerName, actionName))
            {
                var message = "You are not authorized. Please try again.";

                return new AuthorizationResult
                {
                    IsAuthorized = false,
                    Message = message,
                    JsonResponse = controller.Json(new
                    {
                        Success = false,
                        Message = message
                    })
                };

            }

            return new AuthorizationResult { IsAuthorized = true }; // Authorized
        }
    }
}