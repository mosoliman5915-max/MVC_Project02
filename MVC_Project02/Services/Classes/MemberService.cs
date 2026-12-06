using AutoMapper;
using MVC_Project02.ViewModel.Members;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Classes;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Members;
using MVC_Project02.ViewModels.Members;

namespace MVC_Project02.Services.Classes
{

    public class MemberService : IMemberService
    {
        private readonly IMemberRipository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRipository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
      var IsOldEnough = model.DateOfBirth<=DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!IsOldEnough) return false;
            if(await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct)) return false;
            var member = _mapper.Map<Member>(model);
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);
            //    //Mapping
               return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if(member == null) return null;



        var viewModel=_mapper.Map< MemberDetailsViewModel>(member);

            var membership = member.MemberSubscription.FirstOrDefault();
if(membership != null)
            {

                viewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";

            }
            return viewModel;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {

            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member == null ? null : _mapper.Map<UpdateMemberViewModel>(member);


        }

        public async Task<bool> UpdateMemberDetailsAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId,tracking: true, ct: ct);
            if (member == null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct)) return false;

            _mapper.Map(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        //public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        //{
        //    var Members = await _memberRepository.GetAllAsync(ct);

        //    return Members.Select(m => new MemberViewModel
        //    {
        //        Id = m.Id,
        //        Name = m.Name,
        //        Email = m.Email,
        //        Phone = m.Phone
        //    });
        //}




    }
}


