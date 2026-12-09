using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IMemberRipository
    {
        
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
       
    }
}
