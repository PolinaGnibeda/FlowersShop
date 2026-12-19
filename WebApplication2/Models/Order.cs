using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public User? Client { get; set; }

        public int? ManagerId { get; set; }
        public User? Manager { get; set; }

        [Required]
        [MaxLength(15)]
        public string Status { get; set; } = "new";

        [Required]
        [MaxLength(255)]
        public string DeliveryAddress { get; set; } = string.Empty;

        public DateTime? DeliveryDate { get; set; }

        public string? CardText { get; set; }

        public decimal TotalPrice { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
