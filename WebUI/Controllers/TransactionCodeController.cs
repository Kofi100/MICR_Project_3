using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
	public class TransactionCodeController : Controller
	{
		private IMicrLogic _micrLogic;

		private ILogger<TransactionCodeController> _logger;

		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		// Controller name constant
		public const string ControllerName = "TransactionCode";

		public TransactionCodeController(IMicrLogic micrLogic, ILogger<TransactionCodeController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authHelper;
			_httpContextAccessor = httpContextAccessor;
		}

		// GET: TransactionCode
		public IActionResult Index()
		{
			return View();
		}

		// ===================================
		// Get All TransactionCode Records (for DataTables)
		// ===================================
		[HttpGet]
		public async Task<JsonResult> GetTransactionCodeRecordsData()
		{
			try
			{
				var getTransactionCodeRecords = await _micrLogic.GetTransactionCodeRecordsDataLogic();

				var encryptedTransactionCodeRecords = getTransactionCodeRecords.Select(tc => new
				{
					id = CryptoHelper.Encrypt(tc.TransactionCodeId.ToString()),
					code = tc.Code,
					description = tc.Description,
					fullname = tc.Fullname,
					createdByUserID = CryptoHelper.Encrypt(tc.CreatedByUserID.ToString()),
					createdDate = tc.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				});

				return Json(new { data = encryptedTransactionCodeRecords, Success = true });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching transaction code records");
				return Json(new { data = new List<object>(), Success = false, message = ex.Message });
			}
		}

		// ===================================
		// Create TransactionCode
		// ===================================
		[HttpPost]
		public async Task<JsonResult> CreateTransactionCode(string Code, string Description)
		{
			try
			{
				var result = await _micrLogic.CreateTransactionCodeLogic(Code, Description);

				if (result.Success)
				{
					_logger.LogInformation("Transaction Code created successfully: {Code}", Code);
					return Json(new { success = true, messages = "Transaction Code added successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating transaction code");
				return Json(new { success = false, messages = ex.Message });
			}
		}

		// ===================================
		// Get TransactionCode By ID (for View/Edit)
		// ===================================
		[HttpGet]
		public async Task<JsonResult> GetTransactionCodeById(string id)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// Get the transaction code record
				var transactionCode = await _micrLogic.GetTransactionCodeByIdLogic(decryptedId);

				if (transactionCode == null)
				{
					return Json(new { success = false, messages = "Transaction Code not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(transactionCode.TransactionCodeId.ToString()),
					code = transactionCode.Code,
					description = transactionCode.Description,
					createdByName = transactionCode.Fullname ?? "Unknown",
					dateCreated = transactionCode.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				};

				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching transaction code by ID");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Update TransactionCode
		// ===================================
		[HttpPost]
		public async Task<JsonResult> UpdateTransactionCode(string Id, string Code, string Description)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				var result = await _micrLogic.UpdateTransactionCodeLogic(decryptedId, Code, Description ?? "");

				if (result.Success)
				{
					_logger.LogInformation("Transaction Code updated successfully: {Code}", Code);
					return Json(new { success = true, messages = "Transaction Code updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating transaction code");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Delete TransactionCode
		// ===================================
		[HttpPost]
		public async Task<JsonResult> DeleteTransactionCode(string id, string reason)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// need to send reason to DeleteTransactionCodeLogic logic for Audit Trail later

				var result = await _micrLogic.DeleteTransactionCodeLogic(decryptedId);

				if (result.Success)
				{
					
					_logger.LogInformation("Transaction Code deleted successfully: {TransactionCodeId} for Reason:{Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "Transaction Code deleted successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting transaction code");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}
	}
}