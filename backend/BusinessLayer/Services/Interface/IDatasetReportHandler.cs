namespace BusinessLayer.Services.Interface;

public interface IDatasetReportHandler
{
    Task HandleDatasetDownload(string dataset);
}
