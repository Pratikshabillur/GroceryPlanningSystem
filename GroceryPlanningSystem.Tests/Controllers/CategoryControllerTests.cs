using GroceryPlanningSystem.Controllers;
using GroceryPlanningSystem.Models.DTOs;   // ✅ Use DTO (NOT Entity)
using GroceryPlanningSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GroceryPlanningSystem.Tests.Controllers
{
    public class CategoryControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsOkResult()
        {
            // Arrange
            var mockService = new Mock<ICategoryService>();

            // ✅ Correct type (CategoryDto)
            var data = new List<CategoryDto>
            {
                new CategoryDto { CategoryName = "Breakfast" },
                new CategoryDto { CategoryName = "Lunch" }
            };

            mockService.Setup(s => s.GetAllCategories())
                       .ReturnsAsync(data);

            var controller = new CategoryController(mockService.Object);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Optional: check returned data
            var returnData = Assert.IsAssignableFrom<IEnumerable<CategoryDto>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }
    }
}