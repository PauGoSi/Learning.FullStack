using System;
using System.Collections.Generic;
using System.Text;

namespace Learning
{
    public interface IProductService
    {
        public void AddProduct(Product product);
        public IEnumerable<Product> GetProducts();
        public Product? GetProductById(int id);
        public bool UpdateProductPrice(int id, decimal newPrice);
        public decimal GetTotalValue();
    }
}
