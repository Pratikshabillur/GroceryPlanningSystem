using Xunit;
using Moq;
using GroceryPlanningSystem.Services.Implementations;
using GroceryPlanningSystem.Repositories.Interfaces;
using GroceryPlanningSystem.Models.Entities;

namespace GroceryPlanningSystem.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepo;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _mockRepo = new Mock<ICategoryRepository>();
            _service = new CategoryService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllCategories_ReturnsList()
        {
            // Arrange
            var data = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Veg" }
            };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(data);

            // Act
            var result = await _service.GetAllCategories();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }
    }
}