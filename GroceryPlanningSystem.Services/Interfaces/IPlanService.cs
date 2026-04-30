using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<PlanResponseDTO> GetPlanByUserAndDate(int userId, DateTime date);
        Task<IEnumerable<PlanResponseDTO>> GetPlansByUserAsync(int userId);
        Task CreatePlanAsync(CreatePlanDto planDto);
        Task DeletePlanAsync(int planId);
    }
}