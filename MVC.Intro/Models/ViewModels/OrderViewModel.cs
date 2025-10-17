using System.ComponentModel.DataAnnotations;

namespace MVC.Intro.Models.ViewModels
{
    public class OrderViewModel
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string ProductIds { get; set; } = string.Empty;
    }
}
