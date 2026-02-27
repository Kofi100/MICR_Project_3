using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class TransferController : Controller
    {
        private readonly IMicrLogic _micrLogic;
        private readonly ILogger<TransferController> _logger;

        public TransferController(IMicrLogic micrLogic, ILogger<TransferController> logger)
        {
            _micrLogic = micrLogic;
            _logger = logger;
        }

        // GET: Transfer/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                // Load users dropdown for the page

                //todo:change to TransferUserDropdownLogic
                var users = await _micrLogic.GetUsersDropdownLogic();

                var model = new UserTransferDTO
                {
                    Users = users
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading User Transfer page");
                return View(new UserTransferDTO());
            }
        }

        // ===================================
        // AJAX: Get Users Dropdown
        // ===================================
        [HttpGet]
        public async Task<JsonResult> GetUsersDropdown()
        {
            try
            {
                var users = await _micrLogic.GetUsersDropdownLogic();

                return Json(new { success = true, data = users });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching users dropdown");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================
        // AJAX: Get User Details (Auto-Populate)
        // ===================================
        [HttpGet]
        public async Task<JsonResult> GetUserDetails(long userId)
        {
            try
            {
                var userDetails = await _micrLogic.GetUserTransferDetailsLogic(userId);

                if (userDetails == null)
                {
                    return Json(new { success = false, message = "User not found." });
                }

                var result = new
                {
                    userId = userDetails.UserId,
                    fullname = userDetails.Fullname,
                    bankId = userDetails.BankId,
                    currentBankName = userDetails.CurrentBankName ?? "N/A",
                    branchId = userDetails.BankBranchId,
                    currentBranchName = userDetails.CurrentBranchName ?? "N/A"
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user details for UserId: {UserId}", userId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================
        // AJAX: Get Banks Dropdown
        // ===================================
        [HttpGet]
        public async Task<JsonResult> GetBanksDropdown()
        {
            try
            {
                var banks = await _micrLogic.GetBanksDropdownLogic();

                return Json(new { success = true, data = banks });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching banks dropdown");
                return Json(new { success = false, message = ex.Message });
            }
        }

        //// ===================================
        //// AJAX: Get Branches Excluding Current Bank
        //// ===================================
        //[HttpGet]
        //public async Task<JsonResult> GetBranchesExcludeBank(long excludeBankId,string userId)
        //{
        //    try
        //    {
        //        var branches = await _micrLogic.GetBranchesExcludeCurrentLogic(excludeBankId);

        //        return Json(new { success = true, data = branches });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error fetching branches excluding BankId: {BankId}", excludeBankId);
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}

		// ===================================
		// AJAX: Get Branches for a Bank (Excluding Current)
		// ===================================
		[HttpGet]
		public async Task<JsonResult> GetTransferBranches(long bankId, string userId)
		{
			try
			{
				if (bankId <= 0 || string.IsNullOrEmpty(userId))
				{
					return Json(new { success = false, message = "Invalid bank or user selected." });
				}

				// Call the Logic layer with both parameters
				var branches = await _micrLogic.GetBranchesExcludeCurrentLogic(bankId, userId);

				return Json(new { success = true, data = branches });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error loading branches for bank {BankId}", bankId);
				return Json(new { success = false, message = ex.Message });
			}
		}

		// ===================================
		// AJAX: Get Branches by Bank
		// ===================================
		[HttpGet]
        public async Task<JsonResult> GetBranchesByBank(long bankId)
        {
            try
            {
                var branches = await _micrLogic.GetBranchesByBankLogic(bankId);

                return Json(new { success = true, data = branches });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching branches for BankId: {BankId}", bankId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================
        // POST: Transfer User to New Branch
        // ===================================
        [HttpPost]
        public async Task<JsonResult> TransferUser(long userId, long newBranchId)
        {
            try
            {
                if (userId <= 0)
                {
                    return Json(new { success = false, message = "Please select a user." });
                }

                if (newBranchId <= 0)
                {
                    return Json(new { success = false, message = "Please select a new branch." });
                }

                var result = await _micrLogic.UpdateUserTransferLogic(userId, newBranchId);

                if (result.Success)
                {
                    _logger.LogInformation("User {UserId} transferred to Branch {BranchId}", userId, newBranchId);
                    return Json(new { success = true, message = result.Messages });
                }
                else
                {
                    return Json(new { success = false, message = result.Messages });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error transferring user");
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }
    }
}