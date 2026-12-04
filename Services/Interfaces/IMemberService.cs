using GymSystem.Models.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
        //Get all members
        public  Task<IEnumerable<MemberViewModel>> GetAllMembers(CancellationToken ct = default);
        //Get member by ID
        public  Task<MemberDetailsViewModel?> GetMemberById(int id, CancellationToken ct = default);
    }
}
