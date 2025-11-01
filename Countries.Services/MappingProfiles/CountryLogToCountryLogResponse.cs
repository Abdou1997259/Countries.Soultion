using AutoMapper;
using Countries.Core.Dtos;
using Countries.Domain.Models;

namespace Countries.Services.MappingProfiles
{
    public class CountryLogToCountryLogResponse : Profile
    {
        public CountryLogToCountryLogResponse()
        {
            CreateMap<CountryLog, CountryLogResponse>();
        }
    }
}
