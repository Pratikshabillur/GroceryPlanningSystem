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
    public class GroceryItemRepository : IGroceryItemRepository
    {
        private readonly ApplicationDbContext _context;

        public GroceryItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GroceryItemDto>> GetAllAsync()
        {
            return await _context.GroceryItems
                .Select(g => new GroceryItemDto
                {
                    GroceryItemId = g.GroceryItemId,
                    ItemName = g.ItemName,
                    Price = g.Price
                })
                .ToListAsync();
        }

        public async Task<GroceryItemDto> GetByIdAsync(int id)
        {
            var item = await _context.GroceryItems.FindAsync(id);
            if (item == null)
                return null;

            return new GroceryItemDto
            {
                GroceryItemId = item.GroceryItemId,
                ItemName = item.ItemName,
                Price = item.Price
            };
        }

        public async Task AddAsync(GroceryItemCreateDto groceryItemDto)
        {
            var item = new GroceryItem
            {
                ItemName = groceryItemDto.ItemName,
                Price = groceryItemDto.Price
            };

            await _context.GroceryItems.AddAsync(item);
        }

        public void Update(int id, GroceryItemCreateDto groceryItemDto)
        {
            var item = _context.GroceryItems.Find(id);
            if (item != null)
            {
                item.ItemName = groceryItemDto.ItemName;
                item.Price = groceryItemDto.Price;
                _context.GroceryItems.Update(item);
            }
        }

        public void Delete(int id)
        {
            var item = _context.GroceryItems.Find(id);
            if (item != null)
            {
                _context.GroceryItems.Remove(item);
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
