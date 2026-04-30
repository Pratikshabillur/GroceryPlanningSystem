using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Services.Interfaces
{
    public interface IDishService
    {
        Task<IEnumerable<DishDto>> GetAllDishesAsync();
        Task<DishWithGroceriesDto> GetDishByIdAsync(int id);
        Task<DishWithGroceriesDto> GetDishByCategoryIdAsync(int categoryId);
        Task AddDishAsync(DishCreateDto dishDto);
        Task UpdateDishAsync(int id, DishCreateDto dishDto);
        Task DeleteDishAsync(int id);
        Task AddGroceriesToDishAsync(int dishId, AddGroceryToDishDto dto);
    }
}
