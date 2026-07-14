using Microsoft.EntityFrameworkCore;
using ProductInventorySystem.Core;

namespace ProductInventorySystem.Data;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext Context;

    public Repository(DbContext context) => Context = context;

    public async Task<T?> GetByIdAsync(int id) => await Context.Set<T>().FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync() => await Context.Set<T>().ToListAsync();

    public async Task AddAsync(T entity) => await Context.Set<T>().AddAsync(entity);

    public void Remove(T entity) => Context.Set<T>().Remove(entity);
}