using BusinessLayer.Services.Interfaces;
using BusinessLayer.Services.Models;
using ExternalServicesLayer.Configuration;
using ExternalServicesLayer.Services.Interfaces;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Polly;

namespace ExternalServicesLayer.Services;

public sealed class EmailSendingService : INotificationService, IDisposable
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailSendingService> _logger;
    private readonly ISmtpClientWrapper _smtpClient;
    private readonly IEmailPolicyFactory _policyFactory;
    private readonly int _maxRetryAttempts;
    private readonly int _batchSize;
    private bool _disposed;

    public EmailSendingService(
        IOptions<EmailSettings> emailSettings,
        ILogger<EmailSendingService> logger,
        ISmtpClientWrapper smtpClient,
        IEmailPolicyFactory policyFactory)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
        _smtpClient = smtpClient;
        _policyFactory = policyFactory;
        _maxRetryAttempts = _emailSettings.MaxRetryAttempts;
        _batchSize = _emailSettings.BatchSize;
    }

    public async Task<bool> SendBatchAsync(IEnumerable<INotificationMessage> messages, CancellationToken cancellationToken = default)
    {
        if (!ValidateEmailSettings())
        {
            _logger.LogError("Email settings validation failed");
            return false;
        }

        try
        {
            await ConnectToSmtpServerAsync(cancellationToken);
            var successCount = await SendMessagesInBatchesAsync(messages, cancellationToken);
            await _smtpClient.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Successfully sent {SuccessCount} notifications", successCount);
            return successCount > 0;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Email sending was cancelled");
            await SafeDisconnectAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send notifications");
            await SafeDisconnectAsync(CancellationToken.None);
            return false;
        }
    }

    private bool ValidateEmailSettings()
    {
        try
        {
            _emailSettings.Validate();
            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Email settings validation failed");
            return false;
        }
    }

    private async Task ConnectToSmtpServerAsync(CancellationToken cancellationToken)
    {
        await _smtpClient.ConnectAsync(
            _emailSettings.SmtpServer,
            _emailSettings.Port,
            SecureSocketOptions.StartTls,
            cancellationToken);

        if (!string.IsNullOrEmpty(_emailSettings.Username) && !string.IsNullOrEmpty(_emailSettings.Password))
        {
            await _smtpClient.AuthenticateAsync(
                _emailSettings.Username,
                _emailSettings.Password,
                cancellationToken);
        }
    }

    private async Task<int> SendMessagesInBatchesAsync(
        IEnumerable<INotificationMessage> messages,
        CancellationToken cancellationToken)
    {
        var successCount = 0;
        var messagesList = messages.ToList();

        for (int i = 0; i < messagesList.Count; i += _batchSize)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var batch = messagesList.Skip(i).Take(_batchSize);
            _logger.LogInformation("Processing batch {BatchNumber} with {Count} messages",
                (i / _batchSize) + 1, batch.Count());

            var batchSuccessCount = await SendBatchWithRetryAsync(batch, cancellationToken);
            successCount += batchSuccessCount;

            _logger.LogInformation("Completed batch {BatchNumber}: {SuccessCount} messages sent successfully",
                (i / _batchSize) + 1, batchSuccessCount);
        }

        return successCount;
    }

    private async Task<int> SendBatchWithRetryAsync(
        IEnumerable<INotificationMessage> messages,
        CancellationToken cancellationToken)
    {
        var successCount = 0;
        var policy = CreateRetryPolicy();

        foreach (var message in messages)
        {
            if (message is not EmailNotificationMessage emailMessage)
            {
                _logger.LogWarning("Skipping non-email message for recipient {Recipient}", message.Recipient);
                continue;
            }

            try
            {
                await policy.ExecuteAsync(async () =>
                {
                    var mimeMessage = CreateMimeMessage(emailMessage);
                    await _smtpClient.SendAsync(mimeMessage, cancellationToken);
                    successCount++;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to recipient {Recipient} after {MaxAttempts} attempts",
                    message.Recipient, _maxRetryAttempts);
            }
        }

        return successCount;
    }

    private IAsyncPolicy CreateRetryPolicy() =>
        _policyFactory.CreateRetryWithCircuitBreakerPolicy(
            _maxRetryAttempts,
            (exception, timeSpan, retryCount, context) =>
            {
                _logger.LogWarning(exception, "Retry {RetryCount} after {Delay}",
                    retryCount, timeSpan);
            },
            (ex, breakDelay) =>
            {
                _logger.LogWarning("Circuit breaker triggered for {BreakDelay}. Error: {Error}",
                    breakDelay, ex.Message);
            },
            () => _logger.LogInformation("Circuit breaker reset"),
            () => _logger.LogInformation("Circuit breaker half-open"));

    private static MimeMessage CreateMimeMessage(EmailNotificationMessage message) =>
        new()
        {
            From = { new MailboxAddress("Weekly Report", message.FromEmail) },
            To = { MailboxAddress.Parse(message.Recipient) },
            Subject = message.Subject,
            Body = new TextPart("plain") { Text = message.Content }
        };

    private async ValueTask SafeDisconnectAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (_smtpClient != null)
            {
                await _smtpClient.DisconnectAsync(true, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error disconnecting from SMTP server");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            try
            {
                SafeDisconnectAsync(CancellationToken.None).GetAwaiter().GetResult();
                (_smtpClient as IDisposable)?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error during disposal of EmailNotificationService");
            }
        }

        _disposed = true;
    }

    ~EmailSendingService()
    {
        Dispose(false);
    }
}