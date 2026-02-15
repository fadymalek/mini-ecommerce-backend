using MiniEcommerce.Application.Products.DTOs;
using MiniEcommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniEcommerce.Application.Products.Services
{
    public interface IProductService
    {
        Task CreateProductAsync(CreateProductRequest request);
        Task<List<ProductResponse>> GetAllProductsAsync(int pageNumber, int pageSize);
    }
}
