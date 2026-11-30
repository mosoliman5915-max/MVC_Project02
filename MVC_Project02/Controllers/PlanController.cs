using Microsoft.AspNetCore.Mvc;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.ViewModel;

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

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync();

            var planViewModels = new List<ViewModel.PlanViewModel>();
            foreach (var p in plans)
            {
                planViewModels.Add(new ViewModel.PlanViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    DurationDays = p.DurationDays,
                    Description = p.Description,
                    IsActive = p.IsActive,
                    IsLocked = await HasCurrentMembership(p.Id, ct)
                });
            }

            return View(planViewModels);
        }
        #endregion

        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Inactive plans can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            if (await HasCurrentMembership(id, ct))
            {
                TempData["ErrorMessage"] = "Cannot edit a plan that has active or upcoming memberships.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new ViewModel.UpdateViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };
            return View(viewModel);
        }
        #endregion

        #region Post
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateViewModel viewModel, CancellationToken ct)
        {
            if (id != viewModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(viewModel);

            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive || await HasCurrentMembership(id, ct))
            {
                TempData["ErrorMessage"] = "This plan is locked and can't be edited.";
                return RedirectToAction(nameof(Index));
            }

            // الاسم مش بيتعدل
            plan.Price = viewModel.Price;
            plan.DurationDays = viewModel.DurationDays;
            plan.Description = viewModel.Description;

            await _planRepository.UpdateAsync(plan, ct);   // عدّل الاسم لو مختلف عندك

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #endregion

        #region ToggleStatus
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            // التعطيل بس هو اللي بيتقفل، التفعيل مسموح دايماً
            if (plan.IsActive && await HasCurrentMembership(id, ct))
            {
                TempData["ErrorMessage"] = "Plan has active or upcoming memberships and can't be deactivated.";
                return RedirectToAction(nameof(Index));
            }

            plan.IsActive = !plan.IsActive;
            await _planRepository.UpdateAsync(plan, ct);   // عدّل الاسم لو مختلف عندك

            TempData["SuccessMessage"] = plan.IsActive ? "Plan activated." : "Plan deactivated.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Helpers
        private Task<bool> HasCurrentMembership(int planId, CancellationToken ct) =>
            _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        #endregion
    }
}