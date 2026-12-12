using Application.DTO;
using Domain.Models;

namespace Application.Interfaces;

public interface ICategoryRepository
{
    Task AddAsync(Category category);
    Task DeleteAsync(int id);
    Task EditAsync(int id, Category newCategory);
    Task<CategoryResult<Category>> GetCategories(CategoryFilter filter);
    Task<Category> GetCategoryById(int id);
}
