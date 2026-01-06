using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }
        public int Stock { get; set; }

        public string Color { get; set; } = "";
        public string ImageUrl { get; set; } = "";

        public bool NewDeal { get; set; } = false;


        // ===== FK =====
        public int CategoryId { get; set; }


        public Category Category { get; set; } = null!;

    }
}
