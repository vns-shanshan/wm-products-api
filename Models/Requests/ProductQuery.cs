namespace WM.Products.Models.Requests
{
    public class ProductQuery
    {
        public bool? Active { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? BuyerId { get; set; }
        public string? SKU { get; set; }
    }
}
