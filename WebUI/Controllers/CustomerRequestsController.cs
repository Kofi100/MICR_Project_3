using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebUI.Services;

namespace WebUI.Controllers
{
	public class CustomerRequestsController : Controller
	{
		private IMicrLogic _micrLogic;

		private ILogger<CustomerRequestsController> _logger;

		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		private AppSettings _appSettings;

		// Constant for the controller name
		public const string ControllerName = "CustomerRequests";

		// Constructor
		public CustomerRequestsController(IMicrLogic micrLogic, ILogger<CustomerRequestsController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor, IOptions<AppSettings> appSettings)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authHelper;
			_httpContextAccessor = httpContextAccessor;
			_appSettings = appSettings.Value;
		}

		public IActionResult Index()
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(Index), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			return View();
		}

		public IActionResult AuthorizeCustomerRequestIndex()
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(Index), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}
			return View();
		}

        private (string ModifiedName1, string ModifiedName2) SplitCustomerName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return ("", "");

            // If already within limit, no need to split
            if (fullName.Length <= 30)
                return (fullName, "");

            // Split on spaces
            var words = fullName.Split(' ');
            string name1 = "";

            foreach (var word in words)
            {
                if ((name1 + (name1.Length > 0 ? " " : "") + word).Length > 30)
                    break;

                name1 += (name1.Length > 0 ? " " : "") + word;
            }

            // Remaining words go into ModifiedName2
            string name2 = fullName.Substring(name1.Length).TrimStart();

            return (name1, name2);
        }

        public async Task<JsonResult> GetVerifiedAccount(long branchId, string accountNumber)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetVerifiedAccount), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			var companyCodeResult = await _micrLogic.GetSelectedBankBranchCompanyCode(branchId);
			var companyCode = companyCodeResult.FirstOrDefault()?.CompanyCode;

			if (string.IsNullOrEmpty(companyCode))
			{
				return Json(new { success = false, message = "Company code not found for the selected branch." });
			}

			var accountResult = await _micrLogic.GetAccountDetails(companyCode, accountNumber);

            // ⭐ Split long CustomerName into two meaningful parts
            string modifiedName1 = accountResult.CustomerName;
            string modifiedName2 = "";

            if (!string.IsNullOrEmpty(accountResult.CustomerName) &&
                accountResult.CustomerName.Length > 30)
            {
                var splitNames = SplitCustomerName(accountResult.CustomerName);
                modifiedName1 = splitNames.ModifiedName1;
                modifiedName2 = splitNames.ModifiedName2;
            }

            if (int.TryParse(accountResult.Category, out int categoryValue))
			{
				var rangeSetting = _appSettings["T24_CUSTOMER_ACCOUNT_CATEGORY_RANGE"];
				var rangeParts = rangeSetting.Split(',');

				if (rangeParts.Length == 2 &&
					int.TryParse(rangeParts[0], out int minRange) &&
					int.TryParse(rangeParts[1], out int maxRange))
				{
					if (categoryValue >= minRange && categoryValue <= maxRange)
					{
						return Json(new
						{
							success = true,
							message = "Account verified successfully.",
							data = accountResult,
							modifiedName1,
							modifiedName2
						});
					}
					else
					{
						return Json(new
						{
							success = false,
							message = $"Account number '{accountNumber}' is not allowed for deposit.",
							data = accountResult,
                            modifiedName1,
                            modifiedName2
                        });
					}
				}

				return Json(new { success = false, message = "Invalid category range configuration." });
			}

			return Json(new { success = false, message = "Account verification failed." });
		}

		public async Task<IActionResult> GetCreateCustomerRequestsModal()
		{
            // ✅ Use helper method
            //var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetCreateCustomerRequestsModal), this);
            //if (!authResult.IsAuthorized)
            //{
            //    return authResult.JsonResponse!;
            //}

            var custReqDropDown = await _micrLogic.GetCustRequestsDropDownDataLogic();
			return PartialView("_CreateRequestModal", custReqDropDown);
		}

		public async Task<IActionResult> GetEditCustomerRequestsModal()
		{
            // ✅ Use helper method
            //var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetEditCustomerRequestsModal), this);
            //if (!authResult.IsAuthorized)
            //{
            //    return authResult.JsonResponse!;
            //}

            var custReqDropDown = await _micrLogic.GetCustRequestsDropDownDataLogic();
			return PartialView("_EditRequestModal", custReqDropDown);
		}

		public async Task<IActionResult> GetViewCustomerRequestsModal()
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetCreateCustomerRequestsModal), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			//var custReqDropDown = await _micrLogic.GetCustRequestsDropDownDataLogic();
			return PartialView("_ViewRequestModal");
		}

		public IActionResult GetDeleteCustomerRequestsModal()
		{
            // ✅ Use helper method
            //var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetDeleteCustomerRequestsModal), this);
            //if (!authResult.IsAuthorized)
            //{
            //    return authResult.JsonResponse!;
            //}

            return PartialView("_DeleteReasonModal");
		}

        [HttpGet]
        public async Task<JsonResult> GetCustomerRequestRecordsData()
        {
            // ✅ Use helper method
            //var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetCustomerRequestRecordsData), this);
            //if (!authResult.IsAuthorized)
            //{
            //    return authResult.JsonResponse!;
            //}

            var getCustomerRequestRecords = await _micrLogic.GetCustomerRequestRecordsDataLogic();

            var encryptedCustomerRequestRecords = getCustomerRequestRecords.Select(s => new
            {
                id = CryptoHelper.Encrypt(s.CustomerRequestHistoryID.ToString()),
                accountNumber = s.AccountNumber,
                accountBranchName = s.AccountBranchName,
                customerName = s.CustomerName,
                bookTypeName = s.BookTypeName,
				quantity = s.Quantity,
				approvalStatus = s.ApprovalStatusName,
				createdByUser = s.CreatedbyUser,
                //createdByUserID = CryptoHelper.Encrypt(s.CreatedByUserID.ToString()),
                createdDate = s.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
            });

            return Json(new { data = encryptedCustomerRequestRecords, Success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> CreateRequest(CreateCustomerRequestInput input)
		{
  		  // ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(CreateRequest), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				// Now map "input" into your internal viewmodel
				var model = new CustomerRequestViewModel
				{
					AccountNumber = input.AccountNumber,
					AccountBankBranchID = input.AccountBankBranchID,
					T24CustomerName = input.T24CustomerName,
					ModifiedCustomerName_1 = input.ModifiedCustomerName_1,
					ModifiedCustomerName_2 = input.ModifiedCustomerName_2,
					BookTypeID = input.BookTypeID,
					Quantity = input.Quantity
				};
                
				var result = await _micrLogic.CreateCustomerRequestLogic(model);
				_logger.LogInformation("Customer request created successfully.");
				return Json(new ResponseMessage { Success = true, Messages = "Customer request created successfully!" });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating customer request");
				return Json(new { Success = false, messages = ex.Message });
            }
        }
	}
}
