using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BusinessLogic.Validation;
using DataAccessLogic;
using Domain;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace BusinessLogic
{
    public class MicrLogic : IMicrLogic
    {
        private DbConnectionString _connectionStrings;

        private AppSettings _appSettings;

        private IMapper _mapper;

        private SecurityDataAccess _securityDataAccess;

        private MicrDataAccess _micrDataAccess;

        private readonly IHttpContextAccessor _httpContextAccessor;

        private T24RestClient _t24restClient;


		public MicrLogic(IOptions<DbConnectionString> connectionString, IOptions<AppSettings> appSettings, IMapper mapper, IHttpContextAccessor httpContextAccessor, T24RestClient t24restClient)
        {
            _connectionStrings = connectionString.Value;

            _appSettings = appSettings.Value;

            _mapper = mapper;

            _securityDataAccess = new SecurityDataAccess(_connectionStrings.MicrAppConnection);

            _micrDataAccess = new MicrDataAccess(_connectionStrings.MicrAppConnection);

            _httpContextAccessor = httpContextAccessor;

            _t24restClient = t24restClient;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateStatusLogic(string Name, string Description)
        {

            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            // Implement the logic to create a new Status entity
            StatusViewModel newStatus = new StatusViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new StatusValidation().Validate(newStatus);
            if (validationResponse.IsValid)
            {
                newStatus.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                var mappedStatus = _mapper.Map<Status>(newStatus);
                await _micrDataAccess.CreateStatusAsync(mappedStatus);

                return new ResponseMessage();
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get Status Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetStatusList>> GetStatusRecordsDataLogic()
        {
            return _micrDataAccess.GetStatusRecordsDataAsync();
        }

        /// <summary>
        /// Get Status Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetStatusList> GetStatusByIdLogic(long id)
        {
            return await _micrDataAccess.GetStatusByIdAsync(id);
        }

        /// <summary>
        /// Update Status Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateStatusLogic(long id, string Name, string Description)
        {
            // Validate the input
            StatusViewModel updateStatus = new StatusViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new StatusValidation().Validate(updateStatus);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateStatusAsync(id, Name, Description);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Status updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Returns list of regions by delegating to MicrDataAccess
        /// </summary>
        public Task<List<GetRegionList>> GetRegionRecordsDataLogic()
        {
            return _micrDataAccess.GetRegionRecordsDataAsync();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateRegionLogic(string Name, string Description)
        {

            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            // Implement the logic to create a new Status entity
            RegionViewModel newRegion = new RegionViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new RegionValidation().Validate(newRegion);
            if (validationResponse.IsValid)
            {
                newRegion.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                var mappedRegion = _mapper.Map<Region>(newRegion);
                await _micrDataAccess.CreateRegionAsync(mappedRegion);

                return new ResponseMessage();
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get Status Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetRegionList> GetRegionByIdLogic(long id)
        {
            return await _micrDataAccess.GetRegionByIdAsync(id);
        }


        /// <summary>
        /// Update Status Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateRegionLogic(long id, string Name, string Description)
        {
            // Validate the input
            RegionViewModel updateRegion = new RegionViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new RegionValidation().Validate(updateRegion);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateRegionAsync(id, Name, Description);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Region updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }



        public async Task<ResponseMessage> DeleteRegionLogic(long id)
        {
            try
            {
                // Call data access to execute stored procedure sp_Delete_Region
                await _micrDataAccess.DeleteRegionAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Region deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Return failure response; logging can be added if a logger is available
                return new ResponseMessage
                {
                    Success = false,
                    Messages = ex.Message,
                    ExtraInfo = "Delete Error"
                };
            }
        }

        /// <summary>
        /// Delete Status Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteStatusLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteStatusAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Status deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting status: " + ex.Message
                };
            }
        }


        // ================================================================
        // NumberOfLeaflet Methods
        // ================================================================

        /// <summary>
        /// Get NumberOfLeaflet Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetNumberOfLeafletList>> GetNumberOfLeafletRecordsDataLogic()
        {
            return _micrDataAccess.GetNumberOfLeafletRecordsDataAsync();
        }

        /// <summary>
        /// Create NumberOfLeaflet Record
        /// </summary>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateNumberOfLeafletLogic(string Name, string Description)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            NumberOfLeafletViewModel newLeaflet = new NumberOfLeafletViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new NumberOfLeafletValidation().Validate(newLeaflet);
            if (validationResponse.IsValid)
            {
                newLeaflet.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                // AutoMapper implementation
                var mappedLeaflet = _mapper.Map<NumberOfLeaflet>(newLeaflet);
                await _micrDataAccess.CreateNumberOfLeafletAsync(mappedLeaflet);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Number of Leaflet added successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get NumberOfLeaflet Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetNumberOfLeafletList> GetNumberOfLeafletByIdLogic(long id)
        {
            return await _micrDataAccess.GetNumberOfLeafletByIdAsync(id);
        }

        /// <summary>
        /// Update NumberOfLeaflet Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="Name"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateNumberOfLeafletLogic(long id, string Name, string Description)
        {
            NumberOfLeafletViewModel updateLeaflet = new NumberOfLeafletViewModel
            {
                Name = Name,
                Description = Description
            };

            var validationResponse = new NumberOfLeafletValidation().Validate(updateLeaflet);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateNumberOfLeafletAsync(id, Name, Description);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Number of Leaflet updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Delete NumberOfLeaflet Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteNumberOfLeafletLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteNumberOfLeafletAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Number of Leaflet deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    return new ResponseMessage
                    {
                        Success = false,
                        Messages = "Cannot delete this Number of Leaflet because it is being used by other records."
                    };
                }

                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting Number of Leaflet: " + ex.Message
                };
            }
        }

        /// <summary>
        /// Get AccountType Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetAccountTypeList>> GetAccountTypeDataLogic()
        {
            return _micrDataAccess.GetAccountTypeRecordsDataAsync();
        }

        /// <summary>
        /// Get AccountType Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetAccountTypeList> GetAccountTypeByIdLogic(long id)
        {
            return await _micrDataAccess.GetAccountTypeByIdAsync(id);
        }


        // ================================================================
        // Currency Methods
        // ================================================================

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<CurrencyDTO> GetCurrencyDropdown()
        {
            return _micrDataAccess.GetCurrencyDropdownAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<AccountTypeDTO> GetAccountTypeDropdown()
        {
            return _micrDataAccess.GetAccountTypeDropdownAsync();
        }

        /// <summary>
        /// Get Currency Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetCurrencyList>> GetCurrencyRecordsDataLogic()
        {
            return _micrDataAccess.GetCurrencyRecordsDataAsync();
        }

        /// <summary>
        /// Create Currency Record
        /// </summary>
        /// <param name="CurrencyCode"></param>
        /// <param name="CurrencyName"></param>
        /// <param name="Symbol"></param>
        /// <param name="IsActive"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateCurrencyLogic(string CurrencyCode, string CurrencyName, string Symbol, long IsActive)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            CurrencyViewModel newCurrency = new CurrencyViewModel
            {
                CurrencyCode = CurrencyCode,
                CurrencyName = CurrencyName,
                Symbol = Symbol,
                IsActive = IsActive
            };

            var validationResponse = new CurrencyValidation().Validate(newCurrency);
            if (validationResponse.IsValid)
            {
                newCurrency.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                // AutoMapper implementation
                var mappedCurrency = _mapper.Map<Currency>(newCurrency);
                await _micrDataAccess.CreateCurrencyAsync(mappedCurrency);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Currency added successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get Currency Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetCurrencyList> GetCurrencyByIdLogic(long id)
        {
            return await _micrDataAccess.GetCurrencyByIdAsync(id);
        }

        /// <summary>
        /// Update Currency Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="CurrencyCode"></param>
        /// <param name="CurrencyName"></param>
        /// <param name="Symbol"></param>
        /// <param name="IsActive"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateCurrencyLogic(long id, string CurrencyCode, string CurrencyName, string Symbol, long IsActive)
        {
            CurrencyViewModel updateCurrency = new CurrencyViewModel
            {
                CurrencyCode = CurrencyCode,
                CurrencyName = CurrencyName,
                Symbol = Symbol,
                IsActive = IsActive
            };

            var validationResponse = new CurrencyValidation().Validate(updateCurrency);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateCurrencyAsync(id, CurrencyCode, CurrencyName, Symbol, IsActive);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Currency updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Delete Currency Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteCurrencyLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteCurrencyAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Currency deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    return new ResponseMessage
                    {
                        Success = false,
                        Messages = "Cannot delete this Currency because it is being used by other records."
                    };
                }

                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting Currency: " + ex.Message
                };
            }
        }

        // ================================================================
        // TransactionCode Methods
        // ================================================================

        /// <summary>
        /// Get TransactionCode Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetTransactionCodeList>> GetTransactionCodeRecordsDataLogic()
        {
            return _micrDataAccess.GetTransactionCodeRecordsDataAsync();
        }

        /// <summary>
        /// Create TransactionCode Record
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateTransactionCodeLogic(string Code, string Description)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            TransactionCodeViewModel newTransactionCode = new TransactionCodeViewModel
            {
                Code = Code,
                Description = Description
            };

            var validationResponse = new TransactionCodeValidation().Validate(newTransactionCode);
            if (validationResponse.IsValid)
            {
                newTransactionCode.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;
                var transactionCodeMap = _mapper.Map<TransactionCode>(newTransactionCode);
                await _micrDataAccess.CreateTransactionCodeAsync(transactionCodeMap);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Transaction Code added successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get TransactionCode Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetTransactionCodeList> GetTransactionCodeByIdLogic(long id)
        {
            return await _micrDataAccess.GetTransactionCodeByIdAsync(id);
        }

        /// <summary>
        /// Update TransactionCode Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="Code"></param>
        /// <param name="Description"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateTransactionCodeLogic(long id, string Code, string Description)
        {
            TransactionCodeViewModel updateTransactionCode = new TransactionCodeViewModel
            {
                Code = Code,
                Description = Description
            };

            var validationResponse = new TransactionCodeValidation().Validate(updateTransactionCode);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateTransactionCodeAsync(id, Code, Description);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Transaction Code updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Delete TransactionCode Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteTransactionCodeLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteTransactionCodeAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Transaction Code deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    return new ResponseMessage
                    {
                        Success = false,
                        Messages = "Cannot delete this Transaction Code because it is being used by other records."
                    };
                }

                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting Transaction Code: " + ex.Message
                };
            }
        }

        /// <summary>
        /// Update Currency Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="CurrencyCode"></param>
        /// <param name="CurrencyName"></param>
        /// <param name="Symbol"></param>
        /// <param name="IsActive"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateAccountTypeLogic(long id, string Code, string Name, long IsActive)
        {
            AccountTypeViewModel updateAccountType = new AccountTypeViewModel
            {
                AccountTypeCode = Code,
                AccountTypeName = Name,
                IsActive = IsActive
            };

            var validationResponse = new AccountTypeValidation().Validate(updateAccountType);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateAccountTypeAsync(id, Code, Name, IsActive);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "AccountType updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Create AccountType Record
        /// </summary>
        /// <param name="Code"></param>
        /// <param name="Name"></param>
        /// <param name="IsActive"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateAccountTypeLogic(string Code, string Name, long IsActive)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            AccountTypeViewModel newAccountType = new AccountTypeViewModel
            {
                AccountTypeCode = Code,
                AccountTypeName = Name,
                IsActive = IsActive
            };

            var validationResponse = new AccountTypeValidation().Validate(newAccountType);
            if (validationResponse.IsValid)
            {
                newAccountType.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;
                                                    //TODO:Mapping to _mapper
                                                    // Create object directly (bypass AutoMapper)
                var mappedAccountType = _mapper.Map<AccountType>(newAccountType);
                await _micrDataAccess.CreateAccountTypeAsync(mappedAccountType);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "AccountType added successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Delete AccountType Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteAccountTypeLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteAccountTypeAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Account Type deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    return new ResponseMessage
                    {
                        Success = false,
                        Messages = "Cannot delete this Account Type because it is being used by other records."
                    };
                }

                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting Account Type: " + ex.Message
                };
            }
        }

        // ================================================================
        // BookType Methods
        // ================================================================

        /// <summary>
        /// Get BookType Records Data List
        /// </summary>
        /// <returns></returns>
        public Task<List<GetBookTypeList>> GetBookTypeRecordsDataLogic()
        {
            return _micrDataAccess.GetBookTypeRecordsDataAsync();
        }

        /// <summary>
        /// Create BookType Record
        /// </summary>
        /// <param name="BookTypeCode"></param>
        /// <param name="BookTypeName"></param>
        /// <param name="AccountTypeID"></param>
        /// <param name="TransactionCodeID"></param>
        /// <param name="NumberOfLeafletID"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateBookTypeLogic(string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            BookTypeViewModel newBookType = new BookTypeViewModel
            {
                BookTypeCode = BookTypeCode,
                BookTypeName = BookTypeName,
                AccountTypeID = AccountTypeID,
                TransactionCodeID = TransactionCodeID,
                NumberOfLeafletID = NumberOfLeafletID
            };

            var validationResponse = new BookTypeValidation().Validate(newBookType);
            if (validationResponse.IsValid)
            {
                newBookType.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                //  AutoMapper implementation
                var mappedBookType = _mapper.Map<BookType>(newBookType);
                await _micrDataAccess.CreateBookTypeAsync(mappedBookType);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Book Type added successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Get BookType Record By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GetBookTypeList> GetBookTypeByIdLogic(long id)
        {
            return await _micrDataAccess.GetBookTypeByIdAsync(id);
        }

        /// <summary>
        /// Update BookType Record
        /// </summary>
        /// <param name="id"></param>
        /// <param name="BookTypeCode"></param>
        /// <param name="BookTypeName"></param>
        /// <param name="AccountTypeID"></param>
        /// <param name="TransactionCodeID"></param>
        /// <param name="NumberOfLeafletID"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateBookTypeLogic(long id, string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID)
        {
            BookTypeViewModel updateBookType = new BookTypeViewModel
            {
                BookTypeCode = BookTypeCode,
                BookTypeName = BookTypeName,
                AccountTypeID = AccountTypeID,
                TransactionCodeID = TransactionCodeID,
                NumberOfLeafletID = NumberOfLeafletID
            };

            var validationResponse = new BookTypeValidation().Validate(updateBookType);
            if (validationResponse.IsValid)
            {
                await _micrDataAccess.UpdateBookTypeAsync(id, BookTypeCode, BookTypeName, AccountTypeID, TransactionCodeID, NumberOfLeafletID);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Book Type updated successfully!"
                };
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }

        /// <summary>
        /// Delete BookType Record
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> DeleteBookTypeLogic(long id)
        {
            try
            {
                await _micrDataAccess.DeleteBookTypeAsync(id);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "Book Type deleted successfully!"
                };
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    return new ResponseMessage
                    {
                        Success = false,
                        Messages = "Cannot delete this Book Type because it is being used by other records."
                    };
                }

                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error deleting Book Type: " + ex.Message
                };
            }
        }

        /// <summary>
        /// Get BookType Dropdown Data
        /// </summary>
        /// <returns></returns>
        public Task<BookTypeDTO> GetBookTypeDropdown()
        {
            return _micrDataAccess.GetBookTypeDropdownAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<UserProfileDTO> GetUserProfileDropDownDataLogic()
        {
            return _micrDataAccess.GetUserProfileDropDownDataAsync();
        }

        public Task<List<BankBranch>> GetBranchesByBankId(long bankId)
        {
            return _micrDataAccess.GetBranchesByBankIdAsync(bankId);

        }

        public Task<List<GetUserProfileList>> GetUserProfileListDataLogic()
        {
            return _micrDataAccess.GetUserProfileListDataAsync();
        }

		public async Task<ResponseMessage> CreateUserProfileLogic(long BankID, long BankBranchID, string FullName, string? Username, string EmailAddress, string Password, long ApprovedStatusID, List<string> UserRoles)
        {


			var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

			// Implement the logic to create a new UserProfile entity
			UserProfile newUserProfile = new UserProfile
			{
                BankID=BankID,
                BankBranchID=BankBranchID,
				FullName = FullName,
				Username = Username,
                EmailAddress=EmailAddress,
                ApprovedStatusID=ApprovedStatusID,
                UserRoles=UserRoles,
                Password=Password
                
			};

			var validationResponse = new UserProfileValidation().Validate(newUserProfile);
			if (validationResponse.IsValid)
			{
				newUserProfile.ActionUserID = 1; //UserSignIn!.MyProfile.Id;

				var mappedUserProfile = _mapper.Map<UserProfile>(newUserProfile);
				await _micrDataAccess.CreateUserProfileAsync(mappedUserProfile);
				return new ResponseMessage();
			}
			else
			{
				StringBuilder sb = new StringBuilder();

				foreach (var error in validationResponse.Errors)
				{
					sb.AppendLine(error.ErrorMessage);
				}
				return new ResponseMessage
				{
					Messages = sb.ToString(),
					Success = false,
					ExtraInfo = "Validation Error"
				};
			}
			
        }

        // ================================================================
        // User Transfer Methods
        // ================================================================

        /// <summary>
        /// Get All Users for Dropdown
        /// </summary>
        /// <returns></returns>
        public Task<List<DropDownItem>> GetUsersDropdownLogic()
        {
            return _micrDataAccess.GetUsersDropdownAsync();
        }

        /// <summary>
        /// Get User Transfer Details by ID
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Task<UserTransferDetails> GetUserTransferDetailsLogic(long userId)
        {
            return _micrDataAccess.GetUserTransferDetailsAsync(userId);
        }

        /// <summary>
        /// Get All Banks for Dropdown
        /// </summary>
        /// <returns></returns>
        public Task<List<DropDownItem>> GetBanksDropdownLogic()
        {
            return _micrDataAccess.GetBanksDropdownAsync();
        }

		/// <summary>
		/// Get Branches Excluding a Specific Bank
		/// </summary>
		/// <param name="excludeBankId"></param>
		/// <returns></returns>
		public Task<List<BankBranch>> GetBranchesExcludeCurrentLogic(long bankId, string userId)
		{
			// Calling the Data Access method with both parameters
			return _micrDataAccess.GetBranchesExcludeCurrentAsync(bankId, userId);
		}

		/// <summary>
		/// Get Branches by Specific Bank
		/// </summary>
		/// <param name="bankId"></param>
		/// <returns></returns>
		public Task<List<DropDownItem>> GetBranchesByBankLogic(long bankId)
        {
            return _micrDataAccess.GetBranchesByBankAsync(bankId);
        }

        /// <summary>
        /// Update User Transfer (Move user to new branch)
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newBankBranchId"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> UpdateUserTransferLogic(long userId, long newBankBranchId)
        {
            try
            {
                await _micrDataAccess.UpdateUserTransferAsync(userId, newBankBranchId);

                return new ResponseMessage
                {
                    Success = true,
                    Messages = "User transferred successfully!"
                };
            }
            catch (Exception ex)
            {
                return new ResponseMessage
                {
                    Success = false,
                    Messages = "Error transferring user: " + ex.Message
                };
            }
        }

		public Task<CustomerRequestsDTO> GetCustRequestsDropDownDataLogic()
		{
			//var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");
			var getUserBankID = 1; //UserSignIn!.MyProfile.BankId;
			return _micrDataAccess.GetCustRequestsDropDownDataAsync(getUserBankID);
		}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="branchId"></param>
        /// <returns></returns>
        public Task<List<CompanyCodeResult>> GetSelectedBankBranchCompanyCode(long branchId)
        {
            return _micrDataAccess.GetSelectedBankBranchCompanyCodeAsync(branchId);
		}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public async Task<AccountDetails> GetAccountDetails(string companyCode, string accountNumber)
        {
            var getAccountDetails = await _t24restClient.GetAccountDetails_API(companyCode, accountNumber);

            return getAccountDetails;
		}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<List<GetCustomerRequestList>> GetCustomerRequestRecordsDataLogic()
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");
            var getUserBankID = 1; //UserSignIn!.MyProfile.BankId;
            var getUserBankBranchID = 1; //UserSignIn!.MyProfile.BankBranchId;

            return _micrDataAccess.GetCustomerRequestRecordsDataAsync(getUserBankID, getUserBankBranchID);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseMessage> CreateCustomerRequestLogic(CustomerRequestViewModel model)
        {
            var UserSignIn = _httpContextAccessor.HttpContext.Session.GetObject<LoginUserDetails>("UserProfile");

            model.BankID = 1; //UserSignIn!.MyProfile.BankId;                      
            model.RequestingBankBranchID = 1; //UserSignIn!.MyProfile.BankBranchId;
            model.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;
            model.CreatedDate = DateTime.UtcNow;

            var validationResponse = new CustomerRequestValidation().Validate(model);
            if (validationResponse.IsValid)
            {
                //newStatus.CreatedByUserID = 1; //UserSignIn!.MyProfile.Id;

                //var mappedStatus = _mapper.Map<Status>(newStatus);
                await _micrDataAccess.CreateCustomerRequestAsync(model);

                return new ResponseMessage();
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                foreach (var error in validationResponse.Errors)
                {
                    sb.AppendLine(error.ErrorMessage);
                }
                return new ResponseMessage
                {
                    Messages = sb.ToString(),
                    Success = false,
                    ExtraInfo = "Validation Error"
                };
            }
        }
	}
}
