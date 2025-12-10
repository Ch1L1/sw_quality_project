using ExternalServicesLayer.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ExternalServicesLayer.Services;

public class SmtpClientWrapper : ISmtpClientWrapper
{
    private readonly SmtpClient _client = new();

    public async Task ConnectAsync(string host, int port, SecureSocketOptions options, CancellationToken token = default)
        => await _client.ConnectAsync(host, port, options, token);

    public async Task AuthenticateAsync(string username, string password, CancellationToken token = default)
        => await _client.AuthenticateAsync(username, password, token);

    public async Task SendAsync(MimeMessage message, CancellationToken token = default)
        => await _client.SendAsync(message, token);

    public async Task DisconnectAsync(bool quit, CancellationToken token = default)
        => await _client.DisconnectAsync(quit, token);

    public void Dispose() => _client.Dispose();
}