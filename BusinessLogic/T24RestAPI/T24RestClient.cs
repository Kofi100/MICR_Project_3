using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Domain;
using Microsoft.Extensions.Options;
using RestSharp;

namespace BusinessLogic
{
    public class T24RestClient
    {
        private AppSettings _appSettings;

		public T24RestClient(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
		}

		public string CreateCredentials(string username, string password)
			=> $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"))}";
	

		/// <summary>
		/// 
		/// </summary>
		/// <param name="companyCode"></param>
		/// <param name="accountNumber"></param>
		/// <returns></returns>
		public async Task<AccountDetails> GetAccountDetails_API(string companyCode, string accountNumber)
		{
			//Call the Web API /account/{accountId}/details
			var url = _appSettings["T24_BASE_API_URL"];
			var username = _appSettings["T24_USER"];
			var password = _appSettings["T24_PASSWORD"];
			var credentials = CreateCredentials(username, password);
			var accountEnquiryResource = _appSettings["T24_ACCOUNT_ENQUIRY_RESOURCE"].Replace("{accountId}", accountNumber);
			var restclient = new RestClient(url);
			var request = new RestRequest(accountEnquiryResource, Method.Get);
			request.AddHeader("Authorization", credentials);
			request.AddHeader("companyId", companyCode);
			request.AddHeader("Accept", @"application/json");

			var temp = await restclient.ExecuteAsync<JsonNode>(request);
			var response = temp?.Data;

			var status = response?["header"]?["status"];

			if (status != null && status.ToString().Equals("success"))
			{
				var body = response?["body"]?[0];
				if (body != null)
				{
					var customerAccount = new string[] { "Current", "Savings" };

					return new AccountDetails
					{
						AccountNumber = accountNumber,
						Category = customerAccount.Contains(body?["accountType"]?.ToString() ?? string.Empty) ? "1000" : "",
						CustomerName = body?["shortName"]?.ToString() ?? string.Empty,
						ErrorCodes = "success",
						IsActive = string.Equals(body?["accountStatus"]?.ToString(), "active", StringComparison.OrdinalIgnoreCase) ? "Yes" : "No",
						WorkingBalance = body?["balance"]?.ToString() ?? string.Empty
					};

				}
			}
			else if (status != null && status.ToString().Equals("failed"))
			{
				return new AccountDetails()
				{
					AccountNumber = accountNumber,
					ErrorCodes = response?["error"]?["code"]?.ToString() ?? string.Empty,
					Message = response?["error"]?["message"]?.ToString() ?? string.Empty
				};
			}

			return new AccountDetails()
			{
				AccountNumber = accountNumber,
				ErrorCodes = "NO_RESPONSE",
				Message = "Could retrieve accout details"
			};

		}
	}
}
