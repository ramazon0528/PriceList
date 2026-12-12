using Application.DTO;
using Application.Services;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ProductResult<ProductDto>>> GetAsync(
        [FromQuery] ProductFilter filter
    )
    {
        return Ok(await _service.GetProductsAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] ProductDto product)
    {
        await _service.AddAsync(product);

        return Redirect("/api/product");
    }
}
