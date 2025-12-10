using BusinessLayer.Models;
using BusinessLayer.Services.Interface;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Services.Models;
using BusinessLayer.Util.Interfaces;

namespace BusinessLayer.Services;

public class DatasetReportHandler : IDatasetReportHandler
{
    private readonly IFundHoldingComparerService _fundHoldingComparerService;
    private readonly IDatasetService _datasetService;
    private readonly INotificationService _notificationService;
    private readonly EmailsHolder _emailsHolder;
    private readonly IReportFormatter _reportFormatter;

    public DatasetReportHandler(IFundHoldingComparerService fundHoldingComparerService, IDatasetService datasetService,
            INotificationService notificationService, EmailsHolder emailsHolder, IReportFormatter reportFormatter)
    {
        _fundHoldingComparerService = fundHoldingComparerService;
        _datasetService = datasetService;
        _notificationService = notificationService;
        _emailsHolder = emailsHolder;
        _reportFormatter = reportFormatter;
    }

    private List<EmailNotificationMessage> PrepareNotifications(DifferenceDTO difference)
    {
        return _emailsHolder.Emails
        .Where(email => !string.IsNullOrWhiteSpace(email))
        .Select(email => CreateNotification(email, difference)).ToList();
    }

    private EmailNotificationMessage CreateNotification(string recipient, DifferenceDTO report)
    {
        var content = _reportFormatter.Format(report, recipient);
        return new EmailNotificationMessage(
            recipient,
            content,
            "Stock Hustler - Weekly Stock Report",
            "Dummy mail :)");
    }

    public async Task HandleDatasetDownload(string dataset)
    {
        var latestDatasetId = await _datasetService.GetLatestDatasetId();
        var newDatasetId = await _datasetService.Insert(dataset);

        // first dataset insert => no diff to generate
        if (latestDatasetId == null) return;

        var oldHoldings = await _datasetService.GetByIdWithNestedEntities(latestDatasetId.Value);
        var newHoldings = await _datasetService.GetByIdWithNestedEntities(newDatasetId);

        if (oldHoldings == null || newHoldings == null)
        {
            throw new ArgumentException("One or both datasets not found.");
        }

        var difference = _fundHoldingComparerService.Compare(oldHoldings.Holdings.ToList(), newHoldings.Holdings.ToList());

        var notifications = PrepareNotifications(difference);

        await _notificationService.SendBatchAsync(notifications);
    }
}
