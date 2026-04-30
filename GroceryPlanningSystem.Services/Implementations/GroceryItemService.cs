using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Repositories.Interfaces;
using GroceryPlanningSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Implementations
{
    public class GroceryItemService : IGroceryItemService
    {
        private readonly IGroceryItemRepository _groceryItemRepository;

        public GroceryItemService(IGroceryItemRepository groceryItemRepository)
        {
            _groceryItemRepository = groceryItemRepository;
        }

        public async Task<IEnumerable<GroceryItemDto>> GetAllGroceryItemsAsync()
        {
            return await _groceryItemRepository.GetAllAsync();
        }

        public async Task<GroceryItemDto> GetGroceryItemByIdAsync(int id)
        {
            return await _groceryItemRepository.GetByIdAsync(id);
        }

        public async Task AddGroceryItemAsync(GroceryItemCreateDto groceryItemDto)
        {
            await _groceryItemRepository.AddAsync(groceryItemDto);
            await _groceryItemRepository.SaveAsync();
        }

        public async Task UpdateGroceryItemAsync(int id, GroceryItemCreateDto groceryItemDto)
        {
            _groceryItemRepository.Update(id, groceryItemDto);
            await _groceryItemRepository.SaveAsync();
        }

        public async Task DeleteGroceryItemAsync(int id)
        {
            _groceryItemRepository.Delete(id);
            await _groceryItemRepository.SaveAsync();
        }
    }
}
