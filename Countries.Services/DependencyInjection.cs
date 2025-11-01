using Countries.Core.Common;
using Countries.Core.HttpClients;
using Countries.Core.Policies;
using Countries.Core.Services;
using Countries.Infrastructure.Services;
using Countries.Services.HttpClients;
using Countries.Services.MappingProfiles;
using Countries.Services.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
namespace Countries.Services
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configurations)
        {
            services.Configure<IpApiOptions>(configurations.GetSection("CountryApiOptions"));

            services.AddScoped<ICountryService, CountryService>();
            services.AddAutoMapper(typeof(CountryAddRequestDtoToCountryMappingProfile).Assembly);
            services.AddHostedService<TemporalBlockCleanupService>();

            services.AddHttpClient<IIpApiClient, IpApiClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptionsMonitor<IpApiOptions>>().CurrentValue;

                client.BaseAddress = new Uri(options.BaseUrl);
                client.DefaultRequestHeaders.Add("Accept", options.Format);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutInSeconds);
            }).AddPolicyHandler((sp, request) =>
            {
                var policies = sp.GetRequiredService<IIpApiClientPolicies>();
                return policies.GetResiliencePolicy();
            });
            return services;
        }
    }
}
