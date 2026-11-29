using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;

namespace MVC_Project02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.plans.ToListAsync(ct);
        }
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.plans.FindAsync(new object[] { id }, ct);
        }
    }
}
