using GroceryPlanningSystem.Models.Entities;

namespace GroceryPlanningSystem.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<IEnumerable<Category>> GetCategoriesWithDishesAsync();

        Task AddAsync(Category category);
        Task SaveAsync();
    }
}