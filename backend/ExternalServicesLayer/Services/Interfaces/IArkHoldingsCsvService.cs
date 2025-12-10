namespace ExternalServicesLayer.Services.Interfaces;

public interface IArkHoldingsCsvService
{
    Task<string?> GetLatestHoldingsCsvAsync();
   
}