using Microsoft.EntityFrameworkCore;
using WorkSpace.Data;
using WorkSpace.Exceptions;

namespace WorkSpace.Commom.Ipl
{
    public class BaseGenericRepository <T> : IGenericRepository<T> where T : BaseEntity
    {
        public readonly AppDbContext _context;
        public BaseGenericRepository(AppDbContext context)
        {
            _context = context;           
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
            {
                throw new NotFoundException(nameof(T), id.ToString());
            }
            _context.Remove(entity);
           await _context.SaveChangesAsync();
           return entity;
            
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            var entity = _context.Set<T>().FirstOrDefault(x => x.Id == id);
            if (entity == null)
            {
                throw new NotFoundException(nameof(T), id.ToString());
            }
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
             _context.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
