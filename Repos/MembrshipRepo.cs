using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repos
{
    public class MembrshipRepo : Imembershiprepo
    {
        private readonly GymAppDbContext _context;
        public MembrshipRepo(GymAppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> anyasync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Memberships.AnyAsync(predicate, ct);
        }
    }
}
