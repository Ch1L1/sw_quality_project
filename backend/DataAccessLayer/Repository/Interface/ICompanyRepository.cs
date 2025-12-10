using DAL.Entities;

namespace DAL.Repository.Interface;

public interface ICompanyRepository : IRepository<Company>
{
    Task<Company?> GetByName(string name);
}
