using BusinessLogic;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebUI.Controllers
{
    public class BookTypeController : Controller
    {
        private IMicrLogic _micrLogic;

        private ILogger<BookTypeController> _logger;

        private readonly AuthorizationHelper _authHelper;

        private readonly IHttpContextAccessor _httpContextAccessor;

        // Controller name constant
        public const string ControllerName = "BookType";

        public BookTypeController(IMicrLogic micrLogic, ILogger<BookTypeController> logger, AuthorizationHelper authHelper, IHttpContextAccessor httpContextAccessor)
        {
            _micrLogic = micrLogic;
            _logger = logger;
            _authHelper = authHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: BookType
        public async Task<IActionResult> Index()
        {
            var dropdownData = await _micrLogic.GetBookTypeDropdown();
            return View(dropdownData);
        }

        // ===================================
        // Get All BookType Records (for DataTables)
        // ===================================
        [HttpGet]
        public async Task<JsonResult> GetBookTypeRecordsData()
        {
            try
            {
                var getBookTypeRecords = await _micrLogic.GetBookTypeRecordsDataLogic();

                var encryptedBookTypeRecords = getBookTypeRecords.Select(bt => new
                {
                    id = CryptoHelper.Encrypt(bt.BookTypeId.ToString()),
                    bookTypeCode = bt.BookTypeCode,
                    bookTypeName = bt.BookTypeName,
                    accountTypeName = bt.AccountTypeName,
                    transactionCode = bt.TransactionCode,
                    numberOfLeaflet = bt.NumberOfLeaflet,
                    fullname = bt.Fullname,
                    createdByUserID = CryptoHelper.Encrypt(bt.CreatedByUserID.ToString()),
                    createdDate = bt.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
                });

                return Json(new { data = encryptedBookTypeRecords, Success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching book type records");
                return Json(new { data = new List<object>(), Success = false, message = ex.Message });
            }
        }

        // ===================================
        // Create BookType
        // ===================================
        [HttpPost]
        public async Task<JsonResult> CreateBookType(string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID)
        {
            try
            {
                var result = await _micrLogic.CreateBookTypeLogic(BookTypeCode, BookTypeName, AccountTypeID, TransactionCodeID, NumberOfLeafletID);

                if (result.Success)
                {
                    _logger.LogInformation("Book Type created successfully: {BookTypeCode}", BookTypeCode);
                    return Json(new { success = true, messages = "Book Type added successfully!" });
                }
                else
                {
                    return Json(new { success = false, messages = result.Messages });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book type");
                return Json(new { success = false, messages = ex.Message });
            }
        }

        // ===================================
        // Get BookType By ID (for View/Edit)
        // ===================================
        [HttpGet]
        public async Task<JsonResult> GetBookTypeById(string id)
        {
            try
            {
                // Decrypt the ID
                var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

                // Get the book type record
                var bookType = await _micrLogic.GetBookTypeByIdLogic(decryptedId);

                if (bookType == null)
                {
                    return Json(new { success = false, messages = "Book Type not found." });
                }

                var result = new
                {
                    id = CryptoHelper.Encrypt(bookType.BookTypeId.ToString()),
                    bookTypeCode = bookType.BookTypeCode,
                    bookTypeName = bookType.BookTypeName,
                    accountTypeId = bookType.AccountTypeID,
                    accountTypeName = bookType.AccountTypeName,
                    transactionCodeId = bookType.TransactionCodeID,
                    transactionCode = bookType.TransactionCode,
                    numberOfLeafletId = bookType.NumberOfLeafletID,
                    numberOfLeaflet = bookType.NumberOfLeaflet,
                    createdByName = bookType.Fullname ?? "Unknown",
                    dateCreated = bookType.CreatedDate.ToString("MM/dd/yyyy hh:mm tt")
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching book type by ID");
                return Json(new { success = false, messages = "An error occurred: " + ex.Message });
            }
        }

        // ===================================
        // Update BookType
        // ===================================
        [HttpPost]
        public async Task<JsonResult> UpdateBookType(string Id, string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID)
        {
            try
            {
                // Decrypt the ID
                var decryptedId = long.Parse(CryptoHelper.Decrypt(Id));

                var result = await _micrLogic.UpdateBookTypeLogic(decryptedId, BookTypeCode, BookTypeName, AccountTypeID, TransactionCodeID, NumberOfLeafletID);

                if (result.Success)
                {
                    _logger.LogInformation("Book Type updated successfully: {BookTypeCode}", BookTypeCode);
                    return Json(new { success = true, messages = "Book Type updated successfully!" });
                }
                else
                {
                    return Json(new { success = false, messages = result.Messages });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book type");
                return Json(new { success = false, messages = "An error occurred: " + ex.Message });
            }
        }

        // ===================================
        // Delete BookType
        // ===================================
        [HttpPost]
        public async Task<JsonResult> DeleteBookType(string id,string reason)
        {
            try
            {
                // Decrypt the ID
                var decryptedId = long.Parse(CryptoHelper.Decrypt(id));

                var result = await _micrLogic.DeleteBookTypeLogic(decryptedId);

                if (result.Success)
                {
                    _logger.LogInformation("Book Type deleted successfully: {BookTypeId} for reason:{Reason}", decryptedId, reason);
                    return Json(new { success = true, messages = "Book Type deleted successfully!" });
                }
                else
                {
                    return Json(new { success = false, messages = result.Messages });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book type");
                return Json(new { success = false, messages = "An error occurred: " + ex.Message });
            }
        }
    }
}