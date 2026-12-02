using GYM_project.viewModels.plans;

namespace GYM_project.Servecies.InterFace
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planId,CancellationToken ct  = default);
    }
}
