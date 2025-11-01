using System.ComponentModel.DataAnnotations;

namespace Countries.Core.Dtos
{
    public class PagintatedCountryLogRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
        public int PageNumber { get; set; } = 1; // Default to 1 if not provided

        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 10; // Default to 10

        [StringLength(100, ErrorMessage = "SearchingWord cannot exceed 100 characters.")]
        public string? SearchingWord { get; set; }
        public bool? IsBlocked { get; set; } = true;
    }
}
