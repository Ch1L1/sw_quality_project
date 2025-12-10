using BusinessLayer.Services.Interface;
using ExternalServicesLayer.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace ExternalServicesLayer.Jobs;

public class WeeklyEmailReportJob : IJob
{
    private readonly ILogger<WeeklyEmailReportJob> _logger;
    private readonly IDatasetReportHandler _datasetReportHandler;
    private readonly IArkHoldingsCsvService _arkHoldingsCsvService;

    public WeeklyEmailReportJob(
        ILogger<WeeklyEmailReportJob> logger,
        IDatasetReportHandler datasetReportHandler,
        IArkHoldingsCsvService arkHoldingsCsvService)
    {
        _logger = logger;
        _datasetReportHandler = datasetReportHandler;
        _arkHoldingsCsvService = arkHoldingsCsvService;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogInformation("Starting weekly report job");
            string? scrapedData = await _arkHoldingsCsvService.GetLatestHoldingsCsvAsync();

            if (scrapedData != null)
            {
                await _datasetReportHandler.HandleDatasetDownload(scrapedData);
                _logger.LogInformation("Completed weekly report job");
            }
            else _logger.LogError("Scraping of new data unsuccessful");
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while processing weekly reports");
            throw;
        }
    }
}