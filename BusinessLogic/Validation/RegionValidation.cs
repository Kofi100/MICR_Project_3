using Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Validation
{ 
    public class RegionValidation : AbstractValidator<RegionViewModel>
    {
        public RegionValidation()
        {
            // Validation rules for Name
            RuleFor(region => region.Name)
                .NotEmpty().WithMessage("Region name is required.")
                .MaximumLength(50)
                .WithMessage("Region name cannot exceed 50 characters.");

            // Validation rule for Description
            RuleFor(region => region.Description)
                .MaximumLength(100)
                .WithMessage("Description cannot exceed 100 characters.");
        }
    }
}
