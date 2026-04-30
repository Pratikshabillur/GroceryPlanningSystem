using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Repositories.Implementations
{
    public class GroceryRepository : GenericRepository<GroceryItem>, IGroceryRepository
    {
        private readonly ApplicationDbContext _context;

        public GroceryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DishGrocery>> GetGroceryByDishIdAsync(int dishId)
        {
            return await _context.DishGroceries
                .Where(dg => dg.DishId == dishId)
                .Include(dg => dg.GroceryItem)
                .ToListAsync();
        }
    }
}