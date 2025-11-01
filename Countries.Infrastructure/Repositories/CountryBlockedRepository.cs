using Countries.Core.Repositories;
using Countries.Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Countries.Infrastructure.Repositories
{
    public class CountryBlockedRepository(IMemoryCache cache) : GenericRepository<Country>(cache, "BlockedCountries"), ICountryBlockedRepository
    {



    }
}
