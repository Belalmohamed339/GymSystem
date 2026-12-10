using GymSystem.Models.ViewModels.TrainerViewModel;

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

        //Add trainer
        Task<bool> AddTrainer(TrainerCreateViewModel viewModel, CancellationToken ct = default);

        //Delete trainer

        Task<TrainerDeleteViewModel> GettrainerfordeletebyID(int id, CancellationToken ct = default);
        Task<bool> DeleteTrainer(int id, CancellationToken ct = default);

    }
}
