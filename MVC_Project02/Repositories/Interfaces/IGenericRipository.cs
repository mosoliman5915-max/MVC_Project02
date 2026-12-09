using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IGenericRipository <TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity Entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default);

    }
}
