using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class PlanRepository: IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetPlansAllAsync(CancellationToken ct = default)
        => await _context.plans.AsNoTracking().ToListAsync();
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.plans.FindAsync([id] , ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct=default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = null , CancellationToken ct = default)
        {
return await _context.plans.AsNoTracking().ToListAsync(ct); 
        }
    }
}
