using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repos
{
    public class MemberRepo : IMemberRepo
    {
        private readonly GymAppDbContext _context;

        public MemberRepo(GymAppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Member>> GetAllMembers(CancellationToken ct = default)
        {
            var members = await _context.Members.AsNoTracking().ToListAsync(ct);
            return members.Select(m => new Member
            {
                ID = m.ID,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender
            });
        }

        public async Task<Member?> GetMemberByIdwithcurrentorupcomingmembership(int id , CancellationToken ct = default)
        {
            var member = await _context.Members.AsNoTracking().Include(m => m.membersubscriptions
                                                              .Where(ms => ms.EndDate > DateTime.Now)
                                            .OrderBy(ms => ms.StartDate)
                                            .Take(1)).ThenInclude(ms=>ms.plan).FirstOrDefaultAsync(m => m.ID == id, ct);


            if (member == null)
                return null;

            return member;
            
        }

        
    }
}
