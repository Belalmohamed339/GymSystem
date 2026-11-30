using GymSystem.Entities;

namespace GymSystem.Repos
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct = default);
        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);
    }
}
