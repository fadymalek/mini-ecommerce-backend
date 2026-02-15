using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEcommerce.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        private Product() { }
        public Product(string name, decimal price, int availableQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required");

            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            if (availableQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative");

            Name = name;
            Price = price;
            AvailableQuantity = availableQuantity;
        }
        public void ReduceStock(int quantity)
        {
            if (quantity > AvailableQuantity)
                throw new InvalidOperationException("Not enough stock");

            AvailableQuantity -= quantity;
        }

    }
}
