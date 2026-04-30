using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Repositories.Interfaces;
using GroceryPlanningSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Implementations
{
    public class DishService : IDishService
    {
        private readonly IDishRepository _dishRepository;

        public DishService(IDishRepository dishRepository)
        {
            _dishRepository = dishRepository;
        }

        public async Task<IEnumerable<DishDto>> GetAllDishesAsync()
        {
            return await _dishRepository.GetAllAsync();
        }

        public async Task<DishWithGroceriesDto> GetDishByIdAsync(int id)
        {
            return await _dishRepository.GetByIdAsync(id);
        }

        public async Task<DishWithGroceriesDto> GetDishByCategoryIdAsync(int categoryId)
        {
            return await _dishRepository.GetByCategoryIdAsync(categoryId);
        }

        public async Task AddDishAsync(DishCreateDto dishDto)
        {
            await _dishRepository.AddAsync(dishDto);
            await _dishRepository.SaveAsync();
        }

        public async Task UpdateDishAsync(int id, DishCreateDto dishDto)
        {
            _dishRepository.Update(id, dishDto);
            await _dishRepository.SaveAsync();
        }

        public async Task DeleteDishAsync(int id)
        {
            _dishRepository.Delete(id);
            await _dishRepository.SaveAsync();
        }

        public async Task AddGroceriesToDishAsync(int dishId, AddGroceryToDishDto dto)
        {
            await _dishRepository.AddGroceriesToDishAsync(dishId, dto);
            await _dishRepository.SaveAsync();
        }
    }
}
