using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryPlanningSystem.Models.Entities
{
    public class DishGrocery
    {
        public int DishId { get; set; }
        public Dish Dish { get; set; }

        public int ItemId { get; set; }
        public GroceryItem GroceryItem { get; set; }

        public double Quantity { get; set; }
    }
}
