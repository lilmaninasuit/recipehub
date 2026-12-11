using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Interfaces.Repositories;
using RecipeHub.Infrastructure.Data;

namespace RecipeHub.Infrastructure.Repositories;

/// <summary>
/// Generická implementace repozitáře pro přístup k entitám pomocí Entity Framework Core.
/// </summary>
/// <typeparam name="T">Typ doménové entity.</typeparam>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly RecipeHubDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(RecipeHubDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
