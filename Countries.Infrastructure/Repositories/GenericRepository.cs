using Countries.Core.Repositories;
using Countries.Domain.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace Countries.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly IMemoryCache _cache;
        private readonly string _cacheKey;

        public GenericRepository(IMemoryCache cache, string cacheKey)
        {
            _cache = cache;
            _cacheKey = cacheKey;
        }

        public T Add(T country)
        {
            if (string.IsNullOrWhiteSpace(country.CountryCode))
                throw new ArgumentException("CountryCode cannot be null or empty.", nameof(country));

            var countries = _cache.GetOrCreate(_cacheKey,
                _ => new ConcurrentDictionary<string, T>());

            countries[country.CountryCode.ToLowerInvariant()] = country;


            return country;
        }

        public List<TResult>? GetSpecifications<TResult>(
            Func<T, TResult> select,
            Func<T, bool>? filter = null,
            int? skip = null,
            int? take = null)
        {
            if (_cache.TryGetValue(_cacheKey, out ConcurrentDictionary<string, T>? countriesDictionary))
            {
                IEnumerable<T> countries = countriesDictionary.Values;

                if (filter is not null)
                    countries = countries.Where(filter);

                if (skip.HasValue)
                    countries = countries.Skip(skip.Value);

                if (take.HasValue)
                    countries = countries.Take(take.Value);

                return countries.Select(select).ToList();
            }

            return null;
        }

        public bool IsExisted(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return false;

            return _cache.TryGetValue(_cacheKey, out ConcurrentDictionary<string, T>? countries)
                && countries.ContainsKey(countryCode.ToLowerInvariant());
        }

        public int Count(Func<T, bool>? filter)
        {
            if (_cache.TryGetValue(_cacheKey, out ConcurrentDictionary<string, T>? countriesDictionary))
            {
                IEnumerable<T> countries = countriesDictionary.Values;
                if (filter is not null)
                    countries = countries.Where(filter);
                return countries.Count();
            }

            return 0;
        }

        public bool Delete(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return false;

            return _cache.TryGetValue(_cacheKey, out ConcurrentDictionary<string, T>? countries)
                && countries.TryRemove(countryCode.ToLowerInvariant(), out _);
        }

        public T? GetByCode(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode)) return default;

            return _cache.TryGetValue(_cacheKey, out ConcurrentDictionary<string, T>? countries)
                && countries.TryGetValue(countryCode.ToLowerInvariant(), out var country)
                ? country
                : default;
        }
    }
}
