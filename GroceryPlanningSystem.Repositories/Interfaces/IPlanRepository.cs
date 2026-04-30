using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<PlanResponseDTO> GetPlanByUserAndDate(int userId, DateTime date);
        Task<IEnumerable<PlanResponseDTO>> GetPlansByUserAsync(int userId);
        Task AddPlanAsync(CreatePlanDto planDto);
        void DeletePlan(int planId);
        Task SaveAsync();
    }
}
