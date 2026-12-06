using MVC_Project02.ViewModel;
using MVC_Project02.ViewModel.Plan;

namespace MVC_Project02.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

       
      Task<UpdateViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default); 
     Task<bool> UpdatePlanAsync(int id,UpdateViewModel model, CancellationToken ct = default);  

    Task<bool> ToogleStatusAsync(int id, CancellationToken ct = default);

    }
}
