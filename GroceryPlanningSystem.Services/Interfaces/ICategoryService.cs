using GroceryPlanningSystem.Models.DTOs;

namespace GroceryPlanningSystem.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategories();

        Task<IEnumerable<CategoryWithDishesDto>> GetCategoriesWithDishes();

        Task AddCategory(CategoryDto categoryDto);
    }
}