using webapp.Interface;
using webapp.Models;

namespace webapp.Repository;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly DataEntities _context;

    public GenericRepository(DataEntities context)
    {
        _context = context;
    }

    public IEnumerable<T> GetAll<T>() where T : class
    {
        return _context.Set<T>().ToList();
    }

    public T? GetById<T>(int id) where T : class
    {
        return _context.Set<T>().Find(id);
    }

    public void Add<T>(T entity) where T : class
    {
        _context.Set<T>().Add(entity);
        _context.SaveChanges();
    }

    public void Update<T>(T entity) where T : class
    {
        _context.Set<T>().Attach(entity);
        _context.Entry(entity).State = System.Data.Entity.EntityState.Modified;
        _context.SaveChanges();
    }

    public void Delete<T>(T entity) where T : class
    {
        _context.Set<T>().Remove(entity);
        _context.SaveChanges();
    }
}

