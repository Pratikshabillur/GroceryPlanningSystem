using Asp.Versioning;
using GroceryPlanningSystem.Models.DTOs;
using GroceryPlanningSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroceryPlanningSystem.Controllers
{

    [Authorize]
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _categoryService.GetAllCategories();
            return Ok(data);
        }

        // GET WITH DISHES
        [HttpGet("with-dishes")]
        public async Task<IActionResult> GetWithDishes()
        {
            var data = await _categoryService.GetCategoriesWithDishes();
            return Ok(data);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryDto categoryDto)
        {
            if (categoryDto == null)
                return BadRequest("Invalid data");

            await _categoryService.AddCategory(categoryDto);

            return Ok("Category created successfully");
        }
    }
}