using System;

namespace GroceryPlanningSystem.Models.DTOs
{
    public class CreatePlanDto
    {
        public int UserId { get; set; }
        public int DishId { get; set; }
        public DateTime Date { get; set; }
    }
}
