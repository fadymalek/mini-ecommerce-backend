using MiniEcommerce.Application.Products.DTOs;
using MiniEcommerce.Application.Products.Services;
using MiniEcommerce.Domain.Entities;
using MiniEcommerce.Domain.Repositories;

namespace MiniEcommerce.Application.Orders.Services
{
    public class OrderService : IOrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public OrderService(
            IProductRepository productRepository,
            IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task CreateOrderAsync(CreateOrderRequest request)
        {
            var order = new Order
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail
            };

            decimal totalAmount = 0;

            foreach (var item in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);

                if (product == null)
                    throw new Exception("Product not found");

                if (product.AvailableQuantity < item.Quantity)
                    throw new Exception($"Not enough stock for product {product.Name}");

                product.AvailableQuantity -= item.Quantity;

                totalAmount += product.Price * item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity
                });
            }

           
            int itemsCount = request.Items.Count;

            decimal discountPercentage = 0;

            if (itemsCount >= 2 && itemsCount <= 4)
                discountPercentage = 0.05m;
            else if (itemsCount >= 5)
                discountPercentage = 0.10m;

            decimal finalAmount = totalAmount - (totalAmount * discountPercentage);

            order.TotalAmount = totalAmount;
            order.DiscountPercentage = discountPercentage * 100;
            order.FinalAmount = finalAmount;

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();
        }

        public async Task<OrderResponse?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(id);

            if (order == null)
                return null;

            return new OrderResponse
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                TotalAmount = order.TotalAmount,
                DiscountPercentage = order.DiscountPercentage,
                FinalAmount = order.FinalAmount,
                Items = order.Items.Select(i => new OrderItemResponse
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.Price
                }).ToList()
            };
        }

    }
}
