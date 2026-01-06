using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        // ===== FOREIGN KEYS =====
        public int UserId { get; set; }
        public Users User { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
