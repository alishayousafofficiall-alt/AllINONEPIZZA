using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Newsletter
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        public DateTime SubscribedAt { get; set; } = DateTime.Now;
    }
}
