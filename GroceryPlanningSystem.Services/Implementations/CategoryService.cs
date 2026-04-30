using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Repositories.Interfaces;
using GroceryPlanningSystem.Services.Interfaces;

namespace GroceryPlanningSystem.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // ✅ GET ALL
        public async Task<IEnumerable<CategoryDto>> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(c => new CategoryDto
            {
                CategoryName = c.CategoryName
            });
        }

        // ✅ GET WITH DISHES
        public async Task<IEnumerable<CategoryWithDishesDto>> GetCategoriesWithDishes()
        {
            var categories = await _categoryRepository.GetCategoriesWithDishesAsync();

            return categories.Select(c => new CategoryWithDishesDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Dishes = c.Dishes.Select(d => new DishDto
                {
                    DishId = d.DishId,
                    DishName = d.DishName
                }).ToList()
            });
        }

        // ✅ ADD
        public async Task AddCategory(CategoryDto dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveAsync();
        }
    }
}