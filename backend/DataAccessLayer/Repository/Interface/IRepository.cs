namespace DAL.Repository.Interface;

public interface IRepository<T> where T : class
{
    Task<T> Add(T entity);
    Task<bool> Delete(Guid id);
    Task<IEnumerable<T>> GetAll();
    Task<T?> GetById(Guid id);
    Task<bool> Update(T entity);
}
