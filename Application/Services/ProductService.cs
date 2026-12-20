using Application.DTO;
using Application.Interfaces;
using Domain.Models;

namespace Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResult<ProductDto>> GetProductsAsync(ProductFilter filter)
    {
        var products = await _repository.GetProductsAsync(filter);

        return new ProductResult<ProductDto>
        {
            Products = products
                .Products.Select(x => new ProductDto()
                {
                    Name = x.Name,
                    Weight = x.Weight,
                    Price = x.Price,
                    Barcode = x.Barcode,
                    CategoryId = x.CategoryId,
                })
                .ToList(),
        };
    }

    public async Task AddAsync(ProductDto productDto)
    {
        var product = new Product()
        {
            Name = productDto.Name,
            Weight = productDto.Weight,
            Price = productDto.Price,
            Barcode = productDto.Barcode,
            CategoryId = productDto.CategoryId,
        };

        await _repository.AddAsync(product);
    }

    public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);

    public async Task<ProductDto> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetProductByIdAsync(id);

        return new ProductDto
        {
            Name = product.Name,
            Weight = product.Weight,
            Price = product.Price,
            Barcode = product.Barcode,
            CategoryId = product.CategoryId,
        };
    }
}
