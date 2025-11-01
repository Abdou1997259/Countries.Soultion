using Countries.Core.Repositories;
using Countries.Domain.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Countries.Infrastructure.Services
{
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly IMemoryCache _cache;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<TemporalBlockCleanupService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);
        private const string CacheKey = "TemporalBlockedCountries";

        public TemporalBlockCleanupService(
            IMemoryCache cache,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<TemporalBlockCleanupService> logger)
        {
            _cache = cache;
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TemporalBlockCleanupService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanExpiredCountriesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during temporal country cleanup.");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }

        private async Task CleanExpiredCountriesAsync()
        {

            if (!_cache.TryGetValue(CacheKey, out ConcurrentDictionary<string, TemporalCountry>? blockedCountries))
                return;

            var now = DateTime.UtcNow;
            var expired = blockedCountries.Values
                .Where(c => c.ExpiredAt <= now)
                .ToList();

            if (expired.Count == 0)
                return;

            using var scope = _serviceScopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ICountryTemporalBlockedRepository>();

            foreach (var country in expired)
            {

                repo.Delete(country.CountryCode);


                blockedCountries.TryRemove(country.CountryCode, out _);

                _logger.LogInformation($"Removed expired temporal block for {country.CountryCode}.");
            }


            _cache.Set(CacheKey, blockedCountries);

            _logger.LogInformation($"Cleanup complete: removed {expired.Count} expired temporal countries.");

            await Task.CompletedTask;
        }
    }
}
