using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
	public class CurrencyController : Controller
	{
		private IMicrLogic _micrLogic;

		private ILogger<CurrencyController> _logger;

		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		// ✅ Controller name constant
		public const string ControllerName = "Currency";

		public CurrencyController(IMicrLogic micrLogic, ILogger<CurrencyController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authHelper;
			_httpContextAccessor = httpContextAccessor;
		}

		// GET: Currency
		public async Task<IActionResult> Index()
		{
			var currencyDrop = await _micrLogic.GetCurrencyDropdown();

			return View(currencyDrop);
		}

		// ===================================
		// Get All Currency Records (for DataTables)
		// ===================================
		[HttpGet]
		public async Task<JsonResult> GetCurrencyRecordsData()
		{
			try
			{
				var getCurrencyRecords = await _micrLogic.GetCurrencyRecordsDataLogic();

				var encryptedCurrencyRecords = getCurrencyRecords.Select(c => new
				{
					id = CryptoHelper.Encrypt(c.CurrencyId.ToString()),
					currencyCode = c.CurrencyCode,
					currencyName = c.CurrencyName,
					symbol = c.Symbol ?? "",
					isActive = c.IsActive,
					statusName= c.StatusName,
					fullname = c.Fullname,
					createdByUserID = CryptoHelper.Encrypt(c.CreatedByUserID.ToString()),
					createdDate = c.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				});

				return Json(new { data = encryptedCurrencyRecords, Success = true });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching currency records");
				return Json(new { data = new List<object>(), Success = false, message = ex.Message });
			}
		}

		// ===================================
		// Create Currency
		// ===================================
		[HttpPost]
		public async Task<JsonResult> CreateCurrency(string CurrencyCode, string CurrencyName, string Symbol, long IsActive)
		{
			try
			{
				var result = await _micrLogic.CreateCurrencyLogic(CurrencyCode, CurrencyName, Symbol ?? "", IsActive);

				if (result.Success)
				{
					_logger.LogInformation("Currency created successfully: {CurrencyName}", CurrencyName);
					return Json(new { success = true, messages = "Currency added successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating currency");
				return Json(new { success = false, messages = ex.Message });
			}
		}

		// ===================================
		// Get Currency By ID (for View/Edit)
		// ===================================
		[HttpGet]
		public async Task<JsonResult> GetCurrencyById(string id)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// Get the currency record
				var currency = await _micrLogic.GetCurrencyByIdLogic(decryptedId);

				if (currency == null)
				{
					return Json(new { success = false, messages = "Currency not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(currency.CurrencyId.ToString()),
					currencyCode = currency.CurrencyCode,
					currencyName = currency.CurrencyName,
					symbol = currency.Symbol ?? "",
					isActive = currency.IsActive,
					statusName=currency.StatusName,
					createdByName = currency.Fullname ?? "Unknown",
					dateCreated = currency.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				};

				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching currency by ID");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Update Currency
		// ===================================
		[HttpPost]
		public async Task<JsonResult> UpdateCurrency(string Id, string CurrencyCode, string CurrencyName, string Symbol, long IsActive)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				var result = await _micrLogic.UpdateCurrencyLogic(decryptedId, CurrencyCode, CurrencyName, Symbol ?? "", IsActive);

				if (result.Success)
				{
					_logger.LogInformation("Currency updated successfully: {CurrencyName}", CurrencyName);
					return Json(new { success = true, messages = "Currency updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating currency");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Delete Currency
		// ===================================
		[HttpPost]
		public async Task<JsonResult> DeleteCurrency(string id, string reason)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				var result = await _micrLogic.DeleteCurrencyLogic(decryptedId);

				if (result.Success)
				{
					_logger.LogInformation("Currency deleted successfully: {CurrencyId} for reason: {Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "Currency deleted successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting currency");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}
	}
}