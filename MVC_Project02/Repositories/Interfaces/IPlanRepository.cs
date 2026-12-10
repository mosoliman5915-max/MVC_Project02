using MVC_Project02.Entities;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync( Expression<Func<Plan, bool>>? predicate=null, CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);


    }
}
