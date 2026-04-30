using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithDishesAsync()
        {
            return await _context.Categories
                .Include(c => c.Dishes)
                .ToListAsync();
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}