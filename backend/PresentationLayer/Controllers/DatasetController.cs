using BusinessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PresentationLayer.Facade.Interfaces;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DatasetController : ControllerBase
    {
        private readonly ILogger<DatasetController> _logger;
        private readonly IDatasetFacade _datasetFacade;

        public DatasetController(ILogger<DatasetController> logger, IDatasetFacade datasetFacade)
        {
            _logger = logger;
            _datasetFacade = datasetFacade;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<DatasetDTO>>> GetAllDatasets()
        {
            var datasets = await _datasetFacade.GetAllDatasets();

            if (datasets == null)
            {
                _logger.LogWarning("No datasets found: null result.");
                return NotFound();
            }

            if (!datasets.Any())
            {
                _logger.LogInformation("Datasets list is empty.");
                return NoContent();
            }

            return Ok(datasets);
        }

        [HttpGet("compare/{oldDatasetId}/{newDatasetId}")]
        public async Task<ActionResult<DifferenceDTO>> CompareDatasets(Guid oldDatasetId, Guid newDatasetId)
        {
            try
            {
                var result = await _datasetFacade.CompareDatasets(oldDatasetId, newDatasetId);
                
                if (result == null)
                {
                    _logger.LogWarning("Comparison returned null for datasets {FirstId} and {SecondId}", oldDatasetId, newDatasetId);
                    return NotFound();
                }

                return Ok(result);
            } catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }

        }
    }
}
