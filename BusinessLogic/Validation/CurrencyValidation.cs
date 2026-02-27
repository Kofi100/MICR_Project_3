using Domain;
using FluentValidation;

namespace BusinessLogic.Validation
{
    public class CurrencyValidation : AbstractValidator<CurrencyViewModel>
    {
        public CurrencyValidation()
        {
            // Validation rules for CurrencyCode
            RuleFor(currency => currency.CurrencyCode)
                .NotEmpty().WithMessage("Currency code is required.")
                .MaximumLength(3)
                .WithMessage("Currency code cannot exceed 3 characters.");

            // Validation rules for CurrencyName
            RuleFor(currency => currency.CurrencyName)
                .NotEmpty().WithMessage("Currency name is required.")
                .MaximumLength(50)
                .WithMessage("Currency name cannot exceed 50 characters.");

            // Validation rule for Symbol
            RuleFor(currency => currency.Symbol)
                .MaximumLength(10)
                .WithMessage("Symbol cannot exceed 10 characters.");
        }
    }
}