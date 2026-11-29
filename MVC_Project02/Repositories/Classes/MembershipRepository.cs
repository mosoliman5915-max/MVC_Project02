using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbcontext;

        public MembershipRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbcontext.memberShips.AnyAsync(predicate, ct);


        }
    }
}
