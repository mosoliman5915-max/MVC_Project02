using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class GenericRipository<TEntity> : IGenericRipository<TEntity> where TEntity : BaseEntity

    {
        protected readonly GymDbContext _dbContext;

        protected readonly DbSet<TEntity> _Set;

        public GenericRipository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set = _dbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity Entity, CancellationToken ct = default)
        {

            _Set.Add(Entity);
            return await SaveAsync(Entity.Id, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)

           => _Set.AnyAsync(predicate, ct);

        public Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default)
        {
            _Set.Remove(Entity);
            return SaveAsync(0, ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }


        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<TEntity> query = _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }



        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(0, ct);
        }


        #region Helper method

        private async Task<int> SaveAsync(int id, CancellationToken ct = default)
        {

            try
            {
                return await _dbContext.SaveChangesAsync(ct);


            }
            catch (DbUpdateException ex)
            {
                return 0;
            }

        }


        #endregion

        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
       => _Set.FindAsync([id], ct).AsTask();

    }
}
