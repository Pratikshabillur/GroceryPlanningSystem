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
    public class GroceryItemController : ControllerBase
    {
        private readonly IGroceryItemService _groceryItemService;

        public GroceryItemController(IGroceryItemService groceryItemService)
        {
            _groceryItemService = groceryItemService;
        }

        // GET: api/groceryitem
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _groceryItemService.GetAllGroceryItemsAsync();
            return Ok(data);
        }

        // GET: api/groceryitem/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _groceryItemService.GetGroceryItemByIdAsync(id);
            if (data == null)
                return NotFound("Grocery item not found");
            return Ok(data);
        }

        // POST: api/groceryitem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GroceryItemCreateDto groceryItemDto)
        {
            if (groceryItemDto == null)
                return BadRequest("Invalid data");

            await _groceryItemService.AddGroceryItemAsync(groceryItemDto);
            return Ok("Grocery item created successfully");
        }

        // PUT: api/groceryitem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GroceryItemCreateDto groceryItemDto)
        {
            if (groceryItemDto == null)
                return BadRequest("Invalid data");

            await _groceryItemService.UpdateGroceryItemAsync(id, groceryItemDto);
            return Ok("Grocery item updated successfully");
        }

        // DELETE: api/groceryitem/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _groceryItemService.DeleteGroceryItemAsync(id);
            return Ok("Grocery item deleted successfully");
        }
    }
}
