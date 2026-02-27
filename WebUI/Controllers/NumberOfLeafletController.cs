using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
	public class NumberOfLeafletController : Controller
	{
		private readonly IMicrLogic _micrLogic;
		private readonly ILogger<NumberOfLeafletController> _logger;
		private readonly AuthorizationHelper _authHelper;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public NumberOfLeafletController(IMicrLogic micrLogic, ILogger<NumberOfLeafletController> logger, AuthorizationHelper authhelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authhelper;
			_httpContextAccessor = httpContextAccessor;
		}

		// GET: NumberOfLeaflet
		public IActionResult Index()
		{
			return View();
		}

		// GET: NumberOfLeaflet/GetNumberOfLeafletRecordsData
		[HttpGet]
		public async Task<JsonResult> GetNumberOfLeafletRecordsData()
		{
			try
			{
				var leaflets = await _micrLogic.GetNumberOfLeafletRecordsDataLogic();

				var encrypted = leaflets.Select(l => new
				{
					id = CryptoHelper.Encrypt(l.NumberOfLeafletId.ToString()),
					name = l.NumberOfLeaflet,
					description = l.Description,
					fullname = l.Fullname,
					createdByUserID = CryptoHelper.Encrypt(l.CreatedByUserID.ToString()),
					createdDate = l.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
				});

				return Json(new { data = encrypted, success = true });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error loading number of leaflet records");
				return Json(new { success = false, message = ex.Message });
			}
		}

		// POST: NumberOfLeaflet/CreateNumberOfLeaflet
		[HttpPost]
		public async Task<JsonResult> CreateNumberOfLeaflet(string Name, string Description)
		{
			try
			{
				var result = await _micrLogic.CreateNumberOfLeafletLogic(Name, Description);

				if (result.Success)
				{
					_logger.LogInformation("Number of Leaflet created successfully: {Name}", Name);
					return Json(new { success = true, messages = "Number of Leaflet added successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating number of leaflet");
				return Json(new { success = false, messages = "Error: " + ex.Message });
			}
		}

		// GET: NumberOfLeaflet/GetNumberOfLeafletById
		[HttpGet]
		public async Task<JsonResult> GetNumberOfLeafletById(string id)
		{
			try
			{
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				var leaflet = await _micrLogic.GetNumberOfLeafletByIdLogic(decryptedId);

				if (leaflet == null)
				{
					return Json(new { success = false, messages = "Number of Leaflet not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(leaflet.NumberOfLeafletId.ToString()),
					name = leaflet.NumberOfLeaflet,
					description = leaflet.Description,
					createdByName = leaflet.Fullname ?? "Unknown",
					dateCreated = leaflet.CreatedDate
				};

				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching number of leaflet by ID");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// POST: NumberOfLeaflet/UpdateNumberOfLeaflet
		[HttpPost]
		public async Task<JsonResult> UpdateNumberOfLeaflet(string Id, string Name, string Description)
		{
			try
			{
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				var result = await _micrLogic.UpdateNumberOfLeafletLogic(decryptedId, Name, Description);

				if (result.Success)
				{
					_logger.LogInformation("Number of Leaflet updated successfully: {Name}", Name);
					return Json(new { success = true, messages = "Number of Leaflet updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating number of leaflet");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// POST: NumberOfLeaflet/DeleteNumberOfLeaflet
		[HttpPost]
		public async Task<JsonResult> DeleteNumberOfLeaflet(string id, string reason)
		{
			try
			{
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// need to send reason to DeleteNumberOfLeafletLogic logic for Audit Trail later
				var result = await _micrLogic.DeleteNumberOfLeafletLogic(decryptedId);

				if (result.Success)
				{
					_logger.LogInformation("Number of Leaflet deleted successfully: {Id} for reason: {Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "Number of Leaflet deleted successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error deleting number of leaflet");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}
	}
}