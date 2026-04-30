using System.Collections.Generic;

namespace GroceryPlanningSystem.Models.Entities
{
    public class User
    {
        public int UserId { get; set; }   // ✅ Primary Key

        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        // Foreign Key
        public int RoleId { get; set; }
        public Role Role { get; set; }

        // Navigation
        public ICollection<Plan> Plans { get; set; }
    }
}