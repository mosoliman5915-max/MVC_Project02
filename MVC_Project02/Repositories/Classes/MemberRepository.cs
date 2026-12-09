using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;

namespace MVC_Project02.Repositories.Classes
{
    public class MemberRepository : GenericRipository<Member>, IMemberRipository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            // استخدم _dbContext أو _Set الموروثين مباشرة هنا
            return await _Set.FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}