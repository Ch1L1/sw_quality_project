using FluentValidation;

namespace ExternalServicesLayer.Configuration.Validators;
public class EmailSettingsValidator : AbstractValidator<EmailSettings>

{
    public EmailSettingsValidator()
    {
        RuleFor(x => x.FromEmail)
            .NotEmpty().WithMessage("FromEmail is required")
            .EmailAddress().WithMessage("FromEmail must be a valid email address");

        RuleFor(x => x.SmtpServer)
            .NotEmpty().WithMessage("SmtpServer is required");

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535).WithMessage("Port must be between 1 and 65535");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");

        RuleFor(x => x.BatchSize)
            .GreaterThan(0).WithMessage("BatchSize must be greater than 0");

        RuleFor(x => x.MaxRetryAttempts)
            .GreaterThan(0).WithMessage("MaxRetryAttempts must be greater than 0");
    }
}