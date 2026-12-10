using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Membership;

namespace MVC_Project02.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController( IMembershipService membershipService)
        {
            _membershipService = membershipService;
       
        }

        #region Index

        public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _membershipService.GetAllMembershipAsync(ct));

        #endregion

        #region Create

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMemberShipViewModel { MemberId=memberId??0, StartDate=DateTime.Today });
        }


        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
               var result = await _membershipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create membership.");
                }

            }
            await PopulateDropDownsAsync(ct);
            return View(model);

        }

        #endregion

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            var members = await _membershipService.GetMembersForDropDownAsync(ct) ?? Enumerable.Empty<MemberSelectListViewModel>();
            var plans = await _membershipService.GetPlansForDropDownAsync(ct) ?? Enumerable.Empty<PlanSelectListViewModel>();

            ViewBag.Members = new SelectList(
                members.Where(m => m != null),
                nameof(MemberSelectListViewModel.Id),
                nameof(MemberSelectListViewModel.Name)
            );

            ViewBag.Plans = new SelectList(
                plans.Where(p => p != null),
                nameof(PlanSelectListViewModel.Id),
                nameof(PlanSelectListViewModel.Name)
            );
        }

        #region Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled successfully.";
                

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership.";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
