using System.ComponentModel.DataAnnotations;

namespace WM.Products.Models
{
    public class Buyer
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
