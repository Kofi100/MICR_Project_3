namespace WebUI.Models
{
	public class RequestWorkflowItem
	{
		public int Id { get; set; }
		public string AccountNumber { get; set; } = string.Empty;
		public string AccountName { get; set; } = string.Empty;
		public string AccountBranchName { get; set; } = string.Empty;
		public string BookType { get; set; } = string.Empty;
		public int NumberOfCopies { get; set; }
		public int Quantity { get; set; }
		public string Status { get; set; } = "Pending";
		public string CurrentRole { get; set; } = "Supervisor";
		public string BankName { get; set; } = string.Empty;
		public string AccountType { get; set; } = string.Empty;
		public string TransactionCode { get; set; } = string.Empty;
		public string Branch { get; set; } = string.Empty;
		public string RequestingBranch { get; set; } = string.Empty;
	}
}
