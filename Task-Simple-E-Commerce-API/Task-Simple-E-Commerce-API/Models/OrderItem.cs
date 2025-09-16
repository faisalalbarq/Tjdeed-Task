using System.ComponentModel.DataAnnotations.Schema;

namespace Task_Simple_E_Commerce_API.Models
{ 
public class OrderItem
{
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Order is required")]
        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        [Required(ErrorMessage = "Product is required")]
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
}