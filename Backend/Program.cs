using Microsoft.Extensions.DependencyInjection;

namespace Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowReactFrontend",
                policy  =>
                {
                    policy.WithOrigins("http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            builder.Services.AddSingleton<IProductService, ProductService>();
            builder.Services.AddControllers();

            var app = builder.Build();

            var productService = app.Services.GetRequiredService<IProductService>();
            productService.AddProduct(new Product(1, "Laptop", 200m));
            productService.AddProduct(new Product(2, "Mouse", 50m));
            productService.AddProduct(new Product(3, "Keyboard", 100m));

            // 3. Konfigurer endpoints og start webserveren
            app.UseCors("AllowReactFrontend");
            app.MapControllers();
            app.Run();
        }
    }
}
