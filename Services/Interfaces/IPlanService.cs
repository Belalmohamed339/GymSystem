using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface IPlanService
    {
        //Get all plans
        public Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct = default);

        //Get plan by id
        public Task<UpdatePlanViewModel?> GetPlanById(int id, CancellationToken ct = default);
        //Update plan
        public Task<bool> UpdatePlan(int id, UpdatePlanViewModel plan, CancellationToken ct = default);

        //toggle plan status
        public Task<bool> TogglePlanStatus(int id, CancellationToken ct = default);
    }
}
