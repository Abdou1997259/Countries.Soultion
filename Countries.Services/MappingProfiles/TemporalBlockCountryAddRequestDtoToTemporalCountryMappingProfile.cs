using AutoMapper;
using Countries.Core.Dtos;
using Countries.Domain.Models;

namespace Countries.Services.MappingProfiles
{
    public class TemporalBlockCountryAddRequestDtoToTemporalCountryMappingProfile : Profile
    {
        public TemporalBlockCountryAddRequestDtoToTemporalCountryMappingProfile()
        {
            CreateMap<TemporalBlockCountryAddRequestDto, TemporalCountry>();
        }
    }
}
