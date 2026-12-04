
using GymSystem.Models.Entities;


namespace GymSystem.Repos.Interfaces
{
    public interface IMemberRepo
    {
        //Get all members
        public Task<IEnumerable<Member>> GetAllMembers(CancellationToken ct = default);
        //Get member by ID
        public Task<Member?> GetMemberByIdwithcurrentorupcomingmembership(int id, CancellationToken ct = default);
    }
}
