using BusinessLayer.Models;

namespace PresentationLayer.Facade.Interfaces;

public interface IDatasetFacade
{
    Task<DifferenceDTO> CompareDatasets(
        Guid dataset1Id,
        Guid dateset2Id);

    Task<IEnumerable<DatasetDTO>> GetAllDatasets();
}

