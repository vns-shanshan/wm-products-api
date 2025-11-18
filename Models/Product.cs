using System.ComponentModel.DataAnnotations;

namespace WM.Products.Models
{
    public class Product
    {
        [Required]
        public string SKU { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string BuyerId { get; set; } = string.Empty;

        [Required]
        public bool Active { get; set; }
    }
}
