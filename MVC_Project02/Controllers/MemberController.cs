using MVC_Project02.ViewModel.Members;
using Microsoft.AspNetCore.Mvc;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModels.Members;

namespace MVC_Project02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetAllMembersAsync(ct);
            return View(Members);
        }

        public async Task<IActionResult> Details(int memberId, CancellationToken ct)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(memberId, ct);
            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }

        [HttpGet]


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);
if(!result)
            {
                ModelState.AddModelError(string.Empty, "A member with this Email or Phone already exists or is not old enough.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]

        public async Task<IActionResult> Edit(int memberId, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(memberId, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]

        public async Task<IActionResult> Edit(int memberId, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailsAsync(memberId, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were saved.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Details), new { memberId });
        }



    }
}
    
     