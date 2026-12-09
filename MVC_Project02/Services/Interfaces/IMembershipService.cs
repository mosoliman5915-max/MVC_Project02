using MVC_Project02.ViewModel.Membership;

namespace MVC_Project02.Services.Interfaces
{
    public interface IMembershipService
    {
        Task <IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

    }
}
