using System.Text.Json.Serialization;

namespace Countries.Core.Dtos
{
    public record ConnectionDto(string Isp);
    public record ErrorDto(string Info);
    public record CountryApiResponseErrorDto(
           [property: JsonPropertyName("error")] ErrorDto? Error

        );
    public record CountryApiResponseDto(
       [property: JsonPropertyName("country_code")] string CountryCode,
       [property: JsonPropertyName("country_name")] string? CountryName,
       [property: JsonPropertyName("city")] string? City,
       [property: JsonPropertyName("region_name")] string? RegionName,
       [property: JsonPropertyName("connection")] ConnectionDto? Connection
   );
    public record CountryResponseDto(
        string? CountryCode,
        string? CountryName,
        string? City,
        string? RegionName,
        string? ISP,
        string? ExpiredAt

        )
    {
        public CountryResponseDto() : this(default, default, default, default, default, default)
        {

        }
    }

}
