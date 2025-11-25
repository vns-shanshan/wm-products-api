using Microsoft.AspNetCore.Mvc;
using WM.Products.Data;
using WM.Products.Models;
using WM.Products.Models.Requests;
using WM.Products.Services;

namespace WM.Products.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly INotify _notifyService;
        private readonly IProduct _productService;
        private readonly IBuyerService _buyerService;

        public ProductsController(
            INotify notifyService,
            IProduct productService,
            IBuyerService buyerService
        )
        {
            _notifyService = notifyService;
            _productService = productService;
            _buyerService = buyerService;
        }

        [HttpGet()]
        public IActionResult GetAll([FromQuery] ProductQuery query)
        {
            var products = _productService.Search(query);
            return Ok(products.ToList());
        }

        [HttpGet("{sku}", Name = "GetProduct")]
        public IActionResult GetOne([FromRoute] string sku)
        {
            // 1. find the product
            var foundProduct = _productService.FindBySKU(sku);

            // 2. check if product exists
            if (foundProduct == null)
            {
                return NotFound("Product does not exist.");
            }

            // 3. return the product
            return Ok(foundProduct);
        }

        [HttpPost()]
        public IActionResult Create([FromBody] Product product)
        {
            // 1. Check if a product with the same SKU already exists
            var foundProduct = _productService.FindBySKU(product.SKU);

            // 2. If it does, return a 409 Conflict response
            if (foundProduct != null)
            {
                return Conflict($"A product with SKU '{product.SKU}' already exists.");
            }

            // 3. Check if the BuyerId is valid (not null or empty)
            var buyerExists = _buyerService.BuyerExists(product.BuyerId);

            // 4. If the BuyerId is invalid, return a 400 Bad Request response
            if (!buyerExists)
            {
                return NotFound($"Buyer with ID '{product.BuyerId}' does not exist.");
            }

            // 5. Add the new product to the store
            _productService.AddProduct(product);

            return CreatedAtRoute("GetProduct", new { sku = product.SKU }, product);
        }

        [HttpDelete("{sku}")]
        public IActionResult Delete([FromRoute] string sku)
        {
            // 1. find the product
            var foundProduct = _productService.FindBySKU(sku);

            // 2. if not found, return 404
            if (foundProduct == null)
            {
                return NotFound("Product does not exist.");
            }

            // 3. remove the product
            _productService.RemoveProduct(foundProduct);

            return NoContent();
        }

        [HttpPut("{sku}")]
        public IActionResult Update([FromRoute] string sku, [FromBody] Product updatedProduct)
        {
            // 1. find the product
            var foundProduct = _productService.FindBySKU(sku);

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
            _productService.UpdateProduct(updatedProduct);

            return Ok(foundProduct);
        }
    }
}
