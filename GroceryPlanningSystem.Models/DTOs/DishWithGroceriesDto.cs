using System.Collections.Generic;

namespace GroceryPlanningSystem.Models.DTOs
{
    public class DishWithGroceriesDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<GroceryItemQuantityDto> GroceryItems { get; set; } = new List<GroceryItemQuantityDto>();
        public decimal TotalCost { get; set; }  // Total cost to make this dish
    }

    public class GroceryItemQuantityDto
    {
        public int GroceryItemId { get; set; }
        public string ItemName { get; set; }
        public double Quantity { get; set; }
        public decimal Price { get; set; }  // Price per unit
        public decimal TotalPrice { get; set; }  // Quantity * Price
    }
}
