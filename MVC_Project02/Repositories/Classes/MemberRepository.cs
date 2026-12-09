using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class MemberRepository : GenericRipository<Member> ,IMemberRipository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscription
            .Where(mp => mp.EndDate >= now)
            .OrderBy(mp => mp.StartDate)
            .Take(1))
            .ThenInclude(mp => mp.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    

       




    }
}
