using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IMembershipRepository
    {

        Task<bool>AnyAsync(Expression<Func<MemberShip, bool>> predicate,CancellationToken ct = default);


    }
}
