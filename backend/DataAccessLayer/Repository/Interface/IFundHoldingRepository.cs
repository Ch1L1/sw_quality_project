using DAL.Entities;

namespace DAL.Repository.Interface;

public interface IFundHoldingRepository : IRepository<FundHolding>
{
    Task<IEnumerable<FundHolding>> GetAllWithDatasetsAndCompanies();

    Task<FundHolding?> GetByIdWithDatasetAndCompany(Guid id);
}
