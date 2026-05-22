using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly StockService _service;
    public StockController(StockService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetStockLevelsAsync());

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock() => Ok(await _service.GetLowStockAsync());

    [HttpPut("{productId}/minimum")]
    public async Task<IActionResult> UpdateMinimum(int productId, [FromBody] UpdateMinimumRequest req)
        => await _service.UpdateMinimumStockAsync(productId, req.Minimum) ? Ok() : NotFound();

    public class UpdateMinimumRequest
    {
        public decimal Minimum { get; set; }
    }
}
