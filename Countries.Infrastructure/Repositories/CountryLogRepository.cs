using Countries.Core.Repositories;
using Countries.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Countries.Infrastructure.Repositories
{
    public class CountryLogRepository(IMemoryCache cache) : GenericRepository<CountryLog>(cache, "LogForCountries"), ICountryLogRepository
    {
    }
}
