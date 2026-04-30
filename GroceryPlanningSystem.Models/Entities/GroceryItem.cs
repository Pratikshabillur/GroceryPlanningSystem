namespace GroceryPlanningSystem.Models.Entities
{
    public class GroceryItem
    {
        public int GroceryItemId { get; set; }   // ✅ PRIMARY KEY (REQUIRED)

        public string ItemName { get; set; }

        public decimal Price { get; set; }  // Market price per unit

        public ICollection<DishGrocery> DishGroceries { get; set; }
            = new List<DishGrocery>();
    }
}