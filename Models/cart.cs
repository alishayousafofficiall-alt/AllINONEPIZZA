using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        // ===== FOREIGN KEYS =====
        public int UserId { get; set; }
        public Users User { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;
    }
}
