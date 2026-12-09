using Microsoft.AspNetCore.Mvc;
using MVC_Project02.Services.Interfaces;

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
        => View( _membershipService.GetAllMembershipAsync(ct));

        #endregion
    }
}
