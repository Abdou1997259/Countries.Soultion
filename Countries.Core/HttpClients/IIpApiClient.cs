using Countries.Core.Dtos;

namespace Countries.Core.HttpClients
{
    public interface IIpApiClient
    {
        Task<Result<CountryResponseDto>> GetDetailsOfCountryByIp(string ipAddress);
    }
}
