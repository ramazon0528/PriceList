using Application.DTO;
using Domain.Models;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task DeleteAsync(int id);
    Task EditAsync(int id, Product newProduct);
    Task<ProductResult<Product>> GetProductsAsync(ProductFilter filter);
    Task<Category> GetProductByIdAsync(int id);
}
