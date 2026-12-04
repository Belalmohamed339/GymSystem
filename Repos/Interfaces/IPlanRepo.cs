using GymSystem.Models.Entities;

namespace GymSystem.Repos.Interfaces
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlans(CancellationToken ct = default);
        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);
        Task<int>UpdatePlanAsync( CancellationToken ct = default);
    }
}
