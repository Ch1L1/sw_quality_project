using BusinessLayer.Models;
using BusinessLayer.Services.Interface;
using Microsoft.Extensions.Logging;
using PresentationLayer.Facade.Interfaces;

namespace BusinessLayer.Facade
{
    public class DatasetFacade : IDatasetFacade
    {
        private readonly IFundHoldingComparerService _fundHoldingComparerService;
        private readonly IDatasetService _datasetService;
        private readonly ILogger<DatasetFacade> _logger;


        public DatasetFacade(IFundHoldingComparerService fundHoldingComparerService, IDatasetService datasetService, ILogger<DatasetFacade> logger)
        {
            _fundHoldingComparerService = fundHoldingComparerService;
            _datasetService = datasetService;
            _logger = logger;
        }

        public async Task<DifferenceDTO> CompareDatasets(Guid dataset1Id, Guid dataset2Id)
        {
            try
            {
                _logger.LogInformation("Comparing datasets {Dataset1Id} and {Dataset2Id}", dataset1Id, dataset2Id);
                var oldHoldings = await _datasetService.GetByIdWithNestedEntities(dataset1Id);
                var newHoldings = await _datasetService.GetByIdWithNestedEntities(dataset2Id);

                if (oldHoldings == null || newHoldings == null)
                {
                    _logger.LogWarning("Dataset/s not found: {Dataset1Id}, {Dataset2Id}", dataset1Id, dataset2Id);
                    throw new ArgumentException("One or both datasets not found.");
                }

                var result = _fundHoldingComparerService.Compare(oldHoldings.Holdings.ToList(), newHoldings.Holdings.ToList());
                _logger.LogInformation("Dataset comparison completed successfully");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing datasets {Dataset1Id} and {Dataset2Id}", dataset1Id, dataset2Id);
                throw;
            }
        }

        public async Task<IEnumerable<DatasetDTO>> GetAllDatasets()
        {
            return await _datasetService.GetAllDatasets();
        }
    }
}
