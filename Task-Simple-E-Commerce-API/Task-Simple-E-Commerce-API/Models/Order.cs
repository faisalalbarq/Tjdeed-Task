using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Simple_E_Commerce_API.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "User is required")]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
    }
}