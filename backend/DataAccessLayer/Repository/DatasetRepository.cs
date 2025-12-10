using DAL.Database;
using DAL.Entities;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository;

public class DatasetRepository : IDatasetRepository
{
    private readonly StockHustlerDbContext _context;

    public DatasetRepository(StockHustlerDbContext context)
    {
        _context = context;
    }

    public async Task<Dataset> Add(Dataset entity)
    {
        await _context.Datasets.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> Delete(Guid id)
    {
        try
        {
            var entity = await _context.Datasets
                .Include(d => d.Holdings)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity == null)
                return false;

            _context.Datasets.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<Dataset>> GetAll()
    {
        return await _context.Datasets.ToListAsync();
    }

    public async Task<IEnumerable<Dataset>> GetAllWithNestedEntities()
    {
        return await _context.Datasets
            .Include(d => d.Holdings)
            .ThenInclude(h => h.Company)
            .ToListAsync();
    }

    public async Task<Dataset?> GetById(Guid id)
    {
        return await _context.Datasets.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Dataset?> GetByIdWithNestedEntities(Guid id)
    {
        return await _context.Datasets
            .Include(d => d.Holdings)
            .ThenInclude(h => h.Company)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<bool> Update(Dataset entity)
    {
        _context.Datasets.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<Dataset>> GetDatasetsWithinDates(DateTime from, DateTime to)
    {
        return await _context.Datasets
            .Where(d => d.CreatedDate >= from && d.CreatedDate <= to)
            .ToListAsync();
    }

    public async Task<Dataset?> GetLatestDataset()
    {
        return await _context.Datasets
            .OrderByDescending(d => d.CreatedDate)
            .FirstOrDefaultAsync();
    }
}
