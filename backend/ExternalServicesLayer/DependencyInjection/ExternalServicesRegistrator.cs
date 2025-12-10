using BusinessLayer.Services.Interfaces;
using BusinessLayer.Services.Models;
using ExternalServicesLayer.Configuration;
using ExternalServicesLayer.Jobs;
using ExternalServicesLayer.Services;
using ExternalServicesLayer.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace ExternalServicesLayer.DependencyInjection;

public static class ExternalServicesRegistrator
{
    public static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient<IArkHoldingsCsvService, ArkHoldingsCsvService>();
        services.AddSingleton<IEmailPolicyFactory, EmailPolicyFactory>();

        // Email configuration
        services.Configure<EmailSettings>(
            configuration.GetSection("EmailSettings"));
        services.AddScoped<INotificationService, EmailSendingService>();
        services.AddScoped<ISmtpClientWrapper, SmtpClientWrapper>();

        // Create a singleton list of user emails from configuration
        var userEmails = configuration.GetSection("UserEmails").Get<List<string>>() ?? new List<string>();
        var emailsHolder = new EmailsHolder { Emails = userEmails };
        services.AddSingleton(emailsHolder);

        // Add Quartz job for sending weekly email reports
        services.AddQuartz(q =>
        {
            var jobKey = new JobKey("WeeklyEmailReport");

            q.AddJob<WeeklyEmailReportJob>(opts => opts.WithIdentity(jobKey));

            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity("WeeklyEmailReport-Trigger")
                // Runs every Monday at 12:32:18
                .WithCronSchedule("18 32 12 ? * MON")
            );
        });

        // Add the Quartz hosted service for background job execution
        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}