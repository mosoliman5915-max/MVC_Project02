using MVC_Project02.ViewModel.Membership;

namespace MVC_Project02.Services.Interfaces
{
    public interface IMembershipService
    {
        Task <IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
