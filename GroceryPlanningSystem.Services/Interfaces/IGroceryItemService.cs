using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Interfaces
{
    public interface IGroceryItemService
    {
        Task<IEnumerable<GroceryItemDto>> GetAllGroceryItemsAsync();
        Task<GroceryItemDto> GetGroceryItemByIdAsync(int id);
        Task AddGroceryItemAsync(GroceryItemCreateDto groceryItemDto);
        Task UpdateGroceryItemAsync(int id, GroceryItemCreateDto groceryItemDto);
        Task DeleteGroceryItemAsync(int id);
    }
}
