using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
	public class AccountTypeController : Controller
	{
		private readonly IMicrLogic _micrLogic;
		private readonly ILogger<AccountTypeController> _logger;
		private readonly AuthorizationHelper _authHelper;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public AccountTypeController(IMicrLogic micrLogic, ILogger<AccountTypeController> logger, AuthorizationHelper authhelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authhelper;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<IActionResult> Index()
		{
			var accountTypeDrop = await _micrLogic.GetAccountTypeDropdown();
			return View(accountTypeDrop);
		}

		// GET: AccountType/GetAccountTypeRecordsData
		[HttpGet]
		public async Task<JsonResult> GetAccountTypeRecordsData()
		{
			try
			{
				var accountTypes = await _micrLogic.GetAccountTypeDataLogic();

				var encrypted = accountTypes.Select(l => new
				{
					id = CryptoHelper.Encrypt(l.AccountTypeId.ToString()),
					name = l.AccountTypeName,
					code = l.AccountTypeCode,
					//description = l.Description,
					isActive = l.IsActive,
					statusName=l.StatusName,
					fullname = l.Fullname,
					createdByUserID = CryptoHelper.Encrypt(l.CreatedByUserID.ToString()),
					createdDate = l.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				});

				// Use PascalCase for consistency with other controllers (frontend accepts either)
				// success response
				return Json(new { data = encrypted, success = true });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error loading account types records");
				// error response (catch)
				return Json(new { success = false, message = ex.Message });
			}
		}

		// GET: AccountType/GetAccountTypeById
		[HttpGet]
		public async Task<JsonResult> GetAccountTypeById(string id)
		{
			try
			{
				// decrypt incoming id (frontend sends encrypted id)
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				var accountTypes = await _micrLogic.GetAccountTypeDataLogic();
				var accountType = accountTypes.FirstOrDefault(a => a.AccountTypeId == decryptedId);

				if (accountType == null)
				{
					// not found
					return Json(new { success = false, message = "Account Type not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(accountType.AccountTypeId.ToString()),
					name = accountType.AccountTypeName,
					code = accountType.AccountTypeCode,
					isActive = accountType.IsActive,
					statusName=accountType.StatusName,
					createdByName = accountType.Fullname ?? "Unknown",
					dateCreated = accountType.CreatedDate
				};

				// success
				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching account type by ID");
				// catch
				return Json(new { success = false, message = "An error occurred: " + ex.Message });
			}
		}


		// ===================================
		// Create Account Type
		// ===================================
		[HttpPost]
		public async Task<JsonResult> CreateAccountType(string AccountTypeCode, string AccountTypeName, long IsActive)
		{
			try
			{
				// Calling the Logic layer with the long names mapped from the form
				var result = await _micrLogic.CreateAccountTypeLogic(AccountTypeCode, AccountTypeName, IsActive);

				if (result.Success)
				{
					_logger.LogInformation("Account Type created successfully: {AccountTypeName}", AccountTypeName);
					return Json(new { success = true, messages = "Account Type added successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating Account Type");
				return Json(new { success = false, messages = ex.Message });
			}
		}

		// ===================================
		// Update Account Type
		// ===================================
		[HttpPost]
		public async Task<JsonResult> UpdateAccountType(string Id, string AccountTypeCode, string AccountTypeName, long IsActive)
		{
			try
			{
				// Decrypt the ID (ensure Id is passed as a string from the JS)
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				// Note: UpdateAccountTypeLogic in IMicrLogic uses (long id, string Code, string Name, bool IsActive)
				var result = await _micrLogic.UpdateAccountTypeLogic(decryptedId, AccountTypeCode, AccountTypeName, IsActive);

				if (result.Success)
				{
					_logger.LogInformation("Account Type updated successfully: {AccountTypeName}", AccountTypeName);
					return Json(new { success = true, messages = "Account Type updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating Account Type");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Delete AccountType
		// ===================================
		[HttpPost]
		public async Task<JsonResult> DeleteAccountType(string id, string reason)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// TODO: need to add reason for deleting to DeleteAccountTypeLogic
				var result = await _micrLogic.DeleteAccountTypeLogic(decryptedId);

				if (result.Success)
				{
					//reason is now supplied to Logger
					_logger.LogInformation("AccountType deleted successfully: {AccountTypeId},for reason:{Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "AccountType deleted successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting account type");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}


	}
}
