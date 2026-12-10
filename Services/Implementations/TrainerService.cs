using AutoMapper;
using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels.TrainerViewModel;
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

        public async Task<bool> AddTrainer(TrainerCreateViewModel viewModel, CancellationToken ct = default)
        {

            DateOnly isold = DateOnly.FromDateTime(DateTime.Today.AddYears(-16));
            if(viewModel.DateOfBirth > isold)
            {
                return false;
            }
            bool isDuplicate = _trainerRepo.anyasync(t=>t.Email == viewModel.Email&&t.Phone == viewModel.Phone, ct).Result;
            if (isDuplicate)
            {
                return false;
            }
             var trainer = _mapper.Map<Trainer>(viewModel);
            trainer.CreatedAt = DateTime.Now;
            trainer.HireDate = DateTime.Now;

            return await _trainerRepo.AddTrainer(trainer, ct)>0;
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
        //Get trainer for delete by id
        public async Task<TrainerDeleteViewModel?> GettrainerfordeletebyID(int id, CancellationToken ct = default)
        {
          var trainer = await _trainerRepo.GetTrainerById(id, ct);
            var trainerViewModel = _mapper.Map<TrainerDeleteViewModel>(trainer);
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

        public async Task<bool> DeleteTrainer(int id, CancellationToken ct = default)
        {
            bool hassession= await _trainerRepo.anyasync(t => t.ID == id && t.Sessions.Any(), ct);
            if (hassession)
            {
                return false; // Cannot delete trainer with sessions
            }
            return await _trainerRepo.DeleteTrainer(id, ct)>0;
        }
    }
}
