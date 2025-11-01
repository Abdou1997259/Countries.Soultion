using AutoMapper;
using Countries.Core.Dtos;
using Countries.Core.HttpClients;
using Countries.Core.Repositories;
using Countries.Core.Services;
using Countries.Domain.Models;
using Countries.Services.Helpers;

namespace Countries.Services.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryBlockedRepository _blockedRepo;
        private readonly ICountryLogRepository _logRepo;
        private readonly ICountryTemporalBlockedRepository _temporalRepo;
        private readonly IIpApiClient _ipApiClient;
        private readonly IMapper _mapper;

        public CountryService(
            ICountryBlockedRepository blockedRepo,
            IIpApiClient ipApiClient,
            ICountryLogRepository logRepo,
            IMapper mapper,
            ICountryTemporalBlockedRepository temporalRepo)
        {
            _blockedRepo = blockedRepo;
            _ipApiClient = ipApiClient;
            _logRepo = logRepo;
            _temporalRepo = temporalRepo;
            _mapper = mapper;
        }

        #region Blocked Countries

        public Result<CountryResponseDto> AddBlockedCountry(CountryAddRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<CountryAddRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<CountryResponseDto>.Fail(validationResult.message);
            }
            if (_blockedRepo.IsExisted(dto.CountryCode))
                return Result<CountryResponseDto>.Fail("Country is already blocked");

            var country = _mapper.Map<Country>(dto);
            _blockedRepo.Add(country);

            var response = _mapper.Map<CountryResponseDto>(country);
            return Result<CountryResponseDto>.Ok(response, "Country blocked successfully");
        }

        public Result<CountryResponseDto> DeleteBlockedCountry(CountryDeleteRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<CountryDeleteRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<CountryResponseDto>.Fail(validationResult.message);
            }
            var country = _blockedRepo.GetByCode(dto.CountryCode);
            if (country is null)
                return Result<CountryResponseDto>.Fail("The country is not blocked");

            var deleted = _blockedRepo.Delete(dto.CountryCode);
            if (!deleted)
                return Result<CountryResponseDto>.Fail("Failed to delete the blocked country");

            var response = _mapper.Map<CountryResponseDto>(dto);
            return Result<CountryResponseDto>.Ok(response, "Country deleted successfully");
        }

        public Result<PaginatedResponseDto<CountryResponseDto>> GetBlockedCountries(PaginatedCountryRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<PaginatedCountryRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<PaginatedResponseDto<CountryResponseDto>>.Fail(validationResult.message);
            }
            var filters = BuildCountryFilter(dto.SearchingWord);

            var countries = _blockedRepo.GetSpecifications(
                projection: x => _mapper.Map<CountryResponseDto>(x),
                filter: filters,
                skip: (dto.PageNumber - 1) * dto.PageSize,
                take: dto.PageSize);

            var total = _blockedRepo.Count(filters);
            return PaginateResponse(countries, dto.PageNumber, dto.PageSize, total);
        }

        #endregion

        #region Temporal Blocked Countries

        public Result<CountryResponseDto> AddTemporalBlockedCountry(TemporalBlockCountryAddRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<TemporalBlockCountryAddRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<CountryResponseDto>.Fail(validationResult.message);
            }

            if (_temporalRepo.IsExisted(dto.CountryCode))
                return Result<CountryResponseDto>.Fail("Temporal Country is already blocked");

            var country = _mapper.Map<TemporalCountry>(dto);
            country.ExpiredAt = DateTime.UtcNow.AddMinutes(dto.DurationInMinutes ?? 0);

            _temporalRepo.Add(country);

            var response = _mapper.Map<CountryResponseDto>(country);
            return Result<CountryResponseDto>.Ok(response, "Temporal country blocked successfully");
        }

        public Result<PaginatedResponseDto<CountryResponseDto>> GetTemporalBlockedCountries(PaginatedCountryRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<PaginatedCountryRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<PaginatedResponseDto<CountryResponseDto>>.Fail(validationResult.message);
            }
            var filters = BuildTemporalCountryFilter(dto.SearchingWord);

            var countries = _temporalRepo.GetSpecifications(
                projection: x => _mapper.Map<CountryResponseDto>(x),
                filter: filters,
                skip: (dto.PageNumber - 1) * dto.PageSize,
                take: dto.PageSize);

            var total = _temporalRepo.Count(filters);
            return PaginateResponse(countries, dto.PageNumber, dto.PageSize, total);
        }

        #endregion

        #region Logs

        public async Task<Result<CountryLogResponse>> VerifyIfIpBlocked(IpAddressVerfiyCodeRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<IpAddressVerfiyCodeRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<CountryLogResponse>.Fail(validationResult.message);
            }
            var result = await _ipApiClient.GetDetailsOfCountryByIp(dto.IpAddress);
            CountryGetByIpRequestDto countryGetByIpRequestDto = new CountryGetByIpRequestDto
            {
                IpAddress = dto.IpAddress
            };
            var countryResult = await GetCountryByIpAddress(countryGetByIpRequestDto);
            if (countryResult is null || !countryResult.Success || countryResult.Data?.CountryCode == null)
                return Result<CountryLogResponse>.Fail("No Country with this IP");

            var isBlocked = _blockedRepo.IsExisted(countryResult.Data.CountryCode);

            var log = new CountryLog
            {
                IsBlocked = isBlocked,
                CountryCode = countryResult.Data.CountryCode,
                IpAddress = dto.IpAddress,
                BlockedAt = isBlocked ? DateTime.UtcNow : null,
                UserAgent = dto.UserAgent
            };

            _logRepo.Add(log);
            var response = _mapper.Map<CountryLogResponse>(log);
            return Result<CountryLogResponse>.Ok(response);
        }

        public Result<PaginatedResponseDto<CountryLogResponse>> GetLogBlockedAttempts(PagintatedCountryLogRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<PagintatedCountryLogRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<PaginatedResponseDto<CountryLogResponse>>.Fail(validationResult.message);
            }
            var filters = BuildLogFilter(dto.SearchingWord, dto.IsBlocked);

            var logs = _logRepo.GetSpecifications(
                projection: x => _mapper.Map<CountryLogResponse>(x),
                filter: filters,
                skip: (dto.PageNumber - 1) * dto.PageSize,
                take: dto.PageSize);

            var total = _logRepo.Count(filters);
            return PaginateResponse(logs, dto.PageNumber, dto.PageSize, total);
        }

        #endregion

        #region Helpers

        public async Task<Result<CountryResponseDto>> GetCountryByIpAddress(CountryGetByIpRequestDto dto)
        {
            var validationResult = ValidationsChecking.Validate<CountryGetByIpRequestDto>(dto);
            if (!validationResult.isValid)
            {
                return Result<CountryResponseDto>.Fail(validationResult.message);
            }
            var result = await _ipApiClient.GetDetailsOfCountryByIp(dto.IpAddress);

            return result;
        }

        private static Func<Country, bool>? BuildCountryFilter(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return null;

            search = search.Trim();
            return x =>
                x.CountryCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.CountryName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.City.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.RegionName.Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        private static Func<TemporalCountry, bool>? BuildTemporalCountryFilter(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return null;

            search = search.Trim();
            return x =>
                x.CountryCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.IpAddress.Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        private static Func<CountryLog, bool>? BuildLogFilter(string? search, bool? isBlocked)
        {
            if (string.IsNullOrWhiteSpace(search) && !isBlocked.HasValue)
                return null;

            search = search?.Trim() ?? string.Empty;
            return x =>
                (string.IsNullOrEmpty(search) ||
                 x.CountryCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                 x.IpAddress.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                 x.UserAgent.Contains(search, StringComparison.OrdinalIgnoreCase))
                &&
                (!isBlocked.HasValue || x.IsBlocked == isBlocked.Value);
        }

        private static Result<PaginatedResponseDto<T>> PaginateResponse<T>(
            List<T> items, int page, int size, int total)
        {
            var response = new PaginatedResponseDto<T>(items, page, size, total);
            return Result<PaginatedResponseDto<T>>.Ok(response);
        }



        #endregion
    }
}
