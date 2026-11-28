using Microsoft.Extensions.DependencyInjection;

namespace Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();
            services.AddSingleton<IProductService, ProductService>();
            var serviceProvider = services.BuildServiceProvider();

            var product = new Product(1, "Laptop", 200.00m);
            product.ApplyDiscount(10); // Apply a 10% discount
            Console.WriteLine($"Discounted Price: {product.Price}");

            var product1 = new Product(1, "Laptop", 200m);
            var product2 = new Product(2, "Mouse", 50m);
            var product3 = new Product(3, "Keyboard", 100m);

            IProductService productService = serviceProvider.GetRequiredService<IProductService>();
            productService.AddProduct(product1);
            productService.AddProduct(product2);
            productService.AddProduct(product3);

            var retrievedProduct1 = productService.GetProductById(1);
            var retrievedProduct2 = productService.GetProductById(2);
            var retrievedProduct3 = productService.GetProductById(3);
            var totalValue = productService.GetTotalValue();

            Console.WriteLine($"Retrieved Product 1: {retrievedProduct1?.Name}, Price: {retrievedProduct1?.Price}");
            Console.WriteLine($"Retrieved Product 2: {retrievedProduct2?.Name}, Price: {retrievedProduct2?.Price}");
            Console.WriteLine($"Retrieved Product 3: {retrievedProduct3?.Name}, Price: {retrievedProduct3?.Price}");
            Console.WriteLine($"Total Value of Products: {totalValue}");
        }
    }
}
