using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class MemberRepository : IMemberRipository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member Entity, CancellationToken ct = default)
        {
           
            _dbContext.Members.Add(Entity);
            return await SaveAsync(Entity.Id, ct);
        }

        public Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        
           => _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
           IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default) => 
            await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscription
            .Where(mp => mp.EndDate >= now)
            .OrderBy(mp => mp.StartDate)
            .Take(1))
            .ThenInclude(mp => mp.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);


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

    }
}
