using MVC_Project02.Entities;

namespace MVC_Project02.Repositories.Interfaces
{
    public interface ITrainerRipository : IGenericRipository<Trainer>
    {
        Task<Trainer?> GetTrainerWithSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}