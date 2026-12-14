using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Security;

namespace TestTask01InternalAPI.Repositories;

public abstract class Repository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly TestTaskDbContext context;

    protected Repository(TestTaskDbContext context)
    {
        this.context = context;
    }
    
    public async Task<T> GetByIdAsync(long id)
    {
        var item = await context.Set<T>().FindAsync(id);
        if (item == null)
            throw new ItemNotFoundException<T>();

        return item;
    }
    
    public async Task<long> AddAsync(T item)
    {
        context.Set<T>().Add(item);
        await context.SaveChangesAsync();

        return item.Id;
    }

    public async Task DeleteAsync(long id)
    {
        var item = await context.Set<T>().FindAsync(id);
        if (item == null)
            throw new ItemNotFoundException<T>();

        context.Set<T>().Remove(item);
        await context.SaveChangesAsync();
    }
}