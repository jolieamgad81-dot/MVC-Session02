using GYM_project.Servecies.InterFace;
using GYM_project.viewModels.plans;
using Microsoft.AspNetCore.Mvc;

namespace GYM_project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _PlanService ;
        
        public PlanController(IPlanService planService)
        {
            _PlanService =planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var PlanViewModel= await _PlanService.GetAllPlansAsync(ct);


            return View(PlanViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var Plan = await _PlanService.GetPlanViewModelAsync(id, ct);

            if(Plan is null )
            {
                TempData["ErrorMessage"] = "this plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            
            

            return View(Plan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel UpdatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UpdatedPlan);



            var result = await _PlanService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (!result )
            {
                TempData["ErrorMessage"] = "plan faild to update";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully";

            return RedirectToAction(nameof(Index));
           
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
          public async Task<IActionResult> TogglesStatus(int id,CancellationToken ct)
        {
            var result = await _PlanService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";
            return RedirectToAction(nameof(Index));
        }
        
    }
}
