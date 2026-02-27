using Domain;
using FluentValidation;

namespace BusinessLogic.Validation
{
    public class AccountTypeValidation : AbstractValidator<AccountTypeViewModel>
    {
        public AccountTypeValidation()
        {
            // 1. Validation for AccountTypeCode (Matches NVARCHAR(10))
            RuleFor(accountType => accountType.AccountTypeCode)
                .NotEmpty().WithMessage("Account type code is required.")
                .MaximumLength(10).WithMessage("Code cannot exceed 10 characters.");

            // 2. Validation for AccountTypeName (Matches NVARCHAR(100))
            RuleFor(accountType => accountType.AccountTypeName)
                .NotEmpty().WithMessage("Account type name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            // 3. Validation rule for IsActive
            // We use NotNull because it's a boolean (False is a valid value, but Null is not)
            RuleFor(accountType => accountType.IsActive)
                .NotNull().WithMessage("Status must be specified.");
        }
    }
}