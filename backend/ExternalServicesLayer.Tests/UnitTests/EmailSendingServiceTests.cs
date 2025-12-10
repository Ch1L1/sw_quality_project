using BusinessLayer.Services.Interfaces;
using BusinessLayer.Services.Models;
using ExternalServicesLayer.Configuration;
using ExternalServicesLayer.Services;
using ExternalServicesLayer.Services.Interfaces;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Moq;
using Polly;
using Xunit;

namespace ExternalServicesLayer.Tests.UnitTests;

public class EmailSendingServiceTests
{
    private readonly Mock<ILogger<EmailSendingService>> _loggerMock = new();
    private readonly EmailSettings _validSettings = new()
    {
        FromEmail = "noreply@stockhustler.com",
        SmtpServer = "localhost",
        Port = 25,
        Username = "user",
        Password = "pass",
        BatchSize = 50,
        MaxRetryAttempts = 3
    };
    private readonly Mock<IOptions<EmailSettings>> _settingsMock = new();
    private readonly Mock<ISmtpClientWrapper> _smtpWrapperMock = new();
    private readonly Mock<IEmailPolicyFactory> _policyFactoryMock = new();
    private readonly IAsyncPolicy _mockPolicy = Policy.NoOpAsync();

    public EmailSendingServiceTests()
    {
        _settingsMock.Setup(x => x.Value).Returns(_validSettings);

        _smtpWrapperMock.Setup(x => x.ConnectAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<SecureSocketOptions>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _smtpWrapperMock.Setup(x => x.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _smtpWrapperMock.Setup(x => x.DisconnectAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _policyFactoryMock.Setup(x => x.CreateRetryWithCircuitBreakerPolicy(
            It.IsAny<int>(),
            It.IsAny<Action<Exception, TimeSpan, int, Context>>(),
            It.IsAny<Action<Exception, TimeSpan>>(),
            It.IsAny<Action>(),
            It.IsAny<Action>()))
            .Returns(_mockPolicy);
    }

    [Fact]
    public void SendBatchAsync_WithValidMessages_ShouldSucceed()
    {
        new When(this)
            .WithMessages(3)
            .Then()
            .SendShouldSucceed(3);
    }

    [Fact]
    public void SendBatchAsync_WithInvalidSettings_ShouldReturnFalse()
    {
        var invalidSettings = new EmailSettings();
        var invalidSettingsMock = new Mock<IOptions<EmailSettings>>();
        invalidSettingsMock.Setup(x => x.Value).Returns(invalidSettings);

        var service = new EmailSendingService(
            invalidSettingsMock.Object,
            _loggerMock.Object,
            _smtpWrapperMock.Object,
            _policyFactoryMock.Object);

        var messages = CreateTestMessages(1);
        var result = service.SendBatchAsync(messages).Result;
        Assert.False(result);
    }

    [Fact]
    public void SendBatchAsync_WithSmtpFailure_ShouldReturnFalse()
    {
        _smtpWrapperMock.Setup(x => x.ConnectAsync(
            It.IsAny<string>(), It.IsAny<int>(), It.IsAny<SecureSocketOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("SMTP connection failed"));

        new When(this)
            .WithMessages(1)
            .Then()
            .SendShouldReturnFalse();
    }

    [Fact]
    public async Task SendBatchAsync_WithCancellation_ShouldThrow()
    {
        var service = CreateService();
        var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            service.SendBatchAsync(CreateTestMessages(1), cts.Token));
    }

    [Fact]
    public void SendBatchAsync_ProcessesInBatches_Correctly()
    {
        new When(this)
            .WithMessages(120)
            .Then()
            .BatchesLogged();
    }

    [Fact]
    public void Dispose_DisconnectsClient()
    {
        var service = CreateService();
        ((IDisposable)service).Dispose();
        _smtpWrapperMock.Verify(x => x.DisconnectAsync(true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void SendBatchAsync_WithRetryPolicy_ShouldLogRetry()
    {
        var retryLogged = false;
        var customPolicy = Policy.Handle<Exception>()
            .RetryAsync(1, onRetry: (ex, retryCount, ctx) => { retryLogged = true; });

        _policyFactoryMock.Setup(x => x.CreateRetryWithCircuitBreakerPolicy(
            It.IsAny<int>(),
            It.IsAny<Action<Exception, TimeSpan, int, Context>>(),
            It.IsAny<Action<Exception, TimeSpan>>(),
            It.IsAny<Action>(),
            It.IsAny<Action>()))
            .Returns(customPolicy);

        var service = CreateService();

        _smtpWrapperMock.Setup(x => x.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Test Retry"));

        var result = service.SendBatchAsync(CreateTestMessages(1)).Result;
        Assert.False(result);
        Assert.True(retryLogged);
    }

    [Fact]
    public void SendBatchAsync_SkipsInvalidMessages()
    {
        var service = CreateService();
        var messages = new List<INotificationMessage>
        {
            new FakeNotification(),
            new EmailNotificationMessage("real@example.com", "content", "subject", "from@example.com")
        };

        var result = service.SendBatchAsync(messages).Result;
        Assert.True(result);
        _smtpWrapperMock.Verify(x => x.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private EmailSendingService CreateService() =>
        new(_settingsMock.Object, _loggerMock.Object, _smtpWrapperMock.Object, _policyFactoryMock.Object);

    private static List<INotificationMessage> CreateTestMessages(int count) =>
        Enumerable.Range(1, count)
            .Select(i => new EmailNotificationMessage($"test{i}@example.com", $"Test Content {i}", "Test Subject", "noreply@stockhustler.com"))
            .Cast<INotificationMessage>()
            .ToList();

    private void VerifyLog(LogLevel level, string messageContains)
    {
        _loggerMock.Verify(
            x => x.Log(
                level,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, _) => o.ToString()!.Contains(messageContains)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    private sealed class When
    {
        private readonly EmailSendingServiceTests _context;
        private EmailSendingService _service = null!;
        private IEnumerable<INotificationMessage> _messages = Enumerable.Empty<INotificationMessage>();

        public When(EmailSendingServiceTests context)
        {
            _context = context;
        }

        public When WithMessages(int count)
        {
            _messages = CreateTestMessages(count);
            _service = _context.CreateService();
            return this;
        }

        public Then Then() => new(_context, _service, _messages);

        private static List<INotificationMessage> CreateTestMessages(int count) =>
            Enumerable.Range(1, count)
                .Select(i => new EmailNotificationMessage($"test{i}@example.com", $"Test Content {i}", "Test Subject", "noreply@stockhustler.com"))
                .Cast<INotificationMessage>()
                .ToList();
    }

    private sealed class Then
    {
        private readonly EmailSendingServiceTests _context;
        private readonly EmailSendingService _service;
        private readonly IEnumerable<INotificationMessage> _messages;

        public Then(EmailSendingServiceTests context, EmailSendingService service, IEnumerable<INotificationMessage> messages)
        {
            _context = context;
            _service = service;
            _messages = messages;
        }

        public void SendShouldSucceed(int expectedCount)
        {
            var result = _service.SendBatchAsync(_messages).Result;
            Assert.True(result);
            _context._smtpWrapperMock.Verify(x => x.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>()), Times.Exactly(expectedCount));
        }

        public void SendShouldReturnFalse()
        {
            var result = _service.SendBatchAsync(_messages).Result;
            Assert.False(result);
        }

        public void BatchesLogged()
        {
            var result = _service.SendBatchAsync(_messages).Result;
            Assert.True(result);
            _context.VerifyLog(LogLevel.Information, "Processing batch 1 with 50 messages");
            _context.VerifyLog(LogLevel.Information, "Processing batch 2 with 50 messages");
            _context.VerifyLog(LogLevel.Information, "Processing batch 3 with 20 messages");
        }
    }

    private class FakeNotification : INotificationMessage
    {
        public string Recipient => "fake@example.com";
        public string Content => "This should be skipped";
    }
}
