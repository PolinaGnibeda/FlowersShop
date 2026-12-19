using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Stock
    {
        public int Id { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }
        public Product? Product { get; set; } 

        public int Quantity { get; set; } = 0;
        public int MinQuantity { get; set; } = 0;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
