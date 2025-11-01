namespace Countries.Domain.Models
{
    public class Country : BaseEntity
    {
        public string? CountryName { get; set; }
        public string? City { get; set; }
        public string? RegionName { get; set; }
        public string? IpAddress { get; set; }
    }
}
