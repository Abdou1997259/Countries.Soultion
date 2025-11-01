using Countries.Core.Common;
using Countries.Core.Dtos;
using Countries.Core.Policies;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Countries.Services.Policies
{
    public class IpApiClientPolicies : IIpApiClientPolicies
    {
        private readonly ILogger<IpApiClientPolicies> _logger;
        private readonly IpApiOptions _ipApiOptions;

        public IpApiClientPolicies(
            ILogger<IpApiClientPolicies> logger,
            IOptionsMonitor<IpApiOptions> options)
        {
            _logger = logger;
            _ipApiOptions = options.CurrentValue;
        }

        public IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return Policy<HttpResponseMessage>
                .HandleResult(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .WaitAndRetryAsync(
                    retryCount: _ipApiOptions.MaxRetryAttempts,
                    sleepDurationProvider: retryAttempt =>
                        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (result, timeSpan, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            $"Retry {retryCount} after {timeSpan.TotalSeconds}s due to " +
                            $"{result.Exception?.Message ?? result.Result?.StatusCode.ToString()}");
                    });
        }


        public IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return Policy<HttpResponseMessage>
                .HandleResult(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: _ipApiOptions.CircuitBreakerThreshold,
                    durationOfBreak: TimeSpan.FromSeconds(_ipApiOptions.DurationOfBreakInSeconds),
                    onBreak: (outcome, timespan) =>
                    {
                        _logger.LogWarning($"Circuit broken for {timespan.TotalSeconds}s due to {outcome.Result?.StatusCode}");
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit closed again. Requests flow normally.");
                    },
                    onHalfOpen: () =>
                    {
                        _logger.LogInformation("Circuit is half-open. Testing next request...");
                    });
        }

        public IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
                TimeSpan.FromSeconds(_ipApiOptions.TimeoutInSeconds),
                TimeoutStrategy.Pessimistic,
                onTimeoutAsync: (context, timespan, task) =>
                {
                    _logger.LogError($"Timeout after {timespan.TotalSeconds}s for operation: {context.OperationKey}");
                    return Task.CompletedTask;
                });
        }

        public IAsyncPolicy<HttpResponseMessage> GetFallbackPolicy()
        {
            return Policy<HttpResponseMessage>
                .HandleResult(r => !r.IsSuccessStatusCode)
                .Or<HttpRequestException>()
                .Or<BrokenCircuitException>()
                .Or<TimeoutRejectedException>()
                .FallbackAsync(
                    fallbackAction: (delegateResult, context, cancellationToken) =>
                    {
                        _logger.LogWarning(" Executing fallback: returning default failed response.");

                        var failedResult = Result<string>.Fail("IpApi service is unavailable. Please try again later.");

                        var response = new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable)
                        {
                            Content = new StringContent(
                                System.Text.Json.JsonSerializer.Serialize(failedResult),
                                System.Text.Encoding.UTF8,
                                "application/json"),
                            ReasonPhrase = failedResult.Message
                        };

                        return Task.FromResult(response);
                    },
                    onFallbackAsync: (outcome, context) =>
                    {
                        _logger.LogError(
                            $"Fallback triggered due to: {outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString()}");
                        return Task.CompletedTask;
                    });
        }



        public IAsyncPolicy<HttpResponseMessage> GetResiliencePolicy()
        {
            var fallback = GetFallbackPolicy();
            var timeout = GetTimeoutPolicy();
            var retry = GetRetryPolicy();
            var circuitBreaker = GetCircuitBreakerPolicy();
            return Policy.WrapAsync(fallback, timeout, circuitBreaker, retry);
        }
    }
}
