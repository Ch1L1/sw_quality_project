using ExternalServicesLayer.Services.Interfaces;
using MailKit.Net.Smtp;
using Polly;

namespace ExternalServicesLayer.Services;

public class EmailPolicyFactory : IEmailPolicyFactory
{
    public IAsyncPolicy CreateRetryWithCircuitBreakerPolicy(
        int maxRetryAttempts,
        Action<Exception, TimeSpan, int, Context> onRetry,
        Action<Exception, TimeSpan> onBreak,
        Action onReset,
        Action onHalfOpen)
    {
        var retryPolicy = Policy
            .Handle<Exception>(ex => ex is SmtpCommandException || ex is SmtpProtocolException)
            .WaitAndRetryAsync(
                maxRetryAttempts,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                (exception, timeSpan, retryCount, context) => onRetry(exception, timeSpan, retryCount, context));

        var circuitBreakerPolicy = Policy
            .Handle<Exception>()
            .AdvancedCircuitBreakerAsync(
                failureThreshold: 0.5,
                samplingDuration: TimeSpan.FromMinutes(1),
                minimumThroughput: 3,
                durationOfBreak: TimeSpan.FromMinutes(1),
                onBreak: onBreak,
                onReset: onReset,
                onHalfOpen: onHalfOpen);

        return Policy.WrapAsync(retryPolicy, circuitBreakerPolicy);
    }
}