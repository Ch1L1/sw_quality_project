using DAL.Database;
using DAL.Entities;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository;

public class FundHoldingRepository : IFundHoldingRepository
{
    private readonly StockHustlerDbContext _context;

    public FundHoldingRepository(StockHustlerDbContext context)
    {
        _context = context;
    }

    public async Task<FundHolding> Add(FundHolding entity)
    {
        await _context.FundHoldings.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Delete(Guid id)
    {
        try
        {
            var entity = await _context.FundHoldings.FirstOrDefaultAsync(fh => fh.Id == id);

            if (entity == null)
                return false;

            _context.FundHoldings.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<FundHolding>> GetAll()
    {
        return await _context.FundHoldings.ToListAsync();
    }

    public async Task<IEnumerable<FundHolding>> GetAllWithDatasetsAndCompanies()
    {
        return await _context.FundHoldings
            .Include(fh => fh.Company)
            .Include(fh => fh.Dataset)
            .ToListAsync();
    }

    public async Task<FundHolding?> GetById(Guid id)
    {
        return await _context.FundHoldings.FirstOrDefaultAsync(fh => fh.Id == id);
    }

    public async Task<FundHolding?> GetByIdWithDatasetAndCompany(Guid id)
    {
        return await _context.FundHoldings
            .Include(fh => fh.Company)
            .Include(fh => fh.Dataset)
            .FirstOrDefaultAsync(fh => fh.Id == id);
    }

    public async Task<bool> Update(FundHolding entity)
    {
        _context.FundHoldings.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        return await _context.SaveChangesAsync() > 0;
    }
}
