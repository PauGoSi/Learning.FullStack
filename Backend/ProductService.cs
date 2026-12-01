using System;
using System.Collections.Generic;
using System.Text;

namespace Learning
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new List<Product>();
        
        public void AddProduct(Product product)
        {
            if (_products.Exists(p => p.Id == product.Id))
            {
                throw new InvalidOperationException($"A product with ID {product.Id} already exists.");
            }
            _products.Add(product);
        }

        public IEnumerable<Product> GetProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Product ID must be greater than zero.");
            }

            return _products.Find(p => p.Id == id);
        }

        public bool UpdateProductPrice(int id, decimal newPrice)
        {
            var product = GetProductById(id);
            if (product == null)
            {
                return false;
            }

            product.Price = newPrice;
            return true;
        }


        public decimal GetTotalValue()
        {
            decimal totalValue = 0;
            foreach (var product in _products)
            {
                totalValue += product.Price;
            }
            return totalValue;
        }
    }
}
