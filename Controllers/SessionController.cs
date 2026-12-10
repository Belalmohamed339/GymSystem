using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _session;

        public SessionController(ISessionService session)
        {
            _session = session;
        }
        public async Task<IActionResult> Index()
        {
            var sessions = await _session.GetAllSessionsAsync();

            return View(sessions);
        }
    }
}
