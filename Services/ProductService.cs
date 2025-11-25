using WM.Products.Data;
using WM.Products.Models;
using WM.Products.Models.Requests;

namespace WM.Products.Services
{
    public interface IProduct
    {
        IEnumerable<Product> Search(ProductQuery query);
        Product? FindBySKU(string sku);
        void AddProduct(Product product);
        void RemoveProduct(Product product);
        void UpdateProduct(Product updatedProduct);
    }

    public class ProductService : IProduct
    {
        public IEnumerable<Product> Search(ProductQuery query)
        {
            if (query == null)
            {
                return ProductStore.Products;
            }

            var products = ProductStore.Products.AsEnumerable();

            // 1. Active
            if (query.Active != null)
            {
                products = products.Where(p => p.Active == query.Active);
            }

            // 2. Title
            // 2.1 If Title is provided, return products where Title contains the Title user provided (case-insensitive)
            if (query.Title != null)
            {
                products = products.Where((p) => p.Title.ToLower().Contains(query.Title.ToLower()));
            }

            // 3. Description
            // 3.1 If Description is provided, return products where Description contains the Description user provided (case-insensitive)
            if (query.Description != null)
            {
                products = products.Where(
                    (p) =>
                        p.Description != null
                        && p.Description.ToLower().Contains(query.Description.ToLower())
                );
            }

            // 4. BuyerId
            // 4.1 If BuyerId is provided, return products where BuyerId matches the BuyerId user provided (case-insensitive)
            if (query.BuyerId != null)
            {
                products = products.Where((p) => p.BuyerId == query.BuyerId);
            }

            // 5. SKU
            // 5.1 If SKU is provided, return products where SKU matches the SKU user provided (case-insensitive)
            if (query.SKU != null)
            {
                products = products.Where((p) => p.SKU == query.SKU);
            }

            return products;
        }

        public Product? FindBySKU(string sku)
        {
            return ProductStore.Products.FirstOrDefault((p) => p.SKU == sku);
        }

        public void AddProduct(Product product)
        {
            ProductStore.Products.Add(product);
        }

        public void RemoveProduct(Product product)
        {
            ProductStore.Products.Remove(product);
        }

        public void UpdateProduct(Product updatedProduct)
        {
            var foundProduct = ProductStore.Products.First((p) => p.SKU == updatedProduct.SKU);

            foundProduct.Title = updatedProduct.Title;
            foundProduct.Description = updatedProduct.Description;
            foundProduct.Active = updatedProduct.Active;
        }
    }
}
