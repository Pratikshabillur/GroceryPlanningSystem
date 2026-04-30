using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Repositories.Interfaces;
using GroceryPlanningSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Implementations
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;

        public PlanService(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<PlanResponseDTO> GetPlanByUserAndDate(int userId, DateTime date)
        {
            return await _planRepository.GetPlanByUserAndDate(userId, date);
        }

        public async Task<IEnumerable<PlanResponseDTO>> GetPlansByUserAsync(int userId)
        {
            return await _planRepository.GetPlansByUserAsync(userId);
        }

        public async Task CreatePlanAsync(CreatePlanDto planDto)
        {
            await _planRepository.AddPlanAsync(planDto);
            await _planRepository.SaveAsync();
        }

        public async Task DeletePlanAsync(int planId)
        {
            _planRepository.DeletePlan(planId);
            await _planRepository.SaveAsync();
        }
    }
}