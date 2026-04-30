using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Repositories.Interfaces
{
    public interface IGroceryItemRepository
    {
        Task<IEnumerable<GroceryItemDto>> GetAllAsync();
        Task<GroceryItemDto> GetByIdAsync(int id);
        Task AddAsync(GroceryItemCreateDto groceryItemDto);
        void Update(int id, GroceryItemCreateDto groceryItemDto);
        void Delete(int id);
        Task SaveAsync();
    }
}
