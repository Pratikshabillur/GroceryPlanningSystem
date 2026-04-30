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
    public class PlanController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        // GET: api/plan/user/{userId}/date/{date}
        [HttpGet("user/{userId}/date/{date}")]
        public async Task<IActionResult> GetPlan(int userId, DateTime date)
        {
            var result = await _planService.GetPlanByUserAndDate(userId, date);

            if (result == null)
                return NotFound("No plan found");

            return Ok(result);
        }

        // GET: api/plan/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPlansByUser(int userId)
        {
            var result = await _planService.GetPlansByUserAsync(userId);
            return Ok(result);
        }

        // POST: api/plan
        [HttpPost]
        public async Task<IActionResult> CreatePlan([FromBody] CreatePlanDto planDto)
        {
            if (planDto == null)
                return BadRequest("Invalid data");

            await _planService.CreatePlanAsync(planDto);
            return Ok("Plan created successfully");
        }

        // DELETE: api/plan/{planId}
        [HttpDelete("{planId}")]
        public async Task<IActionResult> DeletePlan(int planId)
        {
            await _planService.DeletePlanAsync(planId);
            return Ok("Plan deleted successfully");
        }
    }
}