using AutoMapper;
using Countries.Core.Dtos;
using Countries.Domain.Models;

namespace Countries.Services.MappingProfiles
{
    public class CountryAddRequestDtoToCountryMappingProfile : Profile
    {
        public CountryAddRequestDtoToCountryMappingProfile()
        {
            CreateMap<CountryAddRequestDto, Country>();
        }
    }
}
