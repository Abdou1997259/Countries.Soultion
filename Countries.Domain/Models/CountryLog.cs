namespace Countries.Domain.Models
{
    public class CountryLog : BaseEntity
    {
        public string? IpAddress { get; set; }
        public bool? IsBlocked { get; set; }
        public DateTime? BlockedAt { get; set; }
        public string? UserAgent { get; set; }

    }
}
