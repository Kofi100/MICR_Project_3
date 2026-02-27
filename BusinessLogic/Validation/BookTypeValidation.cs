using Domain;
using FluentValidation;

namespace BusinessLogic.Validation
{
    public class BookTypeValidation : AbstractValidator<BookTypeViewModel>
    {
        public BookTypeValidation()
        {
            RuleFor(bt => bt.BookTypeCode)
                .NotEmpty().WithMessage("Book type code is required.")
                .MaximumLength(10)
                .WithMessage("Book type code cannot exceed 10 characters.");

            RuleFor(bt => bt.BookTypeName)
                .NotEmpty().WithMessage("Book type name is required.")
                .MaximumLength(100)
                .WithMessage("Book type name cannot exceed 100 characters.");

            RuleFor(bt => bt.AccountTypeID)
                .NotEmpty().WithMessage("Account type is required.")
                .GreaterThan(0).WithMessage("Please select a valid account type.");

            RuleFor(bt => bt.NumberOfLeafletID)
                .NotEmpty().WithMessage("Number of leaflet is required.")
                .GreaterThan(0).WithMessage("Please select a valid number of leaflet.");
        }
    }
}