using Application.DTO;
using Application.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task AddAsync(Category category) => await _categoryRepository.AddAsync(category);

    public async Task DeleteAsync(int id) => await _categoryRepository.DeleteAsync(id);

    public async Task EditAsync(int id, Category newCategory) =>
        await _categoryRepository.EditAsync(id, newCategory);

    public async Task<CategoryResult<Category>> GetCategories(CategoryFilter categoryFilter) =>
        await _categoryRepository.GetCategories(categoryFilter);

    public async Task<Category> GetCategoriyById(int id) =>
        await _categoryRepository.GetCategoryById(id);
}
