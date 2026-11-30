using GymSystem.Context;
using GymSystem.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    
    
    public class PlanController : Controller
       
    {
        private IPlanRepo _planRepo;
        private Imembershiprepo _membershipRepo;
        public PlanController(IPlanRepo planRepo, Imembershiprepo membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepo.GetAllPlans();
            return View(plans);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default) { 
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planRepo.GetPlanById(id,ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            if(plan.IsActive == false)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            bool hasMembership = await _membershipRepo.anyasync(m => m.planId == id&&m.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }
        #endregion

    }
}
