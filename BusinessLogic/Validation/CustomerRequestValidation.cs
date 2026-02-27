using Domain;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Validation
{
    public class CustomerRequestValidation : AbstractValidator<CustomerRequestViewModel>
    {
        public CustomerRequestValidation()
        {
            // ============================
            //        BASIC INFO
            // ============================

            RuleFor(x => x.BankID)
                .GreaterThan(0).WithMessage("Bank is required.");

            RuleFor(x => x.AccountBankBranchID)
                .GreaterThan(0).WithMessage("Account bank branch is required.");

            RuleFor(x => x.RequestingBankBranchID)
                .GreaterThan(0).WithMessage("Requesting bank branch is required.");

            RuleFor(x => x.CreatedByUserID)
                .GreaterThan(0).WithMessage("CreatedByUserID is required.");

            // ============================
            //        ACCOUNT NUMBER
            // ============================

            RuleFor(x => x.AccountNumber)
                .NotEmpty().WithMessage("Account Number is required.")
                .MaximumLength(16).WithMessage("Account Number cannot exceed 16 characters.")
                .Matches(@"^\d+$").WithMessage("Account Number must contain only digits.");

            // ============================
            //        CUSTOMER NAMES
            // ============================

            RuleFor(x => x.T24CustomerName)
                .NotEmpty().WithMessage("Customer Name is required.")
                .MaximumLength(100).WithMessage("Customer Name cannot exceed 100 characters.");

            RuleFor(x => x.ModifiedCustomerName_1)
                .MaximumLength(30)
                .WithMessage("Modified Customer Name 1 cannot exceed 100 characters.");

            RuleFor(x => x.ModifiedCustomerName_2)
                .MaximumLength(30)
                .WithMessage("Modified Customer Name 2 cannot exceed 100 characters.");

            // ============================
            //        REQUEST HISTORY
            // ============================

            RuleFor(x => x.BookTypeID)
                .GreaterThan(0).WithMessage("Book Type is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.")
                .LessThanOrEqualTo(1000).WithMessage("Quantity cannot exceed 1000.");

            // ============================
            //        CREATED DATE
            // ============================

            //RuleFor(x => x.CreatedDate)
            //    .NotEmpty().WithMessage("Created Date is required.")
            //    .LessThanOrEqualTo(DateTime.Now).WithMessage("Created Date cannot be in the future.");
        }
    }
}
