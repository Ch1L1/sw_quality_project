using DAL.Database;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore.Storage;

namespace DAL.UoW;

public class UnitOfWork : IUnitOfWork
{
    private readonly StockHustlerDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(StockHustlerDbContext context, IDatasetRepository datasetRepository, IFundHoldingRepository fundHoldingRepository, ICompanyRepository companyRepository)
    {
        _context = context;
        Datasets = datasetRepository;
        FundHoldings = fundHoldingRepository;
        Companies = companyRepository;
    }

    public IDatasetRepository Datasets { get; }
    public IFundHoldingRepository FundHoldings { get; }
    public ICompanyRepository Companies { get; }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void BeginTransaction()
    {
        _transaction = _context.Database.BeginTransaction();
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }

}
