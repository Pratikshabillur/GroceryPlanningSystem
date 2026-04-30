using System;
using System.Collections.Generic;
using System.Text;
using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Repositories.Implementations
{
    public class PlanRepository : IPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public PlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PlanResponseDTO> GetPlanByUserAndDate(int userId, DateTime date)
        {
            var plan = await _context.Plans
                .Include(p => p.Dish)
                    .ThenInclude(d => d.Category)
                .Include(p => p.Dish)
                    .ThenInclude(d => d.DishGroceries)
                        .ThenInclude(dg => dg.GroceryItem)
                .FirstOrDefaultAsync(p => p.UserId == userId && p.Date.Date == date.Date);

            if (plan == null) return null;

            var groceryItems = plan.Dish.DishGroceries.Select(dg => new GroceryItemDTO
            {
                ItemName = dg.GroceryItem.ItemName,
                Quantity = dg.Quantity,
                Price = dg.GroceryItem.Price,
                TotalPrice = (decimal)dg.Quantity * dg.GroceryItem.Price
            }).ToList();

            var totalCost = groceryItems.Sum(g => g.TotalPrice);

            return new PlanResponseDTO
            {
                DishName = plan.Dish.DishName,
                CategoryName = plan.Dish.Category.CategoryName,
                GroceryItems = groceryItems,
                TotalCost = totalCost
            };
        }

        public async Task<IEnumerable<PlanResponseDTO>> GetPlansByUserAsync(int userId)
        {
            var plans = await _context.Plans
                .Include(p => p.Dish)
                    .ThenInclude(d => d.Category)
                .Include(p => p.Dish)
                    .ThenInclude(d => d.DishGroceries)
                        .ThenInclude(dg => dg.GroceryItem)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Date)
                .ToListAsync();

            return plans.Select(p => {
                var groceryItems = p.Dish.DishGroceries.Select(dg => new GroceryItemDTO
                {
                    ItemName = dg.GroceryItem.ItemName,
                    Quantity = dg.Quantity,
                    Price = dg.GroceryItem.Price,
                    TotalPrice = (decimal)dg.Quantity * dg.GroceryItem.Price
                }).ToList();

                var totalCost = groceryItems.Sum(g => g.TotalPrice);

                return new PlanResponseDTO
                {
                    DishName = p.Dish.DishName,
                    CategoryName = p.Dish.Category.CategoryName,
                    GroceryItems = groceryItems,
                    TotalCost = totalCost
                };
            });
        }

        public async Task AddPlanAsync(CreatePlanDto planDto)
        {
            var plan = new Plan
            {
                UserId = planDto.UserId,
                DishId = planDto.DishId,
                Date = planDto.Date
            };

            await _context.Plans.AddAsync(plan);
        }

        public void DeletePlan(int planId)
        {
            var plan = _context.Plans.Find(planId);
            if (plan != null)
            {
                _context.Plans.Remove(plan);
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}