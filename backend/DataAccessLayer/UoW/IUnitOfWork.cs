using DAL.Repository.Interface;

namespace DAL.UoW;

public interface IUnitOfWork : IDisposable
{
    ICompanyRepository Companies { get; }
    IDatasetRepository Datasets { get; }
    IFundHoldingRepository FundHoldings { get; }
    Task<int> SaveAsync();
    void BeginTransaction();
    Task CommitAsync();
    Task RollbackAsync();
}
