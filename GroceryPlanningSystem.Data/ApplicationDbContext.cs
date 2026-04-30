using Microsoft.EntityFrameworkCore;
using GroceryPlanningSystem.Models.Entities;

namespace GroceryPlanningSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<GroceryItem> GroceryItems { get; set; }
        public DbSet<DishGrocery> DishGroceries { get; set; }
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------------------
            // DishGrocery (Many-to-Many)
            // -------------------------------
            modelBuilder.Entity<DishGrocery>()
                .HasKey(dg => new { dg.DishId, dg.ItemId });

            modelBuilder.Entity<DishGrocery>()
                .HasOne(dg => dg.Dish)
                .WithMany(d => d.DishGroceries)
                .HasForeignKey(dg => dg.DishId);

            modelBuilder.Entity<DishGrocery>()
                .HasOne(dg => dg.GroceryItem)
                .WithMany(g => g.DishGroceries)
                .HasForeignKey(dg => dg.ItemId);

            // -------------------------------
            // User - Role (One-to-Many)
            // -------------------------------
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict); // optional but recommended

            // -------------------------------
            // Plan - User
            // -------------------------------
            modelBuilder.Entity<Plan>()
                .HasOne(p => p.User)
                .WithMany(u => u.Plans)
                .HasForeignKey(p => p.UserId);

            // -------------------------------
            // Plan - Dish
            // -------------------------------
            modelBuilder.Entity<Plan>()
                .HasOne(p => p.Dish)
                .WithMany(d => d.Plans)
                .HasForeignKey(p => p.DishId);
        }
    }
}