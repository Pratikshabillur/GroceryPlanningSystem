using Xunit;
using Microsoft.EntityFrameworkCore;
using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Repositories.Implementations;
using GroceryPlanningSystem.Models.Entities;

namespace GroceryPlanningSystem.Tests.Repositories
{
    public class CategoryRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDB")
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddCategory_ShouldSaveData()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new CategoryRepository(context);

            var category = new Category { CategoryName = "Snacks" };

            // Act
            await repo.AddAsync(category);
            await repo.SaveAsync();

            // Assert
            var result = await context.Categories.FirstOrDefaultAsync();
            Assert.NotNull(result);
            Assert.Equal("Snacks", result.CategoryName);
        }
    }
}