using Countries.Core.Dtos;

namespace Countries.Core.Services
{
    public interface ICountryService
    {
        Result<CountryResponseDto> AddBlockedCountry(CountryAddRequestDto requestDto);
        Result<PaginatedResponseDto<CountryResponseDto>> GetBlockedCountries(PaginatedCountryRequestDto paginatedCountryRequestDto);
        Result<PaginatedResponseDto<CountryResponseDto>> GetTemporalBlockedCountries(PaginatedCountryRequestDto paginatedCountryRequestDto);
        Result<CountryResponseDto> DeleteBlockedCountry(CountryDeleteRequestDto requestDto);
        Task<Result<CountryResponseDto>> GetCountryByIpAddress(CountryGetByIpRequestDto ipAddress);
        Task<Result<CountryLogResponse>> VerifyIfIpBlocked(IpAddressVerfiyCodeRequestDto dto);
        Result<PaginatedResponseDto<CountryLogResponse>> GetLogBlockedAttempts(PagintatedCountryLogRequestDto requestDto);
        Result<CountryResponseDto> AddTemporalBlockedCountry(TemporalBlockCountryAddRequestDto requestDto);
    }
}
