using AutoMapper;
using Countries.Core.Dtos;

namespace Countries.Services.MappingProfiles
{
    public class CountryDeleteRequestDtoToCountryResponseDto : Profile
    {
        public CountryDeleteRequestDtoToCountryResponseDto()
        {
            CreateMap<CountryDeleteRequestDto, CountryResponseDto>();
        }
    }
}
