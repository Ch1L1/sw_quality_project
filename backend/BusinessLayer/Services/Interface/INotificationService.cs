namespace BusinessLayer.Services.Interfaces;

public interface INotificationService
{
    Task<bool> SendBatchAsync(IEnumerable<INotificationMessage> messages, CancellationToken cancellationToken = default);
}