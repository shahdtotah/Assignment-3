using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace University.Core.Validators
{
    public static class FormValidator
    {
        public static ValidationResultModel Validate(object form)
        {
            var context = new ValidationContext(form, null, null);
            var results = new List<ValidationResult>();

            Validator.TryValidateObject(form, context, results, true);

            var validationResult = new ValidationResultModel();

            foreach (var result in results)
            {
                validationResult.Errors.Add(result.ErrorMessage ?? "Validation error");
            }

            return validationResult;
        }
    }
}
