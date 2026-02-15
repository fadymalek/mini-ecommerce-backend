using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEcommerce.Application.Products.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";

        public decimal TotalAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal FinalAmount { get; set; }

        public List<OrderItemResponse> Items { get; set; } = new();
    }

}
