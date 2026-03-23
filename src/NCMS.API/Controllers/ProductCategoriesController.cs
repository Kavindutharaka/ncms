using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Core.DTOs.Products;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
public class ProductCategoriesController : ControllerBase
{
    private readonly ProductService _service;
    public ProductCategoriesController(ProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false)
        => Ok(await _service.GetCategoriesAsync(activeOnly));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetCategoryAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest req)
        => Ok(await _service.CreateCategoryAsync(req));

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCategoryRequest req)
    {
        var result = await _service.UpdateCategoryAsync(id, req);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
        => await _service.DeleteCategoryAsync(id) ? Ok() : NotFound();
}
