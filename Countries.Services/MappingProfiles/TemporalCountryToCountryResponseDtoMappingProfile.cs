using AutoMapper;
using Countries.Core.Dtos;
using Countries.Domain.Models;

namespace Countries.Services.MappingProfiles
{
    public class TemporalCountryToCountryResponseDtoMappingProfile : Profile
    {
        public TemporalCountryToCountryResponseDtoMappingProfile()
        {
            CreateMap<TemporalCountry, CountryResponseDto>()
                .ForMember(dest => dest.ExpiredAt, opt => opt.MapFrom(src => src.ExpiredAt.ToString()));
        }
    }
}
