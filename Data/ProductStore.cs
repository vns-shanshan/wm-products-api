using WM.Products.Models;

namespace WM.Products.Data
{
    public class ProductStore
    {
        // TODO:{ get; set; } When should I add this?
        public static List<Product> Products { get; set; }

        static ProductStore()
        {
            Products =
            [
                new Product
                {
                    SKU = "home-basic-001",
                    Title = "Standard Home Insurance",
                    Description =
                        "Basic protection for dwelling, personal belongings, and liability.",
                    BuyerId = "49ec2a8703224eea9dec16b22546477e",
                    Active = true,
                },
                new Product
                {
                    SKU = "home-plus-002",
                    Title = "Home Insurance Plus",
                    Description =
                        "Includes water damage coverage, roof repair allowance, and liability boost.",
                    BuyerId = "a790a7b6bf2a48569066c46306c3332d",
                    Active = true,
                },
                new Product
                {
                    SKU = "condo-protect-003",
                    Title = "Condo Protection Plan",
                    Description =
                        "Interior coverage, personal property, and condo association gap insurance.",
                    BuyerId = "49ec2a8703224eea9dec16b22546477e",
                    Active = true,
                },
                new Product
                {
                    SKU = "renter-basic-004",
                    Title = "Renters Basic Insurance",
                    Description =
                        "Protects personal belongings and provides liability for renters.",
                    BuyerId = "a790a7b6bf2a48569066c46306c3332d",
                    Active = true,
                },
                new Product
                {
                    SKU = "fire-coverage-005",
                    Title = "Fire Protection Add-On",
                    Description =
                        "Extra coverage for fire and smoke damage with emergency housing support.",
                    BuyerId = "49ec2a8703224eea9dec16b22546477e",
                    Active = false,
                },
                new Product
                {
                    SKU = "storm-shield-006",
                    Title = "Storm Shield Coverage",
                    Description = "Protection against windstorms, hail, and severe weather damage.",
                    BuyerId = "a790a7b6bf2a48569066c46306c3332d",
                    Active = true,
                },
                new Product
                {
                    SKU = "flood-addon-007",
                    Title = "Flood Insurance Add-On",
                    Description =
                        "Additional flood damage coverage not included in standard plans.",
                    BuyerId = "49ec2a8703224eea9dec16b22546477e",
                    Active = true,
                },
                new Product
                {
                    SKU = "liability-max-008",
                    Title = "Liability Max Protection",
                    Description =
                        "Extended liability coverage for injuries or damages on property.",
                    BuyerId = "a790a7b6bf2a48569066c46306c3332d",
                    Active = false,
                },
                new Product
                {
                    SKU = "theft-secure-009",
                    Title = "Theft Secure Plan",
                    Description =
                        "Coverage for burglary, forced entry, and theft of personal property.",
                    BuyerId = "49ec2a8703224eea9dec16b22546477e",
                    Active = true,
                },
                new Product
                {
                    SKU = "rebuild-plus-010",
                    Title = "Rebuild Plus Plan",
                    Description =
                        "Covers full home rebuild cost after catastrophic structural damage.",
                    BuyerId = "a790a7b6bf2a48569066c46306c3332d",
                    Active = true,
                },
            ];
        }
    }
}
