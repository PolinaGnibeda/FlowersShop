using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        [MaxLength(15)]
        public string Type { get; set; } = string.Empty;

        public int QuantityChange { get; set; }

        [MaxLength(255)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
