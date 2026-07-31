using System.Collections.Generic;

namespace ECommerceApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public List<OrderProduct> OrderProducts { get; set; }
            = new List<OrderProduct>();
    }
}