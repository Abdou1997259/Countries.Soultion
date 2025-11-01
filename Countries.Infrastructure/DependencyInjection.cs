using Countries.Core.Repositories;
using Countries.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
namespace Countries.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddScoped<ICountryLogRepository, CountryLogRepository>();
            services.AddScoped<ICountryBlockedRepository, CountryBlockedRepository>();
            services.AddScoped<ICountryTemporalBlockedRepository, CountryTemporalBlockedRepository>();
            return services;
        }

    }
}
