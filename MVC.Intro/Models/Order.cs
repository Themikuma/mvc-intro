using System.ComponentModel.DataAnnotations;

namespace MVC.Intro.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public virtual List<Product> Products { get; set; }
    }
}
