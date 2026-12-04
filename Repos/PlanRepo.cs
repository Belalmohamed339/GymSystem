using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repos
{
    public class PlanRepo : IPlanRepo
    {

        private readonly GymAppDbContext _context;
        public PlanRepo(GymAppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct = default)
        {
            var plans = await _context.Plans.ToListAsync();
            return plans;
        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);

        }

        public async Task<int> UpdatePlanAsync( CancellationToken ct = default)
        {
            try {

                return await _context.SaveChangesAsync(ct);


            }
            
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return 0;
            }
        }
    }
}
