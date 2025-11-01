using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Countries.Core.Dtos
{
    public class TemporalBlockCountryAddRequestDto : IValidatableObject
    {
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "{0} must be exactly 2 letters.")]
        [RegularExpression("^[A-Z]{2}$", ErrorMessage = "{0} must be uppercase 2-letter ISO code (e.g., 'US', 'EG').")]
        public string CountryCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "{0} is required.")]
        [Range(1, 1440, ErrorMessage = "{0} must be between {1} and {2} minutes.")]
        public int? DurationInMinutes { get; set; }
        public string? CountryName { get; set; }
        public string? City { get; set; }

        public string? Region { get; set; }

        public string? IpAddress { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();


            if (!string.IsNullOrWhiteSpace(CountryName))
            {
                if (CountryName.Length < 2)
                {
                    results.Add(new ValidationResult(
                        "CountryName must be more than 2 letters.",
                        new[] { nameof(CountryName) }));
                }

                if (!Regex.IsMatch(CountryName, @"^[A-Za-z\s\-]+$"))
                {
                    results.Add(new ValidationResult(
                        "CountryName can only contain letters, spaces, and hyphens.",
                        new[] { nameof(CountryName) }));
                }
            }


            if (!string.IsNullOrWhiteSpace(City) && City.Length > 100)
            {
                results.Add(new ValidationResult(
                    "City name cannot exceed 100 characters.",
                    new[] { nameof(City) }));
            }

            if (!string.IsNullOrWhiteSpace(Region) && Region.Length > 100)
            {
                results.Add(new ValidationResult(
                    "Region name cannot exceed 100 characters.",
                    new[] { nameof(Region) }));
            }


            if (!string.IsNullOrWhiteSpace(IpAddress))
            {
                if (!Regex.IsMatch(IpAddress, @"^(?:\d{1,3}\.){3}\d{1,3}$"))
                {
                    results.Add(new ValidationResult(
                        "Invalid IPv4 address format.",
                        new[] { nameof(IpAddress) }));
                }
            }

            return results;
        }
    }
}
