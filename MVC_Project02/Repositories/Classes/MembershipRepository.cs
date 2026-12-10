using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class MembershipRepository :GenericRipository<MemberShip>,IMembershipRepository
    {
        private readonly GymDbContext _dbcontext;

        public MembershipRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbcontext.memberShips.AsNoTracking()
                .Include(m => m.Plan)
                .Include(m => m.Member);

            if (predicate != null) query = query.Where(predicate);
            
            return await query.OrderBy(m=>m.StartDate).ToListAsync(ct);

        }
        public async Task<DateTime> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            var latestDate = await _dbcontext.memberShips
                .Where(m => m.MemberId == memberId && m.EndDate >= now)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);

            return latestDate ?? default;
        }
        public async Task<bool> CancelActiveMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var membership = await _dbcontext.memberShips
                .Where(m => m.MemberId == memberId)
                .OrderByDescending(m => m.EndDate)
                .FirstOrDefaultAsync(ct);

            if (membership == null)
                return false;

            membership.EndDate = DateTime.Now.AddMinutes(-1);
            return await _dbcontext.SaveChangesAsync(ct) > 0;
        }
    }
}
