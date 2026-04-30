using GroceryPlanningSystem.Models.Entities;

namespace GroceryPlanningSystem.Repositories.Interfaces
{
    public interface IGroceryRepository : IGenericRepository<GroceryItem>
    {
        Task<IEnumerable<DishGrocery>> GetGroceryByDishIdAsync(int dishId);
    }
}