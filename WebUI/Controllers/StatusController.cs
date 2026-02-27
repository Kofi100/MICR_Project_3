using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace WebUI.Controllers
{
	public class StatusController : Controller
	{
		private IMicrLogic _micrLogic;

		private ILogger<StatusController> _logger;

		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		// ✅ Controller name constant
		public const string ControllerName = "Status";

		public StatusController(IMicrLogic micrLogic, ILogger<StatusController> logger, AuthorizationHelper authhelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authhelper;
			_httpContextAccessor = httpContextAccessor;
		}

		// GET: Status
		public IActionResult Index()
		{
			return View();
		}

		// POST: Status/CreateStatus
		[HttpPost]
		public async Task<JsonResult> CreateStatus(string Name, string Description)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(CreateStatus), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				var result = await _micrLogic.CreateStatusLogic(Name, Description);
				_logger.LogInformation("Status created successfully: {StatusName}", Name);
				return Json(new ResponseMessage { Success = true, Messages = "Status added successfully!" });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating status");
				return Json(new { Success = false, messages = ex.Message });
			}
		}

		[HttpGet]
		public async Task<JsonResult> GetStatusRecordsData()
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetStatusRecordsData), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			var getStatusRecords = await _micrLogic.GetStatusRecordsDataLogic();

			var encryptedStatusRecords = getStatusRecords.Select(s => new
			{
				id = CryptoHelper.Encrypt(s.StatusId.ToString()),
				name = s.StatusName,
				description = s.Description,
				fullname = s.Fullname,
				createdByUserID = CryptoHelper.Encrypt(s.CreatedByUserID.ToString()),
				createdDate = s.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
			});

			return Json(new { data = encryptedStatusRecords, Success = true });
		}

		[HttpGet]
		public async Task<JsonResult> GetStatusById(string id)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetStatusById), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				// Decrypt the ID

				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// Get the status record
				var status = await _micrLogic.GetStatusByIdLogic(decryptedId);

				if (status == null)
				{
					return Json(new { success = false, messages = "Status not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(status.StatusId.ToString()),
					name = status.StatusName,
					description = status.Description,
					createdByName = status.Fullname ?? "Unknown",
					dateCreated = status.CreatedDate
				};

				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching status by ID");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// POST: Status/UpdateStatus
		[HttpPost]
		public async Task<JsonResult> UpdateStatus(string Id, string Name, string Description)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				var result = await _micrLogic.UpdateStatusLogic(decryptedId, Name, Description);

				if (result.Success)
				{
					_logger.LogInformation("Status updated successfully: {StatusName}", Name);
					return Json(new { success = true, messages = "Status updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating status");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}
		// POST: Status/DeleteStatus
		[HttpPost]
		public async Task<JsonResult> DeleteStatus(string id, string reason)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// TODO : have to send reason through DeleteStatusLogic for Audit Trail soon
				var result = await _micrLogic.DeleteStatusLogic(decryptedId);

				if (result.Success)
				{
					_logger.LogInformation("Status deleted successfully: {StatusId} for reason: {Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "Status deleted successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting status");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}
	}

}
