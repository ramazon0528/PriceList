using System.Net.Quic;
using Application.DTO;
using Application.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetProductByIdAsync(id);

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public Task EditAsync(int id, Product newProduct)
    {
        throw new NotImplementedException();
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id)
            ?? throw new ArgumentNullException($"Продукт с id: {id} не существует!");
    }

    public async Task<ProductResult<Product>> GetProductsAsync(ProductFilter filter)
    {
        IQueryable<Product> query = _context.Products.Include(x => x.Category);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(x => x.Name.Contains(filter.Search));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == filter.CategoryId);
        }

        query = filter.SortType switch
        {
            ProductSort.Name => filter.SortDescending
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),

            ProductSort.Barcode => filter.SortDescending
                ? query.OrderByDescending(x => x.Barcode)
                : query.OrderBy(x => x.Barcode),

            ProductSort.Price => filter.SortDescending
                ? query.OrderByDescending(x => x.Price)
                : query.OrderBy(x => x.Price),

            _ => query.OrderBy(x => x.Name),
        };

        var totalProducts = await _context.Products.CountAsync();
        var page = Math.Max(filter.CurrentPage, 1);
        var itemsPerPage = Math.Max(filter.ItemsPerPage, 1);
        var products = await query.Skip((page - 1) * itemsPerPage).Take(itemsPerPage).ToListAsync();
        var totalPages = (int)Math.Ceiling((double)totalProducts / itemsPerPage);

        return new ProductResult<Product>()
        {
            Products = products,
            TotalProducts = totalProducts,
            TotalPages = totalPages,
            CurrentPage = page,
        };
    }
}
