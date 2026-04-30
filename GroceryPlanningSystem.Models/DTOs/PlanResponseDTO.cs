using System;
using System.Collections.Generic;

namespace GroceryPlanningSystem.Models.DTOs
{
    public class PlanResponseDTO
    {
        public string DishName { get; set; }
        public string CategoryName { get; set; }
        public List<GroceryItemDTO> GroceryItems { get; set; } = new List<GroceryItemDTO>();
        public decimal TotalCost { get; set; }  // Total cost for this meal
    }

    public class GroceryItemDTO
    {
        public string ItemName { get; set; }
        public double Quantity { get; set; }
        public decimal Price { get; set; }  // Price per unit
        public decimal TotalPrice { get; set; }  // Quantity * Price
    }
}
