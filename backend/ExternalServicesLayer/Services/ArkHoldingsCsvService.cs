using ExternalServicesLayer.Configuration;
using ExternalServicesLayer.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExternalServicesLayer.Services;

public class ArkHoldingsCsvService(IHttpClientFactory httpClientFactory, ILogger<ArkHoldingsCsvService> _logger) : IArkHoldingsCsvService
{
    public async Task<string?> GetLatestHoldingsCsvAsync()
    {
        try
        {
            var httpClient = httpClientFactory.CreateClient();
            var httpResponseMessage = await httpClient.GetAsync(UrlConstants.CsvUrl);

            if (!httpResponseMessage.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to fetch CSV. Status code: {StatusCode}", httpResponseMessage.StatusCode);
                return null;
            }

            return await httpResponseMessage.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HttpRequestException while fetching ARK holdings CSV.");
            return null;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Request timed out while fetching ARK holdings CSV.");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while fetching ARK holdings CSV.");
            return null;
        }
    }
}