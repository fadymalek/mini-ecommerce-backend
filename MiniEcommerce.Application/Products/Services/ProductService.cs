using MiniEcommerce.Application.Products.DTOs;
using MiniEcommerce.Domain.Entities;
using MiniEcommerce.Domain.Repositories;

namespace MiniEcommerce.Application.Products.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task CreateProductAsync(CreateProductRequest request)
    {
        var product = new Product(
            request.Name,
            request.Price,
            request.AvailableQuantity
        );

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();
    }

    public async Task<List<ProductResponse>> GetAllProductsAsync(int pageNumber, int pageSize)
    {
        var products = await _productRepository.GetAllAsync();

        var pagedProducts = products
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return pagedProducts.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            AvailableQuantity = p.AvailableQuantity
        }).ToList();
    }

}
