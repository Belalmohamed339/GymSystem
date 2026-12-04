using GymSystem.Context;
using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels;
using GymSystem.Repos;
using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    
    
    public class PlanController : Controller
       
    {
        public IPlanService _PlanService { get; }

        public PlanController(IPlanService planService)
        {
            _PlanService = planService;
        }
        
        public async Task<IActionResult> Index()
        {
            var plans = await _PlanService.GetAllPlans();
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
            var planViewModel = await _PlanService.GetPlanById(id, ct);
            if (planViewModel == null)
            {
                TempData["ErrorMessage"] = "Can't Edit this plan.";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);

        }


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,  UpdatePlanViewModel plan, CancellationToken ct = default)
        {
           
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            
           var PlanResults= await _PlanService.UpdatePlan(id,plan,ct);
            if(PlanResults == false)
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan.");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }


        }
        #endregion


        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct = default)
        { 
            var result = await _PlanService.TogglePlanStatus(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to toggle plan status. It may have active memberships.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan status toggled successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}
