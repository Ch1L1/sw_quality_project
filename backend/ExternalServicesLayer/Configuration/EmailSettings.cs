using ExternalServicesLayer.Configuration.Interfaces;
using ExternalServicesLayer.Configuration.Validators;

namespace ExternalServicesLayer.Configuration;

public class EmailSettings : ISettings
{
    public string FromEmail { get; set; } = string.Empty;
    public string SmtpServer { get; set; } = string.Empty;
    public int Port { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public int BatchSize { get; set; }
    public int MaxRetryAttempts { get; set; }

    public void Validate()
    {
        var validator = new EmailSettingsValidator();
        var result = validator.Validate(this);

        if (!result.IsValid)
        {
            throw new ArgumentException(result.Errors.First().ErrorMessage);
        }
    }
}