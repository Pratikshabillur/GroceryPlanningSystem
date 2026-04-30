using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryPlanningSystem.Models.Entities
{
    public class Plan
    {
        public int PlanId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int DishId { get; set; }
        public Dish Dish { get; set; }

        public DateTime Date { get; set; }
    }
}
