using DAL.Database;
using DAL.Entities;
using DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository;

public class CompanyRepository : ICompanyRepository
{
    private readonly StockHustlerDbContext _context;

    public CompanyRepository(StockHustlerDbContext context)
    {
        _context = context;
    }
    public async Task<Company> Add(Company entity)
    {
        await _context.Companies.AddAsync(entity);

        await _context.SaveChangesAsync();

        return entity;

    }

    public async Task<bool> Delete(Guid id)
    {
        try
        {
            var entity = await _context.Companies.FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null)
            {
                return false;
            }

            _context.Companies.Remove(entity);

            return await _context.SaveChangesAsync() > 0;
        }
        catch
        {
            return false;
        }

    }

    public async Task<IEnumerable<Company>> GetAll()
    {
        return await _context.Companies.ToListAsync();
    }

    public async Task<Company?> GetById(Guid id)
    {
        return await _context.Companies
            .FirstOrDefaultAsync(x => x.Id == id);

    }

    public async Task<Company?> GetByName(string name)
    {
        return await _context.Companies
            .FirstOrDefaultAsync(x => x.Name.Equals(name));
    }

    public async Task<bool> Update(Company entity)
    {
        _context.Companies.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        return await _context.SaveChangesAsync() > 0;
    }
}
