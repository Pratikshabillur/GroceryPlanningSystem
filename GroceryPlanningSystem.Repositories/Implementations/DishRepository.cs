using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryPlanningSystem.Repositories.Implementations
{
    public class DishRepository : IDishRepository
    {
        private readonly ApplicationDbContext _context;

        public DishRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DishDto>> GetAllAsync()
        {
            return await _context.Dishes
                .Select(d => new DishDto
                {
                    DishId = d.DishId,
                    DishName = d.DishName
                })
                .ToListAsync();
        }

        public async Task<DishWithGroceriesDto> GetByIdAsync(int id)
        {
            var dish = await _context.Dishes
                .Include(d => d.Category)
                .Include(d => d.DishGroceries)
                    .ThenInclude(dg => dg.GroceryItem)
                .FirstOrDefaultAsync(d => d.DishId == id);

            if (dish == null)
                return null;

            var groceryItems = dish.DishGroceries.Select(dg => new GroceryItemQuantityDto
            {
                GroceryItemId = dg.GroceryItem.GroceryItemId,
                ItemName = dg.GroceryItem.ItemName,
                Quantity = dg.Quantity,
                Price = dg.GroceryItem.Price,
                TotalPrice = (decimal)dg.Quantity * dg.GroceryItem.Price
            }).ToList();

            var totalCost = groceryItems.Sum(g => g.TotalPrice);

            return new DishWithGroceriesDto
            {
                DishId = dish.DishId,
                DishName = dish.DishName,
                CategoryId = dish.CategoryId,
                CategoryName = dish.Category.CategoryName,
                GroceryItems = groceryItems,
                TotalCost = totalCost
            };
        }

        public async Task<DishWithGroceriesDto> GetByCategoryIdAsync(int categoryId)
        {
            var dish = await _context.Dishes
                .Include(d => d.Category)
                .Include(d => d.DishGroceries)
                    .ThenInclude(dg => dg.GroceryItem)
                .FirstOrDefaultAsync(d => d.CategoryId == categoryId);

            if (dish == null)
                return null;

            var groceryItems = dish.DishGroceries.Select(dg => new GroceryItemQuantityDto
            {
                GroceryItemId = dg.GroceryItem.GroceryItemId,
                ItemName = dg.GroceryItem.ItemName,
                Quantity = dg.Quantity,
                Price = dg.GroceryItem.Price,
                TotalPrice = (decimal)dg.Quantity * dg.GroceryItem.Price
            }).ToList();

            var totalCost = groceryItems.Sum(g => g.TotalPrice);

            return new DishWithGroceriesDto
            {
                DishId = dish.DishId,
                DishName = dish.DishName,
                CategoryId = dish.CategoryId,
                CategoryName = dish.Category.CategoryName,
                GroceryItems = groceryItems,
                TotalCost = totalCost
            };
        }

        public async Task AddAsync(DishCreateDto dishDto)
        {
            var dish = new Dish
            {
                DishName = dishDto.DishName,
                CategoryId = dishDto.CategoryId
            };

            await _context.Dishes.AddAsync(dish);
        }

        public void Update(int id, DishCreateDto dishDto)
        {
            var dish = _context.Dishes.Find(id);
            if (dish != null)
            {
                dish.DishName = dishDto.DishName;
                dish.CategoryId = dishDto.CategoryId;
                _context.Dishes.Update(dish);
            }
        }

        public void Delete(int id)
        {
            var dish = _context.Dishes.Find(id);
            if (dish != null)
            {
                _context.Dishes.Remove(dish);
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task AddGroceriesToDishAsync(int dishId, AddGroceryToDishDto dto)
        {
            foreach (var item in dto.GroceryItems)
            {
                var dishGrocery = new DishGrocery
                {
                    DishId = dishId,
                    ItemId = item.GroceryItemId,
                    Quantity = item.Quantity
                };
                await _context.DishGroceries.AddAsync(dishGrocery);
            }
        }
    }
}
