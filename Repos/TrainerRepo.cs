using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.Repos
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly GymAppDbContext _context;

        public TrainerRepo(GymAppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> anyasync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Trainers.AnyAsync(predicate, ct);
        }
        public async Task<IEnumerable<Trainer>>GetAllTrainers(CancellationToken ct=default)
        {
            try
            {
                return await _context.Trainers.AsNoTracking().ToListAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving trainers: {ex.Message}");
                return Enumerable.Empty<Trainer>();
            }

            

            
            
        }

        public async Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            return trainer;
        }

        public async Task<int> UpdateTrainer(CancellationToken ct = default)

        {

            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating trainer: {ex.Message}");
                return 0;
            }

        }
    }
}
