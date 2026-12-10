using GymSystem.Models.Entities;

namespace GymSystem.Repos.Interfaces
{
    public interface ISessionRepo
    {
        //Get all sessions
        Task<IEnumerable<Session>> GetAllSessionswithtrainernameAsync();

        //Get session by id
        Task<Session?> GetSessionByIdAsync(int id);

        //Delete session
        Task<int> DeleteSessionAsync(int id);

    }
}
