using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class AuditTrailController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
