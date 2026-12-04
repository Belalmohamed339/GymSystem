using GymSystem.Models.ViewModels;
using GymSystem.Repos.Interfaces;
using GymSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;

        public MemberService(IMemberRepo memberRepo)
        {
            _memberRepo = memberRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembers(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllMembers(ct);
            
            return members.Select(m => new MemberViewModel
            {
                ID = m.ID,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberById(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberByIdwithcurrentorupcomingmembership(id, ct);
            if (member == null)
                return null;

            return new MemberDetailsViewModel
            {
                ID = member.ID,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DOB = member.DOB.ToShortDateString(),
                Address=$"{member.address.BuildingNo}, {member.address.Street}, {member.address.City}",
                PlanName =  member.membersubscriptions.FirstOrDefault()?.plan?.Name,
                MembershipStartDate = member.membersubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.membersubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatues = member.membersubscriptions.FirstOrDefault()?.StartDate > DateTime.Now ? "Upcoming" : "Active"
            };
        }
    }
}
