namespace ECommerceApp.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }
            = string.Empty;

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;
    }
}