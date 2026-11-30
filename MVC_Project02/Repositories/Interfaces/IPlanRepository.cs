using MVC_Project02.Entities;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task UpdateAsync(Plan plan, CancellationToken ct = default);


    }
}
