namespace Countries.Domain.Models
{
    public class TemporalCountry : BaseEntity
    {
        public string? CountryName { get; set; }
        public string? City { get; set; }
        public string? RegionName { get; set; }
        public string? IpAddress { get; set; }
        public DateTime? ExpiredAt { get; set; }
        public bool? IsExpired => ExpiredAt is null || ExpiredAt > DateTime.UtcNow;
    }
}
