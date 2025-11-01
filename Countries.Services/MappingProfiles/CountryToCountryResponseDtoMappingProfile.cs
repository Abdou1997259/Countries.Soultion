using AutoMapper;
using Countries.Core.Dtos;
using Countries.Domain.Models;

namespace Countries.Services.MappingProfiles
{
    public class CountryToCountryResponseDtoMappingProfile : Profile
    {
        public CountryToCountryResponseDtoMappingProfile()
        {
            CreateMap<Country, CountryResponseDto>();
        }
    }
}
