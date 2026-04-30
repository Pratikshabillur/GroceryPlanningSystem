using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryPlanningSystem.Models.Entities
{
    public class Dish
    {
        public int DishId { get; set; }
        public string DishName { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<DishGrocery> DishGroceries { get; set; }
        public ICollection<Plan> Plans { get; set; }
    }
}
