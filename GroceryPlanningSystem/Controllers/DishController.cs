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
    public class DishController : ControllerBase
    {
        private readonly IDishService _dishService;

        public DishController(IDishService dishService)
        {
            _dishService = dishService;
        }

        // GET: api/dish
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _dishService.GetAllDishesAsync();
            return Ok(data);
        }

        // GET: api/dish/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _dishService.GetDishByIdAsync(id);
            if (data == null)
                return NotFound("Dish not found");
            return Ok(data);
        }

        // GET: api/dish/category/{categoryId}
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var data = await _dishService.GetDishByCategoryIdAsync(categoryId);
            if (data == null)
                return NotFound("No dish found for this category");
            return Ok(data);
        }

        // POST: api/dish
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DishCreateDto dishDto)
        {
            if (dishDto == null)
                return BadRequest("Invalid data");

            await _dishService.AddDishAsync(dishDto);
            return Ok("Dish created successfully");
        }

        // PUT: api/dish/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DishCreateDto dishDto)
        {
            if (dishDto == null)
                return BadRequest("Invalid data");

            await _dishService.UpdateDishAsync(id, dishDto);
            return Ok("Dish updated successfully");
        }

        // DELETE: api/dish/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _dishService.DeleteDishAsync(id);
            return Ok("Dish deleted successfully");
        }

        // POST: api/dish/{dishId}/groceries
        [HttpPost("{dishId}/groceries")]
        public async Task<IActionResult> AddGroceriesToDish(int dishId, [FromBody] AddGroceryToDishDto dto)
        {
            if (dto == null || dto.GroceryItems == null || dto.GroceryItems.Count == 0)
                return BadRequest("Invalid data");

            await _dishService.AddGroceriesToDishAsync(dishId, dto);
            return Ok("Groceries added to dish successfully");
        }
    }
}
