using Microsoft.AspNetCore.Mvc;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Plan;

namespace MVC_Project02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planServices;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanServices planServices, IMembershipRepository membershipRepository)
        {
            _planServices = planServices;
            _membershipRepository = membershipRepository;
        }

        #region Index
        public async Task<IActionResult> Index()
        {


            var planViewModels = await _planServices.GetAllPlansAsync();

            return View(planViewModels);
        }
        #endregion

        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "PLan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            var Planresult = await _planServices.GetPlanToUpdateAsync(id, ct);
            if (Planresult == null)
            {
                TempData["ErrorMessage"] = "Plan cannot be edited.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(Planresult);
            }
        }
        #endregion

            #region Post
            [HttpPost, ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel UpdatePlan, CancellationToken ct)
            {
                if (!ModelState.IsValid)
                {
                    return View(UpdatePlan);
                }
                var UpdatePlanresult = await _planServices.UpdatePlanAsync(id, UpdatePlan, ct);
                if (UpdatePlanresult)
                {
                    TempData["SuccessMessage"] = "Plan Updated Successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Plan cannot be updated.");
                    return View(UpdatePlan);
                }
            }
        
    

            #endregion
        #endregion
    [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
        {


            var result = await _planServices.ToogleStatusAsync(id, ct);
            if(result)
            
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            
            else
            
                TempData["ErrorMessage"] = "Plan status cannot be updated.";


          return RedirectToAction(nameof(Index));


        }
    }
    }