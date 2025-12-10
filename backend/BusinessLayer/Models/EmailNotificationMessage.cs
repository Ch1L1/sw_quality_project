using BusinessLayer.Services.Interfaces;

namespace BusinessLayer.Services.Models;

public class EmailNotificationMessage : INotificationMessage
{
    public string Recipient { get; }
    public string Content { get; }
    public string Subject { get; }
    public string FromEmail { get; }

    public EmailNotificationMessage(string recipient, string content, string subject, string fromEmail)
    {
        Recipient = recipient;
        Content = content;
        Subject = subject;
        FromEmail = fromEmail;
    }
}