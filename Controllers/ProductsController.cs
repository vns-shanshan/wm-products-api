using Microsoft.AspNetCore.Mvc;
using WM.Products.Data;
using WM.Products.Models;
using WM.Products.Services;

namespace WM.Products.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly INotify _notifyService;

        public ProductsController(INotify notifyService)
        {
            _notifyService = notifyService;
        }

        /// <summary>
        /// Retrieves all products available in the store.
        /// </summary>
        /// <returns>An enumerable collection of all <see cref="Product"/> objects in the store. The collection will be empty if
        /// no products are available.</returns>
        [HttpGet(Name = "GetAllProducts")]
        public IActionResult GetAll([FromQuery] bool? active)
        {
            var products = ProductStore.Products.AsQueryable();

            // 1. if active is true, return only active products
            if (active == true)
            {
                products = products.Where(p => p.Active);
            }

            // 2. if active is false, return only inactive products
            if (active == false)
            {
                products = products.Where(p => !p.Active);
            }

            return Ok(products.ToList());
        }

        [HttpGet("{sku}", Name = "GetProduct")]
        public IActionResult GetOne([FromRoute] string sku)
        {
            // 1. find the product
            var foundProduct = ProductStore.Products.FirstOrDefault((p) => p.SKU == sku);

            // 2. check if product exists
            if (foundProduct == null)
            {
                return NotFound("Product does not exist.");
            }

            // 3. return the product
            return Ok(foundProduct);
        }

        /// <summary>
        /// Creates a new product with the specified details.
        /// </summary>
        /// <param name="product">The product to create. The product's SKU must be unique and the BuyerId must be specified.</param>
        /// <returns>An IActionResult that represents the result of the create operation. Returns 201 Created with the product
        /// details if successful; returns 409 Conflict if a product with the same SKU already exists; returns 400 Bad
        /// Request if the product data is invalid.</returns>
        [HttpPost(Name = "CreateAProduct")]
        public IActionResult Create([FromBody] Product product)
        {
            // 1. Check if a product with the same SKU already exists
            var isDuplicateSku = ProductStore.Products.Any((p) => p.SKU == product.SKU);

            // 2. If it does, return a 409 Conflict response
            if (isDuplicateSku)
            {
                return Conflict($"A product with SKU '{product.SKU}' already exists.");
            }

            // 3. Check if the BuyerId is valid (not null or empty)
            var buyerExists = BuyerStore.Buyers.Any((b) => b.Id == product.BuyerId);

            // 4. If the BuyerId is invalid, return a 400 Bad Request response
            if (!buyerExists)
            {
                return NotFound($"Buyer with ID '{product.BuyerId}' does not exist.");
            }

            // 5. Add the new product to the store
            ProductStore.Products.Add(product);

            // TODO: Explain
            return CreatedAtRoute("GetProduct", new { sku = product.SKU }, product);
        }

        [HttpDelete("{sku}", Name = "DeleteAProduct")]
        public IActionResult Delete([FromRoute] string sku)
        {
            // 1. find the product
            var foundProduct = ProductStore.Products.FirstOrDefault((p) => p.SKU == sku);

            // 2. if not found, return 404
            if (foundProduct == null)
            {
                return NotFound("Product does not exist.");
            }

            // 3. remove the product
            ProductStore.Products.Remove(foundProduct);

            // TODO: check with chatgpt
            return Ok(foundProduct);
        }

        [HttpPut("{sku}", Name = "UpdateAProduct")]
        public IActionResult Update([FromRoute] string sku, [FromBody] Product updatedProduct)
        {
            // 1. find the product
            var foundProduct = ProductStore.Products.FirstOrDefault((p) => p.SKU == sku);

            // 2. if not found, return 404
            if (foundProduct == null)
            {
                return NotFound("Product does not exist.");
            }

            // 3. if foundProduct active status is changing from true to false, console a message
            if (foundProduct.Active == true && updatedProduct.Active == false)
            {
                _notifyService.Notify(foundProduct.BuyerId, "Product deactivated");
                //Console.WriteLine($"Notifying buyer {foundProduct.BuyerId}: Product deactivated");
            }

            // 3. update the product
            foundProduct.Title = updatedProduct.Title;
            foundProduct.Description = updatedProduct.Description;
            foundProduct.Active = updatedProduct.Active;

            return Ok(foundProduct);
        }
    }
}
