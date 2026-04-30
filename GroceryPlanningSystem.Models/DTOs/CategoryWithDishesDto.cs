using System.Collections.Generic;

namespace GroceryPlanningSystem.Models.DTOs
{
    public class CategoryWithDishesDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public List<DishDto> Dishes { get; set; } = new List<DishDto>();
    }
}