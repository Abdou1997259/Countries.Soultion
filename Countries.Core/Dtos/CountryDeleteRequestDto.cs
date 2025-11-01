using System.ComponentModel.DataAnnotations;

namespace Countries.Core.Dtos
{
    public  class CountryDeleteRequestDto
    {
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "{0} must be exactly 2 letters.")]
        [RegularExpression("^[A-Z]{2}$", ErrorMessage = "{0} must be uppercase 2-letter ISO code (e.g., 'US', 'EG').")]
        public string CountryCode { get; set; } = string.Empty;
    }
}
