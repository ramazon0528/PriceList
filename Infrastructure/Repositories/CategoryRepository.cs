using System.Security.Cryptography.X509Certificates;
using Application.DTO;
using Application.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }

        // показать или вернуть ошибку
    }

    public async Task EditAsync(int id, Category newCategory)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category != null)
        {
            category.Name = newCategory.Name;
            category.Products = new List<Product>(newCategory.Products);

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        // вернуть ошибку
    }

    public async Task<CategoryResult<Category>> GetCategories(CategoryFilter filter)
    {
        IQueryable<Category> query = _context.Categories;

        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(x => x.Name.Contains(filter.Search));

        query = filter.SortBy ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name);

        var items = await query.CountAsync();
        var page = Math.Max(filter.CurrentPage, 1);
        var itemsPerPage = Math.Max(filter.ItemsPerPage, 1);
        var totalItems = await query
            .Skip((page - 1) * itemsPerPage)
            .Take(itemsPerPage)
            .ToListAsync();

        return new CategoryResult<Category>
        {
            Categories = totalItems,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling((double)items / itemsPerPage),
            TotalCategories = items,
        };
    }

    public async Task<Category> GetCategoryById(int id) =>
        await _context.Categories.FindAsync(id) ?? throw new Exception($"такой id:{id} не найден");
}
