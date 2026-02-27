using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class UserRecordsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

		[HttpGet]
		public async Task<IActionResult> GetReviewUserRecordsModal()
		{
			//var model = new UserCreateViewModel();
			//var model = await _micrLogic.GetUserRecordsDropDownDataLogic(); // returns UserProfileDTO

			return PartialView("_ReviewModal");
			//if (!ModelState.IsValid)
			//{
			//	// Return the same partial with validation errors
			//	return PartialView("_ReviewModal", vm);
			//}

			//await _users.CreateAsync(vm);

			//// Option A: return JSON so client can close modal & refresh list dynamically
			//return Json(new { success = true, message = "User created successfully." });

			//// Option B: redirect if you're doing full page reloads
			//// return RedirectToAction("Index");
		}

		[HttpGet]
		public async Task<IActionResult> GetDeclineReasonModal()
		{
			//var model = new UserCreateViewModel();
			//var model = await _micrLogic.GetUserRecordsDropDownDataLogic(); // returns UserProfileDTO

			return PartialView("_DeclineReasonModal");
			//if (!ModelState.IsValid)
			//{
			//	// Return the same partial with validation errors
			//	return PartialView("_ReviewModal", vm);
			//}

			//await _users.CreateAsync(vm);

			//// Option A: return JSON so client can close modal & refresh list dynamically
			//return Json(new { success = true, message = "User created successfully." });

			//// Option B: redirect if you're doing full page reloads
			//// return RedirectToAction("Index");
		}

	}
}
