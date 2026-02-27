using System.Threading.Tasks;
using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebUI.Controllers
{
	public class UserProfileController : Controller
	{
		private IMicrLogic _micrLogic;

		private ILogger<UserProfileController> _logger;

		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		//private AppSettings _appSettings;

		// Constant for the controller name
		public const string ControllerName = "UserProfile";

		// Constructor

		//public UserProfileController(IMicrLogic micrLogic, ILogger<UserProfileController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor, AppSettings appSettings)


		public UserProfileController(IMicrLogic micrLogic, ILogger<UserProfileController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authHelper;
			_httpContextAccessor = httpContextAccessor;
			//_appSettings = appSettings;
		}

		public async Task<IActionResult> Index()
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(Index), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			//would have to pass userid here
			var userProDropDown = await _micrLogic.GetUserProfileDropDownDataLogic();

			return View(userProDropDown);
		}

		public IActionResult Index_RCB() 
		{
			return View("Index");
		}

        public IActionResult Index_Apex()
		{
			return View("Index");
		}

        //[HttpGet("UserProfile/GetBankBranches/{bankId}")]
        [HttpGet]
		public async Task<JsonResult> GetBankBranches(long bankId)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetBankBranches), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			var bankBranches = await _micrLogic.GetBranchesByBankId(bankId);

			return Json(new { data = bankBranches, Success = true });
		}

		[HttpGet]
		public async Task<IActionResult> GetViewUserProfileModal(long id)
		{
			//var model = new UserCreateViewModel();
			//var model = await _micrLogic.GetUserProfileDropDownDataLogic(); // returns UserProfileDTO

			return PartialView("_UserViewModal");
		}


		[HttpGet]
		public async Task<IActionResult> GetCreateUserProfileModal()
		{
			//var model = new UserCreateViewModel();
			var model = await _micrLogic.GetUserProfileDropDownDataLogic(); // returns UserProfileDTO

			return PartialView("_UserCreateModal", model);
		}


		[HttpGet]
		public async Task<IActionResult> GetEditUserProfileModal()
		{
			//var model = new UserCreateViewModel();
			var model = await _micrLogic.GetUserProfileDropDownDataLogic(); // returns UserProfileDTO

			return PartialView("_UserEditModal", model);
		}


		[HttpGet]
		public async Task<IActionResult> GetDeleteUserProfileModal()
		{
			//var model = new UserCreateViewModel();

			return PartialView("_UserDeleteModal");
		}

		public async Task<JsonResult> GetUserProfileData()
		{
			var userProfiles = await _micrLogic.GetUserProfileListDataLogic();
			var userProfileList = userProfiles.Select(up => new
			{
				id = CryptoHelper.Encrypt(up.UserID.ToString()),
				bankName = up.BankName,
				branchName = up.BranchName,
				fullName = up.FullName,
				userName = up.Username,
				emailAddress = up.EmailAddress,
				roleId = up.RoleID != null ? up.RoleID.ToString() : string.Empty,
			}).ToList();

			//return Response
			return Json(new { data = userProfileList, Success = true });
		}


		// POST: UserProfile/CreateUserProfile
		[HttpPost]
		public async Task<JsonResult> CreateUserProfile(long BankID, long BankBranchID, string FullName, string? Username, string Password, string EmailAddress, long ApprovedStatusID, List<string> UserRoles)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(CreateUserProfile), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				UserRoles = UserRoles?.Distinct().ToList();
				var result = await _micrLogic.CreateUserProfileLogic(BankID, BankBranchID, FullName, Username, EmailAddress, Password, ApprovedStatusID, UserRoles);
				_logger.LogInformation("UserProfile created successfully: {UserProfileName}", Username);
				return Json(new ResponseMessage { Success = true, Messages = "UserProfile added successfully!" });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating user profile");
				return Json(new { Success = false, messages = ex.Message });
			}
		}
	}
}