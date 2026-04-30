using System.Collections.Generic;

namespace GroceryPlanningSystem.Models.DTOs
{
    public class AddGroceryToDishDto
    {
        public int DishId { get; set; }
        public List<DishGroceryItemDto> GroceryItems { get; set; } = new List<DishGroceryItemDto>();
    }

    public class DishGroceryItemDto
    {
        public int GroceryItemId { get; set; }
        public double Quantity { get; set; }
    }
}
