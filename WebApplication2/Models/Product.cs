using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Product
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; } 

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Composition { get; set; }

        public decimal Price { get; set; }

        [MaxLength(255)]
        public string? PhotoUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Stock? Stock { get; set; }
    }
}
