using Countries.Core.Dtos;
using Countries.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Countries.API.Controllers
{

    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [Route("api/countries/block")]
        [HttpPost]
        public ActionResult<Result<CountryResponseDto>> AddBlockedCountry(CountryAddRequestDto requestDto)
        {
            var result = _countryService.AddBlockedCountry(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpGet("api/countries/blocked")]
        public ActionResult<Result<PaginatedResponseDto<CountryResponseDto>>> GetBlockedCountries([FromQuery] PaginatedCountryRequestDto paginatedCountryRequestDto)

        {
            var result = _countryService.GetBlockedCountries(paginatedCountryRequestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpGet("api/countries/temporal-blocked")]
        public ActionResult<Result<PaginatedResponseDto<CountryResponseDto>>> GetTemporalBlockedCountries([FromQuery] PaginatedCountryRequestDto paginatedCountryRequestDto)

        {
            var result = _countryService.GetTemporalBlockedCountries(paginatedCountryRequestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpDelete("api/countries/block/{countryCode}")]
        public ActionResult<Result<CountryResponseDto>> DeleteBlockedCountries([FromRoute] CountryDeleteRequestDto requestDto)
        {
            var result = _countryService.DeleteBlockedCountry(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpGet("api/ip/lookup")]
        public async Task<ActionResult<Result<CountryResponseDto>>> GetCountryByIpAddress([FromQuery] CountryGetByIpRequestDto requestDto)
        {
            if (string.IsNullOrEmpty(requestDto.IpAddress))
            {
                IPAddress ipAddress = HttpContext.Connection.RemoteIpAddress!;


                if (ipAddress.IsIPv4MappedToIPv6)
                {
                    ipAddress = ipAddress.MapToIPv4();
                }


                if (IPAddress.IsLoopback(ipAddress))
                {
                    return BadRequest(Result<CountryResponseDto>.Fail(
                        "Cannot determine public IP address. Local or loopback IPs are not allowed."));
                }

                requestDto.IpAddress = ipAddress.ToString();
            }
            var result = await _countryService.GetCountryByIpAddress(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpGet("api/ip/check-block")]
        public async Task<ActionResult<Result<bool>>> VerifyIfIpBlocked([FromQuery] IpAddressVerfiyCodeRequestDto requestDto)
        {
            if (string.IsNullOrEmpty(requestDto.IpAddress))
            {
                IPAddress ipAddress = HttpContext.Connection.RemoteIpAddress!;


                if (ipAddress.IsIPv4MappedToIPv6)
                {
                    ipAddress = ipAddress.MapToIPv4();
                }


                if (IPAddress.IsLoopback(ipAddress))
                {
                    return BadRequest(Result<CountryResponseDto>.Fail(
                        "Cannot determine public IP address. Local or loopback IPs are not allowed."));
                }

                requestDto.IpAddress = ipAddress.ToString();
            }

            if (Request.Headers.ContainsKey("User-Agent"))
            {
                requestDto.UserAgent = Request.Headers["User-Agent"].ToString();
            }
            var result = await _countryService.VerifyIfIpBlocked(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpGet("api/logs/blocked-attempts")]
        public ActionResult<Result<PaginatedResponseDto<CountryLogResponse>>> GetLogBlockedAttempts([FromQuery] PagintatedCountryLogRequestDto requestDto)
        {
            var result = _countryService.GetLogBlockedAttempts(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("api/countries/temporal-block")]
        public ActionResult<Result<CountryResponseDto>> AddTemporalBlockeCountry(TemporalBlockCountryAddRequestDto requestDto)
        {
            var result = _countryService.AddTemporalBlockedCountry(requestDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}
