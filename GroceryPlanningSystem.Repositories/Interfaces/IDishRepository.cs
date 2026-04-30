using GroceryPlanningSystem.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Repositories.Interfaces
{
    public interface IDishRepository
    {
        Task<IEnumerable<DishDto>> GetAllAsync();
        Task<DishWithGroceriesDto> GetByIdAsync(int id);
        Task<DishWithGroceriesDto> GetByCategoryIdAsync(int categoryId);
        Task AddAsync(DishCreateDto dishDto);
        void Update(int id, DishCreateDto dishDto);
        void Delete(int id);
        Task AddGroceriesToDishAsync(int dishId, AddGroceryToDishDto dto);
        Task SaveAsync();
    }
}
