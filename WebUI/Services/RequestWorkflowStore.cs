using WebUI.Models;

namespace WebUI.Services
{
	public static class RequestWorkflowStore
	{
		private static readonly object LockObject = new();
		private static readonly List<RequestWorkflowItem> Items = new();
		private static int _nextId = 1;

		static RequestWorkflowStore()
		{
			Seed();
		}

		public static IReadOnlyList<RequestWorkflowItem> GetAll()
		{
			lock (LockObject)
			{
				return Items.Select(item => item).ToList();
			}
		}

		public static RequestWorkflowItem? GetById(int id)
		{
			lock (LockObject)
			{
				return Items.FirstOrDefault(item => item.Id == id);
			}
		}

		public static RequestWorkflowItem Add(RequestWorkflowItem item)
		{
			lock (LockObject)
			{
				item.Id = _nextId++;
				Items.Add(item);
				return item;
			}
		}

		public static bool Update(RequestWorkflowItem item)
		{
			lock (LockObject)
			{
				var index = Items.FindIndex(existing => existing.Id == item.Id);
				if (index < 0)
				{
					return false;
				}

				Items[index] = item;
				return true;
			}
		}

		public static bool Remove(int id)
		{
			lock (LockObject)
			{
				var item = Items.FirstOrDefault(existing => existing.Id == id);
				if (item == null)
				{
					return false;
				}

				return Items.Remove(item);
			}
		}

		private static void Seed()
		{
			Items.Clear();
			_nextId = 1;

			Items.AddRange(new[]
			{
				new RequestWorkflowItem
				{
					Id = _nextId++,
					AccountNumber = "1001234567",
					AccountName = "John Doe",
					AccountBranchName = "Main Branch Office",
					BookType = "Savings Book",
					NumberOfCopies = 2,
					Quantity = 5,
					Status = "Pending",
					CurrentRole = "Supervisor",
					BankName = "RCB Bank Alpha",
					AccountType = "Savings",
					TransactionCode = "TRX-001",
					Branch = "Main Branch Office",
					RequestingBranch = "Main Branch Office"
				},
				new RequestWorkflowItem
				{
					Id = _nextId++,
					AccountNumber = "1001234568",
					AccountName = "Jane Smith",
					AccountBranchName = "North Branch",
					BookType = "Current Book",
					NumberOfCopies = 1,
					Quantity = 3,
					Status = "Approved",
					CurrentRole = "Validator",
					BankName = "RCB Bank Beta",
					AccountType = "Current",
					TransactionCode = "TRX-002",
					Branch = "North Branch",
					RequestingBranch = "North Branch"
				},
				new RequestWorkflowItem
				{
					Id = _nextId++,
					AccountNumber = "1001234569",
					AccountName = "Bob Johnson",
					AccountBranchName = "South Branch",
					BookType = "Corporate Book",
					NumberOfCopies = 3,
					Quantity = 4,
					Status = "Declined",
					CurrentRole = "Normal User",
					BankName = "RCB Bank Gamma",
					AccountType = "Corporate",
					TransactionCode = "TRX-003",
					Branch = "South Branch",
					RequestingBranch = "South Branch"
				}
			});
		}
	}
}
