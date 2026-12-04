using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels;
using GymSystem.Repos.Interfaces;
using GymSystem.Services.Interfaces;

namespace GymSystem.Services.Implementations
{
    public class PlanService : IPlanService

    {
        private readonly IPlanRepo _planRepo;
        private readonly Imembershiprepo _membershiprepo;

        public PlanService(IPlanRepo planRepo,Imembershiprepo membershiprepo)
        {
            _planRepo = planRepo;
            _membershiprepo = membershiprepo;
        }

        public Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct = default)
        {
            var plans = _planRepo.GetAllPlans();
            return plans;

        }

        public async Task<UpdatePlanViewModel?> GetPlanById(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanById(id,ct);
            if (plan == null)
            {
               return null;
            }
            if(plan.IsActive == false)
            {
                return null;
            }
            bool hasMembership = await HasActiveMemberShip(id, ct);
            if (hasMembership)
            {
                return null;
            }
            var planViewModel = new UpdatePlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planViewModel;
        }

        public async Task<bool> TogglePlanStatus(int id, CancellationToken ct = default)
        {

            var plan = await _planRepo.GetPlanById(id, ct);
            if (plan == null)
            {
                return false;
            }
            bool hasMembership = await HasActiveMemberShip(id, ct);
            if (hasMembership)
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdatePlanAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlan(int id, UpdatePlanViewModel plan, CancellationToken ct = default)
        {
            var existingPlan = await _planRepo.GetPlanById(id, ct);
            if (existingPlan == null || existingPlan.IsActive == false)
            {
                return false;
            }
            bool hasMembership = await HasActiveMemberShip(id, ct);
            if (hasMembership)
            {
                return false;
            }
            existingPlan.Name = plan.Name;
            existingPlan.Price = plan.Price;
            existingPlan.DurationDays = plan.DurationDays;
            existingPlan.Description = plan.Description;
            return await _planRepo.UpdatePlanAsync(ct) > 0;
        }

        private async Task<bool> HasActiveMemberShip(int id, CancellationToken ct)
        {
            return await _membershiprepo.anyasync(m => m.planId == id && m.EndDate > DateTime.Now, ct);
        }
    }
}
