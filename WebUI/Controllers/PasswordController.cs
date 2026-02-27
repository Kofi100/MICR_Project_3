using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class PasswordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Index_ResetUsersPassword()
        {
            return View();
        }
        
		public IActionResult Create_ResetUsersPassword()
		{
			return View();
		}


		public IActionResult Index_SelfPasswordReset()
        {
            return View();
        }
    }
}
