using agendaPRAgente.Domain.Entity.Bases;
using System.Linq.Expressions;

namespace agendaPRAgente.Domain.Abstractions
{
    public interface IRepository<TEntity> where TEntity : EntityBase
    {
        Task<TEntity> AddAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> GetAsync(string identificador);
        Task<bool> DeleteAsync(int internalId);
        Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
