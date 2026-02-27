using Domain;
using BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebUI
{
    public class SecurityActionFilter : ActionFilterAttribute, IActionFilter
    {
        private IHttpContextAccessor _httpContextAccessor;

        public SecurityActionFilter(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var menus = _httpContextAccessor.HttpContext?.Session.GetObject<List<LoginResource>>("MyAssignResources");

            if (!(menus != null && menus.Count() > 0))
            {
                context.Result = new RedirectResult("~/");
            }

        }
    }
}
