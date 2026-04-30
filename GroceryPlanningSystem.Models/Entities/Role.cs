using System;
using System.Collections.Generic;
using System.Text;

namespace GroceryPlanningSystem.Models.Entities
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
