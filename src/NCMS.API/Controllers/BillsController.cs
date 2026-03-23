using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCMS.Core.DTOs.Billing;
using NCMS.Service;

namespace NCMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BillsController : ControllerBase
{
    private readonly BillingService _service;
    public BillsController(BillingService service) => _service = service;

    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateBillRequest req)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        if (req.DiscountPercent > 0 && !User.IsInRole("Admin"))
            return Forbid();
        var result = await _service.GenerateBillAsync(req, userId);
        return result == null ? BadRequest(new { message = "Cannot generate bill" }) : Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _service.GetBillAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("by-order/{orderId}")]
    public async Task<IActionResult> GetByOrder(int orderId)
    {
        var result = await _service.GetBillByOrderAsync(orderId);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("{id}/payments")]
    public async Task<IActionResult> AddPayment(int id, [FromBody] AddPaymentRequest req)
    {
        var userId = int.Parse(User.FindFirst("sub")!.Value);
        var result = await _service.AddPaymentAsync(id, req, userId);
        return result == null ? BadRequest(new { message = "Cannot add payment" }) : Ok(result);
    }

    [HttpPut("{id}/discount")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApplyDiscount(int id, [FromBody] decimal discountPercent)
    {
        var result = await _service.ApplyDiscountAsync(id, discountPercent);
        return result == null ? BadRequest() : Ok(result);
    }
}
