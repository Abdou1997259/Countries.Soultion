namespace Countries.Core.Common
{
    public class IpApiOptions
    {
        public string BaseUrl { get; set; } = null!;
        public double TimeoutInSeconds { get; set; }
        public int MaxRetryAttempts { get; set; }
        public string Format { get; set; } = null!;
        public string AccessKey { get; set; } = null!;
        public double DurationOfBreakInSeconds { get; set; }
        public int CircuitBreakerThreshold { get; set; }
    }
}
