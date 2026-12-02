using GYM_project.Entity;
using GYM_project.Reposaterie.InterFaces;
using GYM_project.Servecies.InterFace;
using GYM_project.viewModels.plans;
using System.Numerics;

namespace GYM_project.Servecies.classes
{
    public class PlanService : IPlanService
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
            var Plans = await _planRepository.GetAllAsync();
            return Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,
            }).OrderBy(p=>p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan == null || !plan.IsActive) return null;

            if (await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct)) 
                return null;
            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

        }



        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive) return false;

            if (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct))
                return false;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdateAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

            public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            {
                var plan = await _planRepository.GetPlanByIdAsync(planId, ct);

                if (plan is null || (await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct)))
                    return false;

                plan.IsActive = !plan.IsActive;
                plan.UpdateAt = DateTime.Now;

                return await _planRepository.UpdateAsync(ct) > 0;
            }
        }
    }
    }
    

