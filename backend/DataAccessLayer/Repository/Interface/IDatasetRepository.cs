using DAL.Entities;

namespace DAL.Repository.Interface;

public interface IDatasetRepository : IRepository<Dataset>
{
    Task<IEnumerable<Dataset>> GetAllWithNestedEntities();

    Task<Dataset?> GetByIdWithNestedEntities(Guid id);

    Task<IEnumerable<Dataset>> GetDatasetsWithinDates(DateTime from, DateTime to);

    Task<Dataset?> GetLatestDataset();

}
