using System.Collections.Generic;

namespace ECommerceApp.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public List<Order> Orders { get; set; }
            = new List<Order>();
    }
}