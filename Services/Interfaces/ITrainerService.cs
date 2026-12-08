using GymSystem.Models.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        //Get all trainers
        Task<IEnumerable<TrainerIndexViewModel>> GetAllTrainers(CancellationToken ct = default);

        //Get trainer by id
        Task<TrainerDetailsViewModel?> GetTrainerById(int id, CancellationToken ct = default);

        //update trainer
        Task<bool> UpdateTrainer( int id, TrainerEditViewModel viewModel, CancellationToken ct = default);

        //Get trainer for edit
        Task<TrainerEditViewModel?> GetTrainerForEdit(int id, CancellationToken ct = default);
    }
}
