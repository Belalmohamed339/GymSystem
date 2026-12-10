using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels.SessionViewModel;

namespace GymSystem.Services.Interfaces
{
    public interface ISessionService
    {
        //Get all sessions
        Task<IEnumerable<SessionIndexViewModel>> GetAllSessionsAsync();

        //Get session by id
        Task<SessionDetailsViewModel?> GetSessionByIdAsync(int id);

        //Delete session
        Task<bool> DeleteSessionAsync(SessionDeleteViewModel viewModel);


    }
}
