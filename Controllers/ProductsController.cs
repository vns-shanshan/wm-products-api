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
        /// Retrieves a list of products, optionally filtered by their active status.
        /// </summary>
        /// <param name="active">An optional value indicating whether to filter products by their active status. If <see langword="true"/>,
        /// only active products are returned; if <see langword="false"/>, only inactive products are returned; if <see
        /// langword="null"/>, all products are returned.</param>
        /// <returns>An <see cref="IActionResult"/> containing a list of products that match the specified active status filter.</returns>
        [HttpGet()]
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

        /// <summary>
        /// Retrieves the product with the specified SKU.
        /// </summary>
        /// <param name="sku">The unique SKU identifier of the product to retrieve. Cannot be null.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing the product if found; otherwise, a <see
        /// cref="NotFoundObjectResult"/> indicating that the product does not exist.</returns>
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
        [HttpPost()]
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

            return CreatedAtRoute("GetProduct", new { sku = product.SKU }, product);
        }

        /// <summary>
        /// Deletes the product with the specified SKU from the product store.
        /// </summary>
        /// <param name="sku">The SKU of the product to delete. Cannot be null.</param>
        /// <returns>A 204 No Content response if the product was successfully deleted; otherwise, a 404 Not Found response if
        /// the product does not exist.</returns>
        [HttpDelete("{sku}")]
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

            return NoContent();
        }

        /// <summary>
        /// Updates the details of an existing product identified by its SKU.
        /// </summary>
        /// <remarks>If the product's active status is changed from <see langword="true"/> to <see
        /// langword="false"/>, a notification is sent to the buyer. The SKU in the route is used to identify the
        /// product; the SKU in the request body is not used.</remarks>
        /// <param name="sku">The unique SKU (stock keeping unit) of the product to update. Cannot be null.</param>
        /// <param name="updatedProduct">The updated product information to apply. The SKU property of this object is ignored.</param>
        /// <returns>An HTTP 200 response containing the updated product if the update is successful; otherwise, an HTTP 404
        /// response if the product does not exist.</returns>
        [HttpPut("{sku}")]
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
