using Domain;
using FluentValidation;

namespace BusinessLogic.Validation
{
    public class NumberOfLeafletValidation : AbstractValidator<NumberOfLeafletViewModel>
    {
        public NumberOfLeafletValidation()
        {
            // Validation rules for Name
            RuleFor(leaflet => leaflet.Name)
                .NotEmpty().WithMessage("Number of leaflet is required.")
                .MaximumLength(50)
                .WithMessage("Number of leaflet cannot exceed 50 characters.");

            // Validation rule for Description
            RuleFor(leaflet => leaflet.Description)
                .MaximumLength(100)
                .WithMessage("Description cannot exceed 100 characters.");
        }
    }
}