using Microsoft.EntityFrameworkCore;

namespace atelier2.Repository;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly AppContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    public GenericRepository()
    {
        _context = new AppContext();
        _dbSet = _context.Set<T>();
    }

    public IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public T GetById(object id)
    {
        return _dbSet.Find(id);
    }

    public void Insert(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void Delete(object id)
    {
        T entityToDelete = _dbSet.Find(id);
        if (entityToDelete != null)
        {
            _dbSet.Remove(entityToDelete);
            _context.SaveChanges();
        }
    }
}