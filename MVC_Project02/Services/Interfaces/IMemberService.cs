using MVC_Project02.ViewModel.Members;
using MVC_Project02.ViewModel.Members;

namespace MVC_Project02.Services.Interfaces
{
    public interface IMemberService
    {

        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
         
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default); 
    Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailsAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default);
    Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);

    }
}
