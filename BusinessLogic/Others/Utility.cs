using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class Utility
    {
        public static string ProcessValidationErrors(this IList<FluentValidation.Results.ValidationFailure> errors)
        {
            var messages = "";

            foreach (var error in errors)
            {
                messages += error.ErrorMessage + ",";
            }

            return messages;
        }
    }
}
