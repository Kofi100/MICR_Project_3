using Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Validation
{
    public class StatusValidation : AbstractValidator<StatusViewModel>
    {
        public StatusValidation() 
        {
            // Validation rules for Name
            RuleFor(status => status.Name)
                .NotEmpty().WithMessage("Status name is required.")
                .MaximumLength(50)
                .WithMessage("Status name cannot exceed 50 characters.");

            // Validation rule for Description
            RuleFor(status => status.Description)
                .MaximumLength(100)
                .WithMessage("Description cannot exceed 100 characters.");
        }
    }
}
