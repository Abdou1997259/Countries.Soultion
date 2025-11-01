
using Polly;

namespace Countries.Core.Policies
{
    public interface IIpApiClientPolicies
    {
        IAsyncPolicy<HttpResponseMessage> GetResiliencePolicy();
    }
}
