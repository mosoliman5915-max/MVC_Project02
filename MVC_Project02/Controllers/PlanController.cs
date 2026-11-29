 using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Project02.Context;
using MVC_Project02.Repositories.Classes;
using MVC_Project02.Repositories.Interfaces;

namespace MVC_Project02.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        public async Task<IActionResult> Index()
        {
            //var plans = await dbContext.plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(); 
            return View(plans);
        }

        #region Edit
        #region Get
        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id,ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan can not be Edited.";
                return RedirectToAction(nameof(Index));
            }
            
            var HasCurrentMembershipasync =
                await  _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        }

        #endregion
        #endregion

    }

}
