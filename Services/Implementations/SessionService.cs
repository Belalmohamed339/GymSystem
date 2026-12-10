using AutoMapper;
using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels.SessionViewModel;
using GymSystem.Repos.Interfaces;
using GymSystem.Services.Interfaces;

namespace GymSystem.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepo sessionRepo;
        private readonly IMapper mapper;
        public SessionService(ISessionRepo _sessionRepo, IMapper _mapper)
        {
            sessionRepo = _sessionRepo;
            mapper = _mapper;
        }

        public async Task<bool> DeleteSessionAsync(SessionDeleteViewModel viewModel)
        {
            if(viewModel.status!="Ongoing")
            {
                var result = await sessionRepo.DeleteSessionAsync(viewModel.ID);
                return result > 0;
            }
            return false;   
        }

        public async Task<IEnumerable<SessionIndexViewModel>> GetAllSessionsAsync()
        {
            var sessions = await sessionRepo.GetAllSessionswithtrainernameAsync();
            var sessionviewmodel=mapper.Map<IEnumerable<SessionIndexViewModel>>(sessions);

            return sessionviewmodel;
        }

        public async Task<SessionDetailsViewModel?> GetSessionByIdAsync(int id)
        {
            var session = await sessionRepo.GetSessionByIdAsync(id);
            if (session == null)
                return null;

            return mapper.Map<SessionDetailsViewModel>(session);
        }

        
    }
    
}

