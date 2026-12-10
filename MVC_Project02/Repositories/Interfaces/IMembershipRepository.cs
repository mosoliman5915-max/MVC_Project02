using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRipository<MemberShip>
    {

        Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime> GetLatestEndDateAsync(int memberId,DateTime now,CancellationToken ct = default);

        Task<bool> CancelActiveMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
