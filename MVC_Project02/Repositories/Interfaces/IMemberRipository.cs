using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IMemberRipository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);

        Task<int> AddAsync(Member Entity , CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        Task<int> UpdateAsync( CancellationToken ct = default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking=false,CancellationToken ct = default);

    }
}
