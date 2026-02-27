using Domain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLogic
{
    // Class for accessing security-related data
    public class SecurityDataAccess
    {
        private GenericDataAccess gda;

        // Constructor
        public SecurityDataAccess(string dbConnectionString) 
        {
            gda = new GenericDataAccess(dbConnectionString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<LoginUserDetails> LoginAsync(string userName, string password)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@pUserName", userName },
                { "@pPassword", password }
            };
            var retval = await gda.ExecuteSprocQueryAsync<LoginUserDetails, UserDetails, LoginResource, UserRole>(
                     "uspLogin", parameters, (result1, result2, result3) => new LoginUserDetails() { MyProfile = result1.SingleOrDefault()!, AssignedResources = result2, RoleCode = result3.SingleOrDefault()! }
                );
            return retval;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userPass"></param>
        /// <returns></returns>
        public Task UpdateUserPassChangeAsync(UserPasswordChange userPass)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@pActionUserID", userPass.ActionUserID },
                { "@pUSER_ID", userPass.Id },
                { "@pOLD_PASSWORD", userPass.OldPassword },
                { "@pPASSWORD", userPass.Password },
                { "@pIS_RESET", userPass.IsReset! }
            };

            return gda.ExecuteSprocNonQueryAsync("uspChangePassword", parameters);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public async Task<(bool IsSuccess, string Message)> CheckPasswordHistoryAsync(long userId, string newPassword)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@UserId ", userId },
                { "@NewPassword ", newPassword }
            };

            var result = await gda.ExecuteSprocQueryWithMessageAsync("sp_CheckPasswordHistory", parameters);

            return (result.Success, result.Message);

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task<UserSessionDTO> GetUserSessionDropDown()
        {
            return gda.ExecuteSprocQueryAsync<UserSessionDTO, UserProfile>("dto_UserSession", (result1) => {

                return new UserSessionDTO
                {
                    Users = result1
                };
            });
        }
    }
}
