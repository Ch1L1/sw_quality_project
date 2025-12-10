namespace BusinessLayer.Services.Interfaces;

public interface INotificationMessage
{
    string Recipient { get; }
    string Content { get; }
}