using Countries.Core.Repositories;
using Countries.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Countries.Infrastructure.Repositories
{
    public class CountryTemporalBlockedRepository(IMemoryCache _cache) : GenericRepository<TemporalCountry>(_cache, "TemporalBlockedCountries"), ICountryTemporalBlockedRepository
    {
    }
}
