using Countries.Core.Dtos;
using Countries.Core.HttpClients;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Countries.Services.HttpClients
{
    public class IpApiClient : IIpApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessKey;
        public IpApiClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _accessKey = configuration["CountryApiOptions:AccessKey"]!;

        }
        public async Task<Result<CountryResponseDto>> GetDetailsOfCountryByIp(string ipAddress)
        {
            var url = $"{ipAddress}?access_key={_accessKey}";
            var response = await _httpClient.GetAsync(url);


            if (!response.IsSuccessStatusCode)
            {
                var responseErrorContent = await response.Content.ReadAsStringAsync();
                var countryApiErrorResponse = JsonSerializer.Deserialize<CountryApiResponseErrorDto>(responseErrorContent);

                return Result<CountryResponseDto>.Fail(countryApiErrorResponse.Error.Info);
            }

            var responseContent = await response.Content.ReadAsStringAsync();


            var countryApiResponse = JsonSerializer.Deserialize<CountryApiResponseDto>(responseContent);
            var countryRespondDto = new CountryResponseDto(
                 countryApiResponse.CountryCode,
                 countryApiResponse.CountryName,
                 countryApiResponse.City,
                 countryApiResponse.RegionName,
                 countryApiResponse.Connection?.Isp,
                 default
            );
            return Result<CountryResponseDto>.Ok(countryRespondDto);
        }
    }
}
