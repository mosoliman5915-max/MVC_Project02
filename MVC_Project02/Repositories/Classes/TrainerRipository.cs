using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;

namespace MVC_Project02.Repositories.Classes
{
    public class TrainerRepository : GenericRipository<Trainer>, ITrainerRipository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Trainer?> GetTrainerWithSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _Set
                .AsNoTracking()
                // .Include(t => t.Sessions) // فعّل السطر ده لو عندك جدول Sessions
                .FirstOrDefaultAsync(t => t.Id == trainerId, ct);
        }
    }
}