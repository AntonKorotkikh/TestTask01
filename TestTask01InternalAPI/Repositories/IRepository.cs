namespace TestTask01InternalAPI.Repositories;

public interface IRepository<T>
{
    Task<T> GetByIdAsync(long id);
    Task<long> AddAsync(T vacancy);
    Task DeleteAsync(long id);
}