using Microsoft.EntityFrameworkCore;
using minimal_api_dto;

public class GenericService<T> : IGenericServices<T> where T : class
{
    private readonly ApplicationDb _context;
    public GenericService(ApplicationDb context)
    {
        _context = context;
    }
    public async Task<T> GetById(int id)
    {
        return await _context.Set<T>().FindAsync(id) ?? throw new Exception("Entity not found");
    }
    public async Task<IEnumerable<T>> GetAll()
    {
        return await _context.Set<T>().ToListAsync();
    }
    public async Task<T> Create(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }       
    public async Task<T> Update(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
    public async Task<T> Delete(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id) ?? throw new Exception("Entity not found");
        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
}