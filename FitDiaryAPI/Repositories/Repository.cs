using FitnessDiaryAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessDiaryAPI.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _set;

    public Repository(AppDbContext context)
    {
        _context = context;
        _set = _context.Set<T>();
    }

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public Task RemoveAsync(T entity)
    {
        _set.Remove(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        return Task.CompletedTask;
    }
}