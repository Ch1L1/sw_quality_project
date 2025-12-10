using BusinessLayer.Models;

namespace BusinessLayer.Services.Interface;

public interface IDatasetService
{
    Task<IEnumerable<DatasetDTO>> GetAllDatasets();
    Task<DatasetDTO> GetByIdWithNestedEntities(Guid datasetId);
    Task<Guid> Insert(string dataset);
    Task<Guid?> GetLatestDatasetId();
}
