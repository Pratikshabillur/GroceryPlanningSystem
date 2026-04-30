using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public AuthController(IConfiguration config, ApplicationDbContext context)
        {
            _config = config;
            _context = context;
        }

        // ===============================
        // ✅ LOGIN API (Username + Password)
        // ===============================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            // ✅ Validation
            if (model == null || string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
                return BadRequest("Username and Password are required");

            // ✅ Fetch user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Name == model.Username);

            if (user == null)
                return Unauthorized("User not found");

            // ✅ Check password (using PasswordHash field)
            if (user.PasswordHash != model.Password)
                return Unauthorized("Invalid password");

            // ✅ Claims (VERY IMPORTANT)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim("UserId", user.UserId.ToString()),   // 🔥 REQUIRED
                new Claim(ClaimTypes.Role, user.RoleId == 1 ? "Admin" : "User")
            };

            // ✅ Secret Key
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // ✅ Token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}