using Domain;

namespace BusinessLogic
{
	public interface IMicrLogic
	{
		Task<ResponseMessage> CreateStatusLogic(string Name, string Description);
		Task<List<GetStatusList>> GetStatusRecordsDataLogic();

		Task<GetStatusList> GetStatusByIdLogic(long id);

		Task<ResponseMessage> UpdateStatusLogic(long id, string Name, string Description);
		Task<ResponseMessage> DeleteStatusLogic(long id);

		// Region list accessor
		Task<List<GetRegionList>> GetRegionRecordsDataLogic();
		Task<ResponseMessage> CreateRegionLogic(string Name, string Description);
		Task<GetRegionList> GetRegionByIdLogic(long id);
		Task<ResponseMessage> UpdateRegionLogic(long id, string Name, string Description);

		Task<ResponseMessage> DeleteRegionLogic(long id);

		// NumberOfLeaflet methods
		Task<List<GetNumberOfLeafletList>> GetNumberOfLeafletRecordsDataLogic();
		Task<ResponseMessage> CreateNumberOfLeafletLogic(string Name, string Description);
		Task<GetNumberOfLeafletList> GetNumberOfLeafletByIdLogic(long id);
		Task<ResponseMessage> UpdateNumberOfLeafletLogic(long id, string Name, string Description);
		Task<ResponseMessage> DeleteNumberOfLeafletLogic(long id);

        // Currency methods
        Task<List<GetCurrencyList>> GetCurrencyRecordsDataLogic();
        Task<ResponseMessage> CreateCurrencyLogic(string CurrencyCode, string CurrencyName, string Symbol, long IsActive);
        Task<GetCurrencyList> GetCurrencyByIdLogic(long id);
        Task<ResponseMessage> UpdateCurrencyLogic(long id, string CurrencyCode, string CurrencyName, string Symbol, long IsActive);
        Task<ResponseMessage> DeleteCurrencyLogic(long id);

        // TransactionCode methods
        Task<List<GetTransactionCodeList>> GetTransactionCodeRecordsDataLogic();
        Task<ResponseMessage> CreateTransactionCodeLogic(string Code, string Description);
        Task<GetTransactionCodeList> GetTransactionCodeByIdLogic(long id);
        Task<ResponseMessage> UpdateTransactionCodeLogic(long id, string Code, string Description);
        Task<ResponseMessage> DeleteTransactionCodeLogic(long id);
    
		//// Currency methods
		//Task<List<GetCurrencyList>> GetCurrencyRecordsDataLogic();		
		//Task<GetCurrencyList> GetCurrencyByIdLogic(long id);
		//Task<ResponseMessage> DeleteCurrencyLogic(long id);


		//AccountType methods
		Task<List<GetAccountTypeList>> GetAccountTypeDataLogic();
		Task<GetAccountTypeList> GetAccountTypeByIdLogic(long id);

		Task<ResponseMessage> CreateAccountTypeLogic(string Code, string Name, long IsActive);
		Task<ResponseMessage> UpdateAccountTypeLogic(long id, string Code, string Name, long IsActive);
		Task<ResponseMessage> DeleteAccountTypeLogic(long id);

		Task<AccountTypeDTO> GetAccountTypeDropdown();
		Task<CurrencyDTO> GetCurrencyDropdown();

        // BookType methods
        Task<List<GetBookTypeList>> GetBookTypeRecordsDataLogic();
        Task<ResponseMessage> CreateBookTypeLogic(string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID);
        Task<GetBookTypeList> GetBookTypeByIdLogic(long id);
        Task<ResponseMessage> UpdateBookTypeLogic(long id, string BookTypeCode, string BookTypeName, long AccountTypeID, long? TransactionCodeID, long NumberOfLeafletID);
        Task<ResponseMessage> DeleteBookTypeLogic(long id);
        Task<BookTypeDTO> GetBookTypeDropdown();

		//UserProfile methods
        Task<UserProfileDTO> GetUserProfileDropDownDataLogic();
        Task<List<BankBranch>> GetBranchesByBankId(long bankId);
        Task<List<GetUserProfileList>> GetUserProfileListDataLogic();
		Task<ResponseMessage> CreateUserProfileLogic(long BankID, long BankBranchID, string FullName, string? Username,string EmailAddress, string Password, long ApprovedStatusID,List<string> UserRoles);


	

        // ================================================================
        // User Transfer Methods
        // ================================================================
        Task<List<DropDownItem>> GetUsersDropdownLogic();
        Task<UserTransferDetails> GetUserTransferDetailsLogic(long userId);
        Task<List<DropDownItem>> GetBanksDropdownLogic();
		//Task<List<DropDownItem>> GetBranchesExcludeBankLogic(long excludeBankId);
		Task<List<BankBranch>> GetBranchesExcludeCurrentLogic(long bankId, string userId);
		Task<List<DropDownItem>> GetBranchesByBankLogic(long bankId);
        Task<ResponseMessage> UpdateUserTransferLogic(long userId, long newBankBranchId);
        Task<CustomerRequestsDTO> GetCustRequestsDropDownDataLogic();
        Task<List<CompanyCodeResult>> GetSelectedBankBranchCompanyCode(long branchId);
        Task<AccountDetails> GetAccountDetails(string companyCode, string accountNumber);
        Task<ResponseMessage> CreateCustomerRequestLogic(CustomerRequestViewModel model);
        Task<List<GetCustomerRequestList>> GetCustomerRequestRecordsDataLogic();
    }
}