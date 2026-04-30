using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.Entities;
using GroceryPlanningSystem.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GroceryPlanningSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // ✅ REGISTER USER
        // ===============================
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (model == null)
                return BadRequest("Invalid request");

            if (string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Password) ||
                string.IsNullOrWhiteSpace(model.Email))
            {
                return BadRequest("Username, Email and Password are required");
            }

            // Check duplicate username or email
            var exists = await _context.Users.AnyAsync(u =>
                u.Name == model.Username || u.Email == model.Email);

            if (exists)
                return BadRequest("Username or Email already exists");

            var user = new User
            {
                Name = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // (Better: use hashing in real apps)
                RoleId = 2 // Default role = User
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        // ===============================
        // ✅ UPDATE PROFILE
        // ===============================
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("User not authenticated");

            int userId = Convert.ToInt32(userIdClaim);

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return NotFound("User not found");

            if (!string.IsNullOrWhiteSpace(model.Username))
                user.Name = model.Username;

            if (!string.IsNullOrWhiteSpace(model.Email))
                user.Email = model.Email;

            await _context.SaveChangesAsync();

            return Ok("Profile updated successfully");
        }

        // ===============================
        // ✅ GET ALL USERS
        // ===============================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.RoleId
                })
                .ToListAsync();

            return Ok(users);
        }

        // ===============================
        // ✅ GET USER PLANS
        // ===============================
        [HttpGet("{userId}/plans")]
        public async Task<IActionResult> GetUserPlans(int userId, [FromQuery] DateTime date)
        {
            var result = await _context.Plans
                .Where(p => p.UserId == userId && p.Date.Date == date.Date)
                .Include(p => p.User)
                .Include(p => p.Dish)
                    .ThenInclude(d => d.Category)
                .Include(p => p.Dish)
                    .ThenInclude(d => d.DishGroceries)
                        .ThenInclude(dg => dg.GroceryItem)
                .Select(p => new
                {
                    User = p.User.Name,
                    Date = p.Date,
                    Dish = p.Dish.DishName,
                    Category = p.Dish.Category.CategoryName,
                    GroceryItems = p.Dish.DishGroceries.Select(dg => new
                    {
                        Item = dg.GroceryItem.ItemName,
                        Quantity = dg.Quantity
                    })
                })
                .ToListAsync();

            if (!result.Any())
                return NotFound("No data found");

            return Ok(result);
        }
    }

    // ===============================
    // ✅ DTOs
    // ===============================
    public class UpdateProfileDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
    }
}