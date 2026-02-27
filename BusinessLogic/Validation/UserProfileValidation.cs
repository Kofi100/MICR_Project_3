using Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Validation
{
	public class UserProfileValidation : AbstractValidator<UserProfile>
	{
		public UserProfileValidation()
		{
			RuleFor(user => user.FullName)
				.NotEmpty().WithMessage("Full Name is required.")
				.MaximumLength(150).WithMessage("Full Name cannot exceed 150 characters.");

			RuleFor(user => user.EmailAddress)
				.NotEmpty().WithMessage("Email address is required.")
				.EmailAddress().WithMessage("A valid email address is required.")
				.MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

			RuleFor(user => user.Username)
				.NotEmpty().WithMessage("Username is required.")
				.MinimumLength(3).WithMessage("Username must be at least 3 characters.");

			RuleFor(user => user.BankID)
				.GreaterThan(0).WithMessage("Please select a valid Bank.");

			RuleFor(user => user.BankBranchID)
				.GreaterThan(0).WithMessage("Please select a valid Branch.");

			RuleFor(user => user.UserRoles)
				.NotEmpty().WithMessage("At least one user role must be assigned.")
				.Must(roles => roles != null && roles.Count > 0).WithMessage("User roles list cannot be empty.");
		}
	}
}
