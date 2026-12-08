using GymSystem.Models.Entities;
using System.Linq.Expressions;


namespace GymSystem.Repos.Interfaces
{
    public interface ITrainerRepo
    {
        //Get all trainers
        Task<IEnumerable<Trainer>> GetAllTrainers(CancellationToken ct = default);
        //Get trainer by id
        Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default);

        //Update trainer
        Task<int> UpdateTrainer( CancellationToken ct = default);

        //anyasync
        public Task<bool> anyasync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);

        //Add trainer
        public Task<int> AddTrainer(Trainer trainer, CancellationToken ct = default);

        //Delete trainer
        public Task<int> DeleteTrainer(int id , CancellationToken ct = default);


    }
}
