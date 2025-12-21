using DigitalTwin.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DigitalTwin.Core.Database
{
    public class DatabaseRepository<TEntity>: IDatabaseRepository<TEntity> where TEntity : class
    {
        protected readonly ContextDB _context;
        protected readonly DbSet<TEntity> _set;

        public DatabaseRepository(ContextDB context)
        {
            _context = context;
            _set = _context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _set
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<TEntity>?> FindAsync(
            Expression<Func<TEntity, bool>> predicate)
        {
            return await _set
                .AsNoTracking()
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(Guid id)
        {
            return await _set.FindAsync(id);
        }

        public async Task AddAsync(TEntity entity)
        {
           await _set.AddAsync(entity);         
        }

        public async Task DeleteAsync(TEntity entity)
        {
            _set.Remove(entity);
        }

        public async Task ClearAsync()
        {
            await _set.ExecuteDeleteAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
