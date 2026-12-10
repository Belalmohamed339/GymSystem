using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repos
{
    public class SessionRepo : ISessionRepo
    {
        private readonly GymAppDbContext context;

        public SessionRepo(GymAppDbContext _context)
        {
            context = _context;
        }

        public async Task<int> DeleteSessionAsync(int id)
        {
            var session = await GetSessionByIdAsync(id);
            if (session == null)
                return 0;

            context.Sessions.Remove(session);
            return await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Session>> GetAllSessionswithtrainernameAsync()
        {
            return await context.Sessions.AsNoTracking().Select(s => new Session
            {
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerID=s.TrainerID,
                Trainername = s.Trainer.Name
            }).ToListAsync();
        }

        public Task<Session?> GetSessionByIdAsync(int id)
        {
            var session = context.Sessions.AsNoTracking().Where(s => s.ID == id).Select(s => new Session
            {
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerID = s.TrainerID,
                Trainername = s.Trainer.Name
            }).FirstOrDefaultAsync();
            return session;
        }


    }
}
