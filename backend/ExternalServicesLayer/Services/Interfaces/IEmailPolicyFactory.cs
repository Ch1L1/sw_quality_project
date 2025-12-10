using Polly;

namespace ExternalServicesLayer.Services.Interfaces;

public interface IEmailPolicyFactory
{
    IAsyncPolicy CreateRetryWithCircuitBreakerPolicy(
        int maxRetryAttempts,
        Action<Exception, TimeSpan, int, Context> onRetry,
        Action<Exception, TimeSpan> onBreak,
        Action onReset,
        Action onHalfOpen);
}