using System.ComponentModel.DataAnnotations;

namespace Countries.Services.Helpers
{
    public static class ValidationsChecking
    {
        public static (bool isValid, string message) Validate<T>(T model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var validationContext = new ValidationContext(model);
            var validationResults = new List<ValidationResult>();


            bool isValid = Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);

            if (!isValid)
            {

                string errorMessages = string.Join(", ", validationResults.Select(x => x.ErrorMessage));
                return (false, errorMessages);
            }

            return (true, string.Empty);
        }
    }
}
