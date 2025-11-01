using Countries.Domain.Models;

namespace Countries.Core.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        T Add(T country);
        bool Delete(string countryCode);
        bool IsExisted(string countryCode);
        T? GetByCode(string countryCode);
        List<Type>? GetSpecifications<Type>(
            Func<T, Type> projection,
            Func<T, bool>? filter,
            int? skip = null,
            int? take = null

            );
        int Count(Func<T, bool>? filter);

    }
}
