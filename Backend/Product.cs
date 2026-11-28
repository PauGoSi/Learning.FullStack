using System;
using System.Collections.Generic;
using System.Text;

namespace Learning
{
    public class Product
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; set; }

        public Product(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public void ApplyDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(percentage), "Discount percentage must be between 0 and 100.");
            }
            decimal newPrice = Price - (Price * percentage/100);
            Price = newPrice;
        }
    }
}
