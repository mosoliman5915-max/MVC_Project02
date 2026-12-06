using MVC_Project02.Entities;
using MVC_Project02.Repositories.Interfaces;
using MVC_Project02.Services.Interfaces;
using MVC_Project02.ViewModel;
using MVC_Project02.ViewModel.Plan;

namespace MVC_Project02.Services.Classes
{
    public class PlanService : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct: ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
        }

        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);

            if (plan is null || !plan.IsActive)
                return null;

            if (await HasActiveMembershipAsync(planId, ct))
                return null;

            return new UpdateViewModel
            {
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (await HasActiveMembershipAsync(id, ct))
                return false;

            plan.Name = updatedPlan.PlanName; // احذف هذا السطر إذا كان تعديل الاسم غير مسموح
            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        // تأكد أن اسم الدالة هنا يطابق الاسم المكتوب داخل IPlanServices (Toogle أم Toggle)
        public async Task<bool> ToogleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null)
                return false;

            if (plan.IsActive && await HasActiveMembershipAsync(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        // دالة مساعدة موحدة لمنع تكرار الكود
        private async Task<bool> HasActiveMembershipAsync(int planId, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            return await _membershipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.UtcNow,
                ct
            );
        }
    }
}