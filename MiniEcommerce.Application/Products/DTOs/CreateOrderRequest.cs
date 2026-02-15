using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEcommerce.Application.Products.DTOs
{
    public class CreateOrderRequest
    {
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";

        public List<OrderItemRequest> Items { get; set; } = new();
    }
}
