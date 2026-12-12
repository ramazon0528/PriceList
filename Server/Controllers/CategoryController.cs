using Application.DTO;
using Application.Services;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoryController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<ActionResult<CategoryResult<Category>>> Get([FromQuery] CategoryFilter filter)
    {
        return Ok(await _categoryService.GetCategories(filter));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetById(int id)
    {
        var category = await _categoryService.GetCategoriyById(id);

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> AddAsync([FromBody] Category category)
    {
        await _categoryService.AddAsync(category);

        return Ok(category);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var category = await _categoryService.GetCategoriyById(id);

        if (category == null)
            return BadRequest("Категория с id: {id} не найден!");

        await _categoryService.DeleteAsync(id);

        return Ok("Категория успешно удалена!");
    }
}
