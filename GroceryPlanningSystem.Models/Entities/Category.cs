using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryPlanningSystem.Models.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public ICollection<Dish> Dishes { get; set; }
    }
}

