using AutoMapper;
using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel.Membership;

namespace MVC_Project02.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRipository _memberRipository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMapper mapper,
            IMemberRipository memberRipository,
            IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRipository = memberRipository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            // 1. التأكد إن العضو موجود فعلاً (علامة التعجب ! مهمة جداً)
            if (!await _memberRipository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan == null || !plan.IsActive)
                return false;

            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date)
                return false;

            // 2. GetLatestEndDateAsync بترجع DateTime عادي مش Nullable
            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);

            if (latestEndDate != default && startDate.Date < latestEndDate.Date)
            {
                startDate = latestEndDate;
            }

            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
            };

            return await _membershipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRipository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }


        

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            if (memberId <= 0)
                return false;

            return await _membershipRepository.CancelActiveMembershipAsync(memberId, ct);
        }
    }
}