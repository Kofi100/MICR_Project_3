using Domain;
using FluentValidation;

namespace BusinessLogic.Validation
{
    public class TransactionCodeValidation : AbstractValidator<TransactionCodeViewModel>
    {
        public TransactionCodeValidation()
        {
            RuleFor(tc => tc.Code)
                .NotEmpty().WithMessage("Transaction code is required.")
                .MaximumLength(10)
                .WithMessage("Transaction code cannot exceed 10 characters.");

            RuleFor(tc => tc.Description)
                .MaximumLength(50)
                .WithMessage("Description cannot exceed 50 characters.");
        }
    }
}