using AutoMapper;
using GymSystem.Models.ViewModels;
using GymSystem.Repos.Interfaces;
using GymSystem.Services.Interfaces;

namespace GymSystem.Services.Implementations
{
    public class TrainerService : ITrainerService
    {
        private readonly IMapper _mapper;
        private readonly ITrainerRepo _trainerRepo;

        public TrainerService(IMapper mapper,ITrainerRepo trainerRepo)
        {
            _mapper = mapper;
            _trainerRepo = trainerRepo;

        }
        public async Task<IEnumerable<TrainerIndexViewModel>> GetAllTrainers(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllTrainers(ct);
            var trainerViewModels = _mapper.Map<IEnumerable<TrainerIndexViewModel>>(trainers);
            return trainerViewModels;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerById(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerById(id, ct);
            var trainerViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerViewModel;
        }

        //Get Trainer For Edit
        public async Task<TrainerEditViewModel?> GetTrainerForEdit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerById(id, ct);
            var trainerViewModel = _mapper.Map<TrainerEditViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<bool> UpdateTrainer(int id ,TrainerEditViewModel viewModel, CancellationToken ct = default)
        {
            var existingTrainer = await _trainerRepo.GetTrainerById(id, ct);
            if (existingTrainer == null)
                return false;
            var isdup=await _trainerRepo.anyasync(t => t.Email == viewModel.Email && t.ID != id, ct);
            if (isdup)
            {
                return false;
            }
            existingTrainer.Email=viewModel.Email;
            existingTrainer.address.City = viewModel.City;
            existingTrainer.address.Street = viewModel.street;
            existingTrainer.address.BuildingNo = viewModel.BuildingNo;
            existingTrainer.Phone = viewModel.Phone;
            existingTrainer.specialties = viewModel.specialties;

            existingTrainer.UpdatedAt=DateTime.Now;
            
            return await _trainerRepo.UpdateTrainer(ct)>0;
        }
    }
}
