namespace Countries.Core.Dtos
{
    public record CountryLogResponse(
         string? CountryCode,
         string? IpAddress,
         bool? IsBlocked,
         DateTime? BlockedAt,
         string? UserAgent
        )
    {
        public CountryLogResponse() : this(default, default, default, default, default)
        {

        }
    }


}
