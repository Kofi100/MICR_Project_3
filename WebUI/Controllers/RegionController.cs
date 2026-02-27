using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace WebUI.Controllers
{
    public class RegionController : Controller
    {
        private readonly IMicrLogic _micrLogic;
        private readonly ILogger<RegionController> _logger;
		private readonly AuthorizationHelper _authHelper;

		private readonly IHttpContextAccessor _httpContextAccessor;

		public RegionController(IMicrLogic micrLogic, ILogger<RegionController> logger, AuthorizationHelper authhelper, IHttpContextAccessor httpContextAccessor)
		{
			_micrLogic = micrLogic;
			_logger = logger;
			_authHelper = authhelper;
			_httpContextAccessor = httpContextAccessor;
		}

		// GET: Region
		public async Task<IActionResult> Index()
        {
            var regions = await _micrLogic.GetRegionRecordsDataLogic();
            // pass the mapped list to the view for server-side rendering
            return View(regions);
        }

		// GET: Region/GetRegionRecordsData
		[HttpGet]
        public async Task<JsonResult> GetRegionRecordsData()
        {
            try
            {
                var regions = await _micrLogic.GetRegionRecordsDataLogic();

                var encrypted = regions.Select(r => new
                {
                    id = CryptoHelper.Encrypt(r.RegionId.ToString() ?? string.Empty),
                    name = r.RegionName,
                    description = r.Description,
                    fullname = r.Fullname,
                    createdByUserID = CryptoHelper.Encrypt(r.CreatedByUserID.ToString()),
                    createdDate = r.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
                });

                return Json(new { data = encrypted, Success = true });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error loading region records");
                return Json(new { Success = false, message = ex.Message });
            }
        }

		// POST: Region/CreateRegion
		[HttpPost]
		public async Task<JsonResult> CreateRegion(string Name, string Description)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(CreateRegion), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				var result = await _micrLogic.CreateRegionLogic(Name, Description);
				_logger.LogInformation("Region created successfully: {RegionName}", Name);
				return Json(new ResponseMessage { Success = true, Messages = "Region added successfully!" });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error creating region");
				return Json(new { Success = false, message = ex.Message });
			}
		}

		[HttpGet]
		public async Task<JsonResult> GetRegionById(string id)
		{
			// ✅ Use helper method
			//var authResult = _authHelper.CheckAuthorization(ControllerName, nameof(GetRegionById), this);
			//if (!authResult.IsAuthorized)
			//{
			//    return authResult.JsonResponse!;
			//}

			try
			{
				// Decrypt the ID

				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// Get the region record
				var region = await _micrLogic.GetRegionByIdLogic(decryptedId);

				if (region == null)
				{
					return Json(new { success = false, messages = "Region not found." });
				}

				var result = new
				{
					id = CryptoHelper.Encrypt(region.RegionId.ToString()),
					name = region.RegionName,
					description = region.Description,
					createdByName = region.Fullname ?? "Unknown",
					dateCreated = region.CreatedDate
				};

				return Json(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error fetching region by ID");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}


		// POST: Status/UpdateRegion
		[HttpPost]
		public async Task<JsonResult> UpdateRegion(string Id, string Name, string Description)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

				var result = await _micrLogic.UpdateRegionLogic(decryptedId, Name, Description);

				if (result.Success)
				{
					_logger.LogInformation("Region updated successfully: {RegionName}", Name);
					return Json(new { success = true, messages = "Region updated successfully!" });
				}
				else
				{
					return Json(new { success = false, messages = result.Messages });
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating region");
				return Json(new { success = false, messages = "An error occurred: " + ex.Message });
			}
		}

		// ===================================
		// Delete Region
		// ===================================
		[HttpPost]
		public async Task<JsonResult> DeleteRegion(string id, string reason)
		{
			try
			{
				// Decrypt the ID
				var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

				// TODO : have to send reason through DeleteRegionLogic for Audit Trail soon
				var result = await _micrLogic.DeleteRegionLogic(decryptedId);

				if (result.Success)
				{
					_logger.LogInformation("Region deleted successfully: {RegionId} for reason: {Reason}", decryptedId, reason);
					return Json(new { success = true, messages = "Region deleted successfully!" });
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
