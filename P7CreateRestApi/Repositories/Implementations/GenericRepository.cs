using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Data;
using P7CreateRestApi.Repositories.Interfaces;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly LocalDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(LocalDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IEnumerable<T> GetAllAsync()
        => _dbSet.ToList();

    public T? GetByIdAsync(int id)
        => _dbSet.Find(id);

    public T AddAsync(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
        return entity;
    }

    public T? UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges();
        return entity;
    }

    public void DeleteAsync(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }
    }
    public bool Exists(int id)
    {
        return _dbSet.Find(id) != null;
    }
}