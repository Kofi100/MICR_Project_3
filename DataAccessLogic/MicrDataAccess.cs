using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLogic
{
	// Class for accessing MICR data
	public class MicrDataAccess
	{

		private GenericDataAccess gda;

		// Constructor
		public MicrDataAccess(string dbConnectionString)
		{
			gda = new GenericDataAccess(dbConnectionString);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="mappedStatus"></param>
		/// <returns></returns>
		public Task CreateStatusAsync(Status mappedStatus)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@StatusName", mappedStatus.Name },
				{ "@Description", mappedStatus.Description },
				{ "@CreatedByUserID", mappedStatus.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_Status", parameters);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Task<List<GetStatusList>> GetStatusRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetStatusList>("sp_List_Status");
		}

		/// <summary>
		/// Get Status Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetStatusList> GetStatusByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@StatusId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetStatusList>("sp_Get_Status_ById", parameters);
		}

		/// <summary>
		/// Update Status Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="name"></param>
		/// <param name="description"></param>
		/// <returns></returns>
		public Task UpdateStatusAsync(long id, string name, string description)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@StatusId", id },
				{ "@StatusName", name },
				{ "@Description", description }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_Status", parameters);
		}

		public Task<List<GetRegionList>> GetRegionRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetRegionList>("sp_List_Region");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="mappedRegion"></param>
		/// <returns></returns>
		public Task CreateRegionAsync(Region mappedRegion)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@RegionName", mappedRegion.Name },
				{ "@Description", mappedRegion.Description },
				{ "@CreatedByUserID", mappedRegion.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_Region", parameters);
		}

		/// <summary>
		/// Get Region Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetRegionList> GetRegionByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@RegionId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetRegionList>("sp_Get_Region_ById", parameters);
		}

		/// <summary>
		/// Update Region Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="name"></param>
		/// <param name="description"></param>
		/// <returns></returns>
		public Task UpdateRegionAsync(long id, string name, string description)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@RegionId", id },
				{ "@RegionName", name },
				{ "@Description", description }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_Region", parameters);
		}

		/// <summary>
		/// Delete Region Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteRegionAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@RegionID", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_Region", parameters);
		}

		/// <summary>
		/// Delete Status Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteStatusAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@StatusId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_Status", parameters);
		}

		// ================================================================
		// NumberOfLeaflet Methods
		// ================================================================

		/// <summary>
		/// Get NumberOfLeaflet Records Data List
		/// </summary>
		/// <returns></returns>
		public Task<List<GetNumberOfLeafletList>> GetNumberOfLeafletRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetNumberOfLeafletList>("sp_List_NumberOfLeaflet");
		}

		/// <summary>
		/// Create NumberOfLeaflet Record
		/// </summary>
		/// <param name="mappedLeaflet"></param>
		/// <returns></returns>
		public Task CreateNumberOfLeafletAsync(NumberOfLeaflet mappedLeaflet)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@NumberOfLeaflet", mappedLeaflet.Name },
				{ "@Description", mappedLeaflet.Description },
				{ "@CreatedByUserID", mappedLeaflet.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_NumberOfLeaflet", parameters);
		}

		/// <summary>
		/// Get NumberOfLeaflet Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetNumberOfLeafletList> GetNumberOfLeafletByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@NumberOfLeafletId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetNumberOfLeafletList>("sp_Get_NumberOfLeaflet_ById", parameters);
		}

		/// <summary>
		/// Update NumberOfLeaflet Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="name"></param>
		/// <param name="description"></param>
		/// <returns></returns>
		public Task UpdateNumberOfLeafletAsync(long id, string name, string description)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@NumberOfLeafletId", id },
				{ "@NumberOfLeaflet", name },
				{ "@Description", description }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_NumberOfLeaflet", parameters);
		}

		/// <summary>
		/// Delete NumberOfLeaflet Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteNumberOfLeafletAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@NumberOfLeafletId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_NumberOfLeaflet", parameters);
		}

		/// ADD CURRENCY METHODS

		/// <summary>
		/// Get Currency Records Data List
		/// </summary>
		/// <returns></returns>
		public Task<List<GetCurrencyList>> GetCurrencyRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetCurrencyList>("sp_List_Currency");
		}

		/// <summary>
		/// Create Currency Record
		/// </summary>
		/// <param name="mappedCurrency"></param>
		/// <returns></returns>
		public Task CreateCurrencyAsync(Currency mappedCurrency)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@CurrencyCode", mappedCurrency.CurrencyCode },
				{ "@CurrencyName", mappedCurrency.CurrencyName },
				{ "@Symbol", mappedCurrency.Symbol ?? (object)DBNull.Value },
				{ "@IsActive", mappedCurrency.IsActive },
				{ "@CreatedByUserID", mappedCurrency.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_Currency", parameters);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Task<CurrencyDTO> GetCurrencyDropdownAsync()
		{
			return gda.ExecuteSprocQueryAsync<CurrencyDTO, StatusDropDownItem>("dto_Get_CurrencyDropDowns", (result1) =>
			{
				return new CurrencyDTO
				{
					Currencies = result1
				};
			});
		}

		/// <summary>
		/// Grab AccountType Dropdown Data from Status Table
		/// </summary>
		/// <returns></returns>
		public Task<AccountTypeDTO> GetAccountTypeDropdownAsync()
		{
			return gda.ExecuteSprocQueryAsync<AccountTypeDTO, StatusDropDownItem>("dto_Get_AccountTypeDropDowns", (result1) =>
			{
				return new AccountTypeDTO
				{
					AccountTypes = result1
				};
			});
		}

		/// <summary>
		/// Get Currency Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetCurrencyList> GetCurrencyByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@CurrencyId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetCurrencyList>("sp_Get_Currency_ById", parameters);
		}

		/// <summary>
		/// Update Currency Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="currencyCode"></param>
		/// <param name="currencyName"></param>
		/// <param name="symbol"></param>
		/// <param name="isActive"></param>
		/// <returns></returns>
		public Task UpdateCurrencyAsync(long id, string currencyCode, string currencyName, string symbol, long isActive)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@CurrencyId", id },
				{ "@CurrencyCode", currencyCode },
				{ "@CurrencyName", currencyName },
				{ "@Symbol", symbol ?? (object)DBNull.Value },
				{ "@IsActive", isActive }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_Currency", parameters);
		}

		/// <summary>
		/// Delete Currency Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteCurrencyAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@CurrencyId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_Currency", parameters);
		}

		// ================================================================
		// TransactionCode Methods
		// ================================================================

		/// <summary>
		/// Get TransactionCode Records Data List
		/// </summary>
		/// <returns></returns>
		public Task<List<GetTransactionCodeList>> GetTransactionCodeRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetTransactionCodeList>("sp_List_TransactionCode");
		}

		/// <summary>
		/// Create TransactionCode Record
		/// </summary>
		/// <param name="mappedTransactionCode"></param>
		/// <returns></returns>
		public Task CreateTransactionCodeAsync(TransactionCode mappedTransactionCode)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@Code", mappedTransactionCode.Code },
				{ "@Description", mappedTransactionCode.Description ?? (object)DBNull.Value },
				{ "@CreatedByUserID", mappedTransactionCode.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_TransactionCode", parameters);
		}

		public Task<List<GetAccountTypeList>> GetAccountTypeRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetAccountTypeList>("sp_List_AccountType");
		}

		/// <summary>
		/// Get NumberOfLeaflet Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetAccountTypeList> GetAccountTypeByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@AccountTypeId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetAccountTypeList>("sp_Get_AccountType_ById", parameters);
		}



		/// <summary>
		/// Get TransactionCode Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetTransactionCodeList> GetTransactionCodeByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@TransactionCodeId", id }
			};

			return gda.ExecuteSprocQuerySingleAsync<GetTransactionCodeList>("sp_Get_TransactionCode_ById", parameters);
		}

		/// <summary>
		/// Update TransactionCode Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="code"></param>
		/// <param name="description"></param>
		/// <returns></returns>
		public Task UpdateTransactionCodeAsync(long id, string code, string description)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@TransactionCodeId", id },
				{ "@Code", code },
				{ "@Description", description ?? (object)DBNull.Value }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_TransactionCode", parameters);
		}

		/// <summary>
		/// Delete TransactionCode Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteTransactionCodeAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@TransactionCodeId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_TransactionCode", parameters);
		}


		/// <summary>
		/// Create AccountType Record
		/// </summary>
		/// <param name="mappedAccountType"></param>
		/// <returns></returns>
		public Task CreateAccountTypeAsync(AccountType mappedAccountType)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@AccountTypeCode", mappedAccountType.AccountTypeCode },
				{ "@AccountTypeName", mappedAccountType.AccountTypeName },
				{ "@IsActive", mappedAccountType.IsActive },
				{ "@CreatedByUserID", mappedAccountType.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_AccountType", parameters);
		}

		/// <summary>
		/// Update AccountType Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="accountTypeCode"></param>
		/// <param name="accountTypeName"></param>
		/// <param name="isActive"></param>
		/// <returns></returns>
		public Task UpdateAccountTypeAsync(long id, string accountTypeCode, string accountTypeName, long isActive)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@AccountTypeId", id },
				{ "@AccountTypeCode", accountTypeCode },
				{ "@AccountTypeName", accountTypeName },
				{ "@IsActive", isActive }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_AccountType", parameters);
		}

		/// <summary>
		/// Delete Account Type Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteAccountTypeAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@AccountTypeId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_AccountType", parameters);
		}

		// ================================================================
		// BookType Methods
		// ================================================================

		/// <summary>
		/// Get BookType Records Data List
		/// </summary>
		/// <returns></returns>
		public Task<List<GetBookTypeList>> GetBookTypeRecordsDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetBookTypeList>("sp_List_BookType");
		}

		/// <summary>
		/// Create BookType Record
		/// </summary>
		/// <param name="mappedBookType"></param>
		/// <returns></returns>
		public Task CreateBookTypeAsync(BookType mappedBookType)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BookTypeCode", mappedBookType.BookTypeCode },
				{ "@BookTypeName", mappedBookType.BookTypeName },
				{ "@AccountTypeID", mappedBookType.AccountTypeID },
				{ "@TransactionCodeID", mappedBookType.TransactionCodeID ?? (object)DBNull.Value },
				{ "@NumberOfLeafletID", mappedBookType.NumberOfLeafletID },
				{ "@CreatedByUserID", mappedBookType.CreatedByUserID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Insert_BookType", parameters);
		}

		/// <summary>
		/// Get BookType Record By ID
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task<GetBookTypeList> GetBookTypeByIdAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
	{
		{ "@BookTypeId", id }
	};

			return gda.ExecuteSprocQuerySingleAsync<GetBookTypeList>("sp_Get_BookType_ById", parameters);
		}
		/// <summary>
		/// Update BookType Record
		/// </summary>
		/// <param name="id"></param>
		/// <param name="bookTypeCode"></param>
		/// <param name="bookTypeName"></param>
		/// <param name="accountTypeID"></param>
		/// <param name="transactionCodeID"></param>
		/// <param name="numberOfLeafletID"></param>
		/// <returns></returns>
		public Task UpdateBookTypeAsync(long id, string bookTypeCode, string bookTypeName, long accountTypeID, long? transactionCodeID, long numberOfLeafletID)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BookTypeId", id },
				{ "@BookTypeCode", bookTypeCode },
				{ "@BookTypeName", bookTypeName },
				{ "@AccountTypeID", accountTypeID },
				{ "@TransactionCodeID", transactionCodeID ?? (object)DBNull.Value },
				{ "@NumberOfLeafletID", numberOfLeafletID }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_BookType", parameters);
		}

		/// <summary>
		/// Delete BookType Record
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		public Task DeleteBookTypeAsync(long id)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BookTypeId", id }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Delete_BookType", parameters);
		}

		/// <summary>
		/// Get BookType Dropdown Data (AccountTypes, TransactionCodes, NumberOfLeaflets)
		/// </summary>
		/// <returns></returns>
		public Task<BookTypeDTO> GetBookTypeDropdownAsync()
		{
			return gda.ExecuteSprocQueryAsync<BookTypeDTO, BookTypeDropDownItem, BookTypeDropDownItem, BookTypeDropDownItem>(
				"dto_Get_BookTypeDropDowns",
				(accountTypes, transactionCodes, numberOfLeaflets) =>
				{
					return new BookTypeDTO
					{
						AccountTypes = accountTypes,
						TransactionCodes = transactionCodes,
						NumberOfLeaflets = numberOfLeaflets
					};
				});
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Task<UserProfileDTO> GetUserProfileDropDownDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<UserProfileDTO, DropDownItem, DropDownItem, DropDownItem>(
				"dto_Get_UserProfileDropDowns",
				(banks, bankBranches, roles) =>
				{
					return new UserProfileDTO
					{
						Banks = banks,
						BankBranches = bankBranches,
						Roles = roles
					};
				});
		}
		///<summary>
		///Get Branches of Banks in UserProfile by using a Bank's Id
		///</summary>
		public Task<List<BankBranch>> GetBranchesByBankIdAsync(long bankId)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BankId", bankId }
			};
			return gda.ExecuteSprocQueryAsync<BankBranch>("sp_Get_Branches_ByBankId", parameters);
		}
		/// <summary>
		/// Asynchronously retrieves a list of user profiles from the data source.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation. The task result contains a list of <see
		/// cref="GetUserProfileList"/> objects representing user profiles. The list will be empty if no user profiles are
		/// found.</returns>
		public Task<List<GetUserProfileList>> GetUserProfileListDataAsync()
		{
			return gda.ExecuteSprocQueryAsync<GetUserProfileList>("sp_List_UserProfile");
		}

		/// <summary>
		/// Creates a User Profile
		/// </summary>
		/// <param name="mappedUserProfile"></param>
		/// <returns></returns>
		public Task CreateUserProfileAsync(UserProfile mappedUserProfile)
		{
			var parameters = new Dictionary<string, object>
			{
				// Parameter names must match the stored procedure exactly
				{ "@ActionUser_ID", mappedUserProfile.ActionUserID },

				//// For an insert call set User_ID to NULL; for updates pass the user id
				{ "@User_ID", mappedUserProfile.UserId == "0" ? (object)DBNull.Value : mappedUserProfile.UserId },

				{ "@Bank_ID", mappedUserProfile.BankID == 0 ? (object)DBNull.Value : mappedUserProfile.BankID },
				{ "@BankBranch_ID", mappedUserProfile.BankBranchID == 0 ? (object)DBNull.Value : mappedUserProfile.BankBranchID },

				{ "@Fullname", mappedUserProfile.FullName ?? (object)DBNull.Value },
				{ "@Username", mappedUserProfile.Username ?? (object)DBNull.Value },

				// The stored proc hashes the password itself, so send the plain password (or NULL)
				{  "@Password", mappedUserProfile.Password ?? (object?)null  },

				{ "@EmailAddress", mappedUserProfile.EmailAddress ?? (object)DBNull.Value },

				// Optional: password update interval expected as INT
				{ "@Password_Update_Interval", mappedUserProfile.PasswordUpdateInterval },

				// Stored proc expects a pipe-delimited role list string (e.g. "1|2|3")
				{ "@Roles", mappedUserProfile.UserRoles != null ? string.Join("|", mappedUserProfile.UserRoles) : (object?)null }
			};

			// NOTE: the stored procedure you pasted is named "sp_UserProfile"
			// not "sp_Insert_UserProfile" — call the exact sproc name.
			return gda.ExecuteSprocNonQueryAsync("sp_UserProfile", parameters);
		}

		// ================================================================
		// User Transfer Methods
		// ================================================================

		// ================================================================
		// User Transfer Methods
		// ================================================================

		/// <summary>
		/// Get All Users for Dropdown
		/// </summary>
		/// <returns></returns>
		public Task<List<DropDownItem>> GetUsersDropdownAsync()
		{
			return gda.ExecuteSprocQueryAsync<DropDownItem>("sp_Get_Users_Dropdown");
		}

		/// <summary>
		/// Get User Transfer Details by ID
		/// </summary>
		/// <param name="userId"></param>
		/// <returns></returns>
		public Task<UserTransferDetails> GetUserTransferDetailsAsync(long userId)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@UserId", userId }
			};

			return gda.ExecuteSprocQuerySingleAsync<UserTransferDetails>("sp_Get_UserTransfer_Details", parameters);
		}

		/// <summary>
		/// Get All Banks for Dropdown
		/// </summary>
		/// <returns></returns>
		public Task<List<DropDownItem>> GetBanksDropdownAsync()
		{
			return gda.ExecuteSprocQueryAsync<DropDownItem>("sp_Get_Banks_Dropdown");
		}

		/// <summary>
		/// Get Branches for a Bank, excluding the user's current branch (for Transfers)
		/// </summary>
		/// <param name="bankId">The target bank</param>
		/// <param name="userId">The user whose current branch should be hidden</param>
		public Task<List<BankBranch>> GetBranchesExcludeCurrentAsync(long bankId, string userId)
		{
			// Use the dictionary to map C# variables to SQL parameters
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BankId", bankId },
				{ "@UserId", userId } // Required for the subquery in your new SP
			};

			// Make sure the return type matches your domain model (BankBranch)
			// and calls the correct procedure name
			return gda.ExecuteSprocQueryAsync<BankBranch>("sp_Get_UserTransferBranches_ExcludeCurrentBranch", parameters);
		}

		/// <summary>
		/// Get Branches by Specific Bank
		/// </summary>
		/// <param name="bankId"></param>
		/// <returns></returns>
		public Task<List<DropDownItem>> GetBranchesByBankAsync(long bankId)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@BankId", bankId }
			};

			return gda.ExecuteSprocQueryAsync<DropDownItem>("sp_Get_Branches_ByBank", parameters);
		}

		/// <summary>
		/// Update User Transfer (Move user to new branch)
		/// </summary>
		/// <param name="userId"></param>
		/// <param name="newBankBranchId"></param>
		/// <returns></returns>
		public Task UpdateUserTransferAsync(long userId, long newBankBranchId)
		{
			Dictionary<string, object> parameters = new Dictionary<string, object>
			{
				{ "@UserId", userId },
				{ "@NewBankBranchId", newBankBranchId }
			};

			return gda.ExecuteSprocNonQueryAsync("sp_Update_UserTransfer", parameters);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="getUserBankID"></param>
		/// <returns></returns>
		public Task<CustomerRequestsDTO> GetCustRequestsDropDownDataAsync(long getUserBankID)
		{
			return gda.ExecuteSprocQueryAsync<CustomerRequestsDTO, DropDownItem, DropDownItem>("dto_Get_CustomerRequestDropDowns",
				new Dictionary<string, object>
				{
					{ "@UserBankID", getUserBankID }
				},
				(BankBranches, BookTypes) =>
				{
					return new CustomerRequestsDTO
					{
						BankBranches = BankBranches,
						BookTypes = BookTypes
					};
				}
			);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="branchId"></param>
		/// <returns></returns>
		public Task<List<CompanyCodeResult>> GetSelectedBankBranchCompanyCodeAsync(long branchId)
		{
			var parameters = new Dictionary<string, object>
			{
				{ "@ID", branchId }
			};
			return gda.ExecuteSprocQueryAsync<CompanyCodeResult>("sp_Get_SelectedBankBranch", parameters);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="getUserBankID"></param>
		/// <param name="getUserBankBranchID"></param>
		/// <returns></returns>
        public Task<List<GetCustomerRequestList>> GetCustomerRequestRecordsDataAsync(long getUserBankID, long getUserBankBranchID)
        {
			var parameters = new Dictionary<string, object>
			{
				{ "@BankID", getUserBankID },
				{ "@BankBranchID", getUserBankBranchID }
			};
            return gda.ExecuteSprocQueryAsync<GetCustomerRequestList>("sp_List_CustomerRequests", parameters);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Task CreateCustomerRequestAsync(CustomerRequestViewModel model)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@BankID", model.BankID },
                { "@AccountBankBranchID", model.AccountBankBranchID },
                { "@AccountNumber", model.AccountNumber },
				{ "@T24CustomerName", model.T24CustomerName },
                { "@ModifiedCustomerName_1", model.ModifiedCustomerName_1 },
                { "@ModifiedCustomerName_2", model.ModifiedCustomerName_2 },
                { "@BookTypeID", model.BookTypeID },
                { "@Quantity", model.Quantity },
				{ "@RequestingBankBranchID", model.RequestingBankBranchID },
				{ "@CreatedByUserID", model.CreatedByUserID },
				{ "@CreatedDate", model.CreatedDate },
			};

            return gda.ExecuteSprocNonQueryAsync("sp_Insert_CustomerRequest", parameters);
        }
    }
}