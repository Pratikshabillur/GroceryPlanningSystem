using GroceryPlanningSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Data
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            Console.WriteLine("Starting database seeding...");

            // Seed Roles
            if (!context.Roles.Any())
            {
                Console.WriteLine("Seeding Roles...");
                context.Roles.AddRange(
                    new Role { RoleId = 1, RoleName = "Admin" },
                    new Role { RoleId = 2, RoleName = "User" }
                );
                context.SaveChanges();
                Console.WriteLine("Roles seeded successfully.");
            }
            else
            {
                Console.WriteLine("Roles already exist, skipping.");
            }

            // Seed Categories (4 fixed categories)
            if (!context.Categories.Any())
            {
                Console.WriteLine("Seeding Categories...");
                context.Categories.AddRange(
                    new Category { CategoryId = 1, CategoryName = "Breakfast" },
                    new Category { CategoryId = 2, CategoryName = "Lunch" },
                    new Category { CategoryId = 3, CategoryName = "Dinner" },
                    new Category { CategoryId = 4, CategoryName = "Snacks" }
                );
                context.SaveChanges();
                Console.WriteLine("Categories seeded successfully.");
            }
            else
            {
                Console.WriteLine("Categories already exist, skipping.");
            }

            // Seed Grocery Items with prices
            if (!context.GroceryItems.Any())
            {
                Console.WriteLine("Seeding Grocery Items...");
                context.GroceryItems.AddRange(
                    new GroceryItem { ItemName = "Flour", Price = 2.50m },
                    new GroceryItem { ItemName = "Milk", Price = 1.80m },
                    new GroceryItem { ItemName = "Eggs", Price = 3.00m },
                    new GroceryItem { ItemName = "Sugar", Price = 1.20m },
                    new GroceryItem { ItemName = "Butter", Price = 2.00m },
                    new GroceryItem { ItemName = "Rice", Price = 1.50m },
                    new GroceryItem { ItemName = "Chicken", Price = 5.00m },
                    new GroceryItem { ItemName = "Vegetables", Price = 2.00m },
                    new GroceryItem { ItemName = "Bread", Price = 1.50m },
                    new GroceryItem { ItemName = "Cheese", Price = 3.50m },
                    new GroceryItem { ItemName = "Tomatoes", Price = 1.00m },
                    new GroceryItem { ItemName = "Onions", Price = 0.80m },
                    new GroceryItem { ItemName = "Potatoes", Price = 0.90m },
                    new GroceryItem { ItemName = "Oil", Price = 2.50m },
                    new GroceryItem { ItemName = "Salt", Price = 0.50m }
                );
                context.SaveChanges();
                Console.WriteLine("Grocery Items seeded successfully.");
            }
            else
            {
                Console.WriteLine("Grocery Items already exist, skipping.");
            }

            // Seed Dishes
            if (!context.Dishes.Any())
            {
                Console.WriteLine("Seeding Dishes...");
                context.Dishes.AddRange(
                    new Dish { DishId = 1, DishName = "Pancakes", CategoryId = 1 }, // Breakfast
                    new Dish { DishId = 2, DishName = "Omelette", CategoryId = 1 }, // Breakfast
                    new Dish { DishId = 3, DishName = "Grilled Chicken", CategoryId = 2 }, // Lunch
                    new Dish { DishId = 4, DishName = "Vegetable Rice", CategoryId = 2 }, // Lunch
                    new Dish { DishId = 5, DishName = "Butter Chicken", CategoryId = 3 }, // Dinner
                    new Dish { DishId = 6, DishName = "Cheese Sandwich", CategoryId = 4 } // Snacks
                );
                context.SaveChanges();
                Console.WriteLine("Dishes seeded successfully.");
            }
            else
            {
                Console.WriteLine("Dishes already exist, skipping.");
            }

            // Seed DishGrocery (link dishes with ingredients and quantities)
            if (!context.DishGroceries.Any())
            {
                Console.WriteLine("Seeding Dish-Grocery links...");
                context.DishGroceries.AddRange(
                    // Pancakes
                    new DishGrocery { DishId = 1, ItemId = 1, Quantity = 2.0 }, // Flour
                    new DishGrocery { DishId = 1, ItemId = 2, Quantity = 1.5 }, // Milk
                    new DishGrocery { DishId = 1, ItemId = 3, Quantity = 3.0 }, // Eggs
                    new DishGrocery { DishId = 1, ItemId = 4, Quantity = 0.5 }, // Sugar
                    new DishGrocery { DishId = 1, ItemId = 5, Quantity = 0.5 }, // Butter
                    
                    // Omelette
                    new DishGrocery { DishId = 2, ItemId = 3, Quantity = 3.0 }, // Eggs
                    new DishGrocery { DishId = 2, ItemId = 2, Quantity = 0.5 }, // Milk
                    new DishGrocery { DishId = 2, ItemId = 5, Quantity = 0.3 }, // Butter
                    new DishGrocery { DishId = 2, ItemId = 15, Quantity = 0.1 }, // Salt
                    
                    // Grilled Chicken
                    new DishGrocery { DishId = 3, ItemId = 7, Quantity = 0.5 }, // Chicken
                    new DishGrocery { DishId = 3, ItemId = 14, Quantity = 0.2 }, // Oil
                    new DishGrocery { DishId = 3, ItemId = 15, Quantity = 0.1 }, // Salt
                    new DishGrocery { DishId = 3, ItemId = 11, Quantity = 2.0 }, // Tomatoes
                    
                    // Vegetable Rice
                    new DishGrocery { DishId = 4, ItemId = 6, Quantity = 1.0 }, // Rice
                    new DishGrocery { DishId = 4, ItemId = 8, Quantity = 0.3 }, // Vegetables
                    new DishGrocery { DishId = 4, ItemId = 14, Quantity = 0.2 }, // Oil
                    new DishGrocery { DishId = 4, ItemId = 12, Quantity = 1.0 }, // Onions
                    
                    // Butter Chicken
                    new DishGrocery { DishId = 5, ItemId = 7, Quantity = 0.5 }, // Chicken
                    new DishGrocery { DishId = 5, ItemId = 10, Quantity = 0.2 }, // Cheese
                    new DishGrocery { DishId = 5, ItemId = 14, Quantity = 0.3 }, // Oil
                    new DishGrocery { DishId = 5, ItemId = 12, Quantity = 1.0 }, // Onions
                    
                    // Cheese Sandwich
                    new DishGrocery { DishId = 6, ItemId = 9, Quantity = 2.0 }, // Bread
                    new DishGrocery { DishId = 6, ItemId = 10, Quantity = 0.2 }, // Cheese
                    new DishGrocery { DishId = 6, ItemId = 5, Quantity = 0.2 }  // Butter
                );
                context.SaveChanges();
                Console.WriteLine("Dish-Grocery links seeded successfully.");
            }
            else
            {
                Console.WriteLine("Dish-Grocery links already exist, skipping.");
            }

            Console.WriteLine("Database seeding completed.");
        }
    }
}
