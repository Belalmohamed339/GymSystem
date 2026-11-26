using GymSystem.Context;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    
    
    public class PlanController : Controller
       
    {
        private readonly GymAppDbContext _context = new GymAppDbContext();
        public IActionResult Index()
        {
            var plans = _context.Plans.ToList();
            return View(plans);
        }
    }
}
