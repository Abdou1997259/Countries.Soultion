using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Countries.Core.Dtos
{
    public class IpAddressVerfiyCodeRequestDto : IValidatableObject
    {
        public string IpAddress { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();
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
