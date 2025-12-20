using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DigitalTwin.Core.Interfaces
{
    public interface IDatabaseRepository<TEntity> where TEntity : class
    {
        Task AddAsync(TEntity entity);
        Task DeleteAsync(TEntity entity);
        Task<TEntity?> GetByIdAsync(Guid id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>?> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task ClearAsync();
        Task SaveChangesAsync();
    }
}
