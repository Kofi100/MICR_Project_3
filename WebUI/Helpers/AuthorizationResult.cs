using Microsoft.AspNetCore.Mvc;

namespace WebUI
{
    public class AuthorizationResult
    {
        public bool IsAuthorized { get; set; }
        public string? Message { get; set; }
        public JsonResult? JsonResponse { get; set; }

    }
}
